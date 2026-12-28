using System.Reflection;
using System.Runtime.Loader;

namespace Courser.UI.Common;

public class ExtensionAssemblyLoadContext(string absoluteFilePath) : AssemblyLoadContext(true)
{
    private readonly AssemblyDependencyResolver _resolver = new(absoluteFilePath);

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var assemblyPath = _resolver.ResolveAssemblyToPath(assemblyName);
        return assemblyPath is null ? null : LoadFromAssemblyPath(assemblyPath);
    }

    public Assembly LoadMainAssembly() => LoadFromAssemblyPath(absoluteFilePath);
}