using System;
using System.Diagnostics;
#if !DEBUG
using System.IO;
#endif
using System.Runtime;
using Courser.Common;
using Courser.UI.Common;
using Courser.UI.Common.Controls;
using Courser.UI.Common.Interfaces;
using Courser.UI.Host.SettingsPages;
using Courser.UI.Host.Utils;
using Courser.UI.Host.Views;
using Eto;
using Eto.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Courser.UI.Host;

public static class EntryPoint
{
    private const string PreferenceFile = "preferences.json";
#if !DEBUG
    private const string CrashLogLocation = "crashlogs";
#endif
    private const string ExtensionsDirectory = "extensions";


    public static void Enter(Application application)
    {
#if DEBUG
        HotReloadService.Initialize();
#endif
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            if (args.ExceptionObject is Exception ex)
            {
                Debug.WriteLine($"Unhandled exception: {ex}");
#if !DEBUG
                try
                {
                    if (!Directory.Exists(CrashLogLocation))
                        Directory.CreateDirectory(CrashLogLocation);
                    File.WriteAllText(Path.Combine(CrashLogLocation, $"crashlog_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt"), ex.ToString());
                }
                catch
                {
                    // ignored
                }
#endif
                ExceptionDialog.Show(ex);
                if (!Debugger.IsAttached && args.IsTerminating)
                    Environment.Exit(ex.HResult); // Prevent UI hang state
            }
        };

        application.Theme = Themes.System;
        ProfileOptimization.SetProfileRoot(Environment.CurrentDirectory);
        ProfileOptimization.StartProfile("profile.jit");

        var serviceCollection = new ServiceCollection();

        ExtensionsLoader.LoadExtensions(serviceCollection, ExtensionsDirectory);
        serviceCollection.AddCourserServices(PreferenceFile);
        AddFormServices();

        application.Properties[EtoApplicationExtensions.ServiceProviderKey] = new HybridServiceProvider(serviceCollection.BuildServiceProvider());

        application.Run(application.Services.GetRequiredService<MainForm>());

        void AddFormServices()
        {
            serviceCollection.TryAddSingleton<IIconProvider, Icons>();

            serviceCollection.AddSingleton<MainForm>();
            serviceCollection.AddTransient<SettingsForm>();

            serviceCollection.AddSettingsPage<GeneralSettingsPage>();
            serviceCollection.AddSettingsPage<CourseSettingsPage>();
        }
    }
}