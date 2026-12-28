using Courser.UI.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using DAM = System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembersAttribute;
using DAMT = System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes;

namespace Courser.UI.Common;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection AddSettingsPage<[DAM(DAMT.PublicConstructors)] TPage>() where TPage : class, ISettingsPage
        {
            serviceCollection.AddTransient<ISettingsPage, TPage>();
            return serviceCollection;
        }

        public IServiceCollection AddMainToolbarItem<[DAM(DAMT.PublicConstructors)] TItem>() where TItem : class, IMainToolbarItem
        {
            serviceCollection.AddTransient<IMainToolbarItem, TItem>();
            return serviceCollection;
        }

        public IServiceCollection RegisterStartupHook<[DAM(DAMT.PublicConstructors)] THook>() where THook : class, IStartupHook
        {
            serviceCollection.AddTransient<IStartupHook, THook>();
            return serviceCollection;
        }
    }
}