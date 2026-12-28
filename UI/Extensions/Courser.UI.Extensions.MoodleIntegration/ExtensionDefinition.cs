using Courser.Common;
using Courser.UI.Common;
using Courser.UI.Common.Interfaces;
using Courser.UI.Extensions.MoodleIntegration.Interfaces;
using Courser.UI.Extensions.MoodleIntegration.MainToolbarItems;
using Courser.UI.Extensions.MoodleIntegration.Models;
using Courser.UI.Extensions.MoodleIntegration.Services;
using Courser.UI.Extensions.MoodleIntegration.SettingsPages;
using Courser.UI.Extensions.MoodleIntegration.StartupHooks;
using Courser.UI.Extensions.MoodleIntegration.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.UI.Extensions.MoodleIntegration;

public class ExtensionDefinition : IExtensionDefinition
{
    public void ConfigureServices(IServiceCollection serviceCollection)
    {
        serviceCollection.AddConfiguration<MoodleConfig>()
            .AddSingleton<IMoodleJavascriptProvider, DefaultMoodleJavascriptProvider>()
            .AddTransient<MoodleView>()
            .AddSettingsPage<MoodleSettingsPage>()
            .AddMainToolbarItem<OpenMoodleToolbarItem>()
            .RegisterStartupHook<OpenMoodleAtStartupHook>();
    }
}