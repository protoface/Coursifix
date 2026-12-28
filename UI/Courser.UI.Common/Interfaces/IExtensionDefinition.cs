using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.UI.Common.Interfaces;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
public interface IExtensionDefinition
{
    public void ConfigureServices(IServiceCollection serviceCollection);
    // public AssemblyName[] LoadBefore => [];
    // public AssemblyName[] LoadAfter => [];
}