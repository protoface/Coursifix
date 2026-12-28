using System.Reflection;
using System.Runtime.CompilerServices;
using Courser.UI.Common.Interfaces;
using Courser.UI.Common.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.UI.Common;

public static class ExtensionsLoader
{
    private static readonly Type ExtensionDefinitionType = typeof(IExtensionDefinition);

    public static AggregateException? LoaderExceptions { get; private set; }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void LoadExtensions(IServiceCollection serviceCollection, string extensionsDirectory)
    {
        List<LoaderException> exceptions = [];

        Dictionary<string, (Assembly, ExtensionAssemblyLoadContext, IExtensionDefinition)> extensionStore = [];

        if (!Directory.Exists(extensionsDirectory))
        {
            Directory.CreateDirectory(extensionsDirectory);
            return;
        }

        var dllFiles = Directory.EnumerateFiles(extensionsDirectory, "*.dll", SearchOption.AllDirectories);
        foreach (var dllFile in dllFiles)
        {
            var loadContext = new ExtensionAssemblyLoadContext(Path.GetFullPath(dllFile));
            var assembly = loadContext.LoadMainAssembly();

            if (assembly.ExportedTypes.SingleOrDefault(e => e.IsAssignableTo(ExtensionDefinitionType)) is not { } extensionDefinition)
            {
                loadContext.Unload();
                continue;
            }

            try
            {
                if (extensionDefinition.GetConstructors().All(e => e.GetParameters().Length != 0))
                    throw new ExtensionLoaderException($"{extensionDefinition.FullName} is defined but does not have a parameterless constructor.");

                var instance = (IExtensionDefinition?)Activator.CreateInstance(extensionDefinition) ??
                               throw new ExtensionLoaderException($"Failed to construct {extensionDefinition.FullName}.");

                var assemblyName = assembly.GetName();
                extensionStore.Add(assemblyName.FullName, (assembly, loadContext, instance));

                instance.ConfigureServices(serviceCollection);
                serviceCollection.AddKeyedSingleton(assemblyName.FullName, assemblyName.Version ?? new Version(1, 0, 0, 0));
            }
            catch (Exception e)
            {
                exceptions.Add(new(dllFile, e));
                loadContext.Unload();
            }
        }

        if (exceptions.Count != 0)
            LoaderExceptions = new("Some extension could not be loaded or have thrown exceptions during loading.", exceptions);
    }

    private sealed class ExtensionLoaderException(string message) : Exception(message);
}