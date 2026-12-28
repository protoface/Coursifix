using System;
using Courser.UI.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.UI.Host.Utils;

public class HybridServiceProvider(IKeyedServiceProvider baseProvider) : IHybridServiceProvider
{
    public object? GetService(Type serviceType) => baseProvider.GetService(serviceType);

    public object? GetKeyedService(Type serviceType, object? serviceKey) => baseProvider.GetKeyedService(serviceType, serviceKey);
    public object GetRequiredKeyedService(Type serviceType, object? serviceKey) => baseProvider.GetRequiredKeyedService(serviceType, serviceKey);

    public T? GetService<T>() => baseProvider.GetService<T>();

    public T GetRequiredService<T>() where T : notnull => baseProvider.GetRequiredService<T>();

    public T? GetKeyedService<T>(object? serviceKey) => baseProvider.GetKeyedService<T>(serviceKey);

    public T GetRequiredKeyedService<T>(object? serviceKey) where T : notnull => baseProvider.GetRequiredKeyedService<T>(serviceKey);
}