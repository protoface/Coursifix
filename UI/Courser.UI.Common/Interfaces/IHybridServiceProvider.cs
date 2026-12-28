using Microsoft.Extensions.DependencyInjection;

namespace Courser.UI.Common.Interfaces;

public interface IHybridServiceProvider : IKeyedServiceProvider
{
    T? GetService<T>();
    T GetRequiredService<T>() where T : notnull;
    
    T? GetKeyedService<T>(object? serviceKey);
    T GetRequiredKeyedService<T>(object? serviceKey) where T : notnull;
}