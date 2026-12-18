using System;
using System.Diagnostics;
using System.IO;
using System.Runtime;
using System.Text.Json;
using Courser.Common;
using Courser.Common.Models;
using Courser.UI.Models;
using Courser.UI.Utils;
using Courser.UI.Views;
using Eto;
using Eto.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.UI;

public static class EntryPoint
{
    private const string PreferenceFile = "preferences.json";
    private const string CrashLogLocation = "crashlogs";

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
                MessageBox.Show($"Unhandled exception: {ex.Message}\n\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxType.Error);
                Environment.Exit(ex.HResult); // Prevent UI hang state
            }
        };

        application.Theme = Themes.System;
        ProfileOptimization.SetProfileRoot(Environment.CurrentDirectory);
        ProfileOptimization.StartProfile("profile.jit");
        EnsurePreferenceFile();

        var config = new ConfigurationBuilder().AddJsonFile(PreferenceFile, false, true).Build();
        Services.ServiceProvider = new ServiceCollection()
            .AddCourserServices(config.GetSection("Course"))
            .AddMoodleConfig(config.GetSection("Moodle"))
            .AddFormServices()
            .BuildServiceProvider();

        application.Run(Services.Get<MainForm>());
    }

    extension(IServiceCollection serviceCollection)
    {
        private IServiceCollection AddFormServices()
        {
            serviceCollection.AddSingleton<MainForm>();
            serviceCollection.AddTransient<MoodleView>();
            serviceCollection.AddTransient<SettingsForm>();
            return serviceCollection.AddCalendarViewServices();
        }

        private IServiceCollection AddCalendarViewServices()
        {
            serviceCollection.AddTransient<CalendarForm>();
            serviceCollection.AddTransient<CalendarForm.ICalendarDataProvider, CalendarForm.CourseLectures>();
            serviceCollection.AddTransient<CalendarForm.CourseSeries>();
            serviceCollection.AddTransient<CalendarForm.RoomLectures>();
            return serviceCollection;
        }

        private IServiceCollection AddMoodleConfig(IConfiguration config)
        {
            serviceCollection.AddOptions<MoodleConfig>().Bind(config);

            return serviceCollection;
        }
    }


    private static void EnsurePreferenceFile()
    {
        if (!File.Exists(PreferenceFile))
        {
            File.WriteAllText(PreferenceFile, JsonSerializer.Serialize(new { Course = new CourseConfig { Course = "MA-TINF26IT" }, Moodle = new MoodleConfig() }, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
