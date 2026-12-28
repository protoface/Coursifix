using Courser.Common.Interfaces;
using Courser.Common.Interfaces.Settings;
using Courser.Common.Services;
using Microsoft.Extensions.DependencyInjection;
using Courser.Common.Models;
using Courser.Common.Services.Caching;
using Courser.Common.Services.Settings;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using DAM = System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembersAttribute;
using DAMT = System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes;

namespace Courser.Common;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection AddCourserServices(string configFileName)
        {
            serviceCollection.AddSingleton<ISettingsManager>(new SettingsManager(configFileName));
            serviceCollection.AddKeyedSingleton<ISettingsSection>(KeyedService.AnyKey,
                (s, k) => k is string path
                    ? s.GetRequiredService<ISettingsManager>().GetSection(path)
                    : throw new InvalidOperationException($"invalid path object type. Expected string, was {k?.GetType().FullName}"));

            serviceCollection.AddConfiguration<GeneralConfig>();
            serviceCollection.AddConfiguration<CourseConfig>();

            serviceCollection.AddSingleton<ICalendarService, CalCalendarService>();
            // serviceCollection.AddHttpClient()
            serviceCollection.AddCachedHttpClient<IDhbwAppApi, DhbwAppApi>();
#if DEBUG
            serviceCollection.AddLogging(e => e.SetMinimumLevel(LogLevel.Debug).AddConsole());
#endif
            return serviceCollection;
        }

        public IServiceCollection AddConfiguration<[DAM(DAMT.PublicConstructors | DAMT.AllProperties)] TConfiguration>() where TConfiguration : ConfigBase =>
            serviceCollection
                .AddSingleton<TConfiguration>()
                .AddTransient<IConfiguration, TConfiguration>(s => s.GetRequiredService<TConfiguration>());


        public IHttpClientBuilder AddCachedHttpClient<TClient, [DAM(DAMT.PublicConstructors)] TImplementation>()
            where TImplementation : class, TClient where TClient : class
        {
            serviceCollection.AddMemoryCache();
            serviceCollection.TryAddTransient<CachingHandler>();
            return serviceCollection.AddHttpClient<TClient, TImplementation>().AddHttpMessageHandler<CachingHandler>();
        }
    }
}