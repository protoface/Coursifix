using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Courser.Common.Interfaces;
using Courser.Common.Models;
using Courser.UI.Controls;
using Courser.UI.Utils;
using Eto.Drawing;
using Eto.Forms;
using Microsoft.Extensions.Options;

namespace Courser.UI.Views;

internal sealed partial class SettingsForm : Form<SettingsForm.SettingsViewModel>
{
    private readonly IOptionsMonitor<CourseConfig> _courseConfig;
    // private readonly IOptions<MoodleConfig> _moodleConfig;
    private readonly IDhbwAppApi _dhbwAppApi;

    private CourseConfig CourseConfig => _courseConfig.CurrentValue;
    // private MoodleConfig MoodleConfig => _moodleConfig.Value;

    public SettingsForm(IOptionsMonitor<CourseConfig> courseConfig, IDhbwAppApi dhbwAppApi)
    {
        _courseConfig = courseConfig;
        // _moodleConfig = moodleConfig;
        _dhbwAppApi = dhbwAppApi;

        Model.Update(new()
        {
            Email = CourseConfig.WlanUserName ?? "",
            Password = CourseConfig.WlanPassword ?? "",
            UpdateInterval = CourseConfig.UpdateInterval
        });

        Model.PropertyChanged += (sender, args) => Debug.WriteLine($"PropertyChanged: {args.PropertyName}");

        Title = "Settings";
        Size = new(600, 400);
        this.Content = new TableLayout(
            new TableRow(
                new TableCell(StackLayout.Stretched(LoginData()).Padding(new(5)), scaleWidth: true),
                new TableCell(StackLayout.Stretched(CourseData()).Padding(new(5)), scaleWidth: true)
            ) { ScaleHeight = true },
            new TableRow(
                null,
                new TableCell(
                    new StackLayout(
                        new Button((_, _) => Save()) { Text = "Save", BackgroundColor = SystemColors.Highlight, TextColor = SystemColors.HighlightText }
                    ) { Orientation = Orientation.Vertical, HorizontalContentAlignment = HorizontalAlignment.Right, Padding = new(5) }
                    , scaleWidth: true)
            )
        );
    }

    private GroupBox LoginData()
    {
        return new()
        {
            Text = "DHBW Login",
            Padding = new(10),
            Content = StackLayout.Stretched(
                new Label { Text = "Email" },
                new StatefulBox<TextBox>(new TextBox().Bind(this, e => e.Text, e => e.Email))
                    { ValidationHandlers = { new(c => EmailRegex().IsMatch(c.Text), "invalid email") } },
                new Label { Text = "Password" },
                new StatefulBox<PasswordBox>(new PasswordBox().Bind(this, e => e.Text, e => e.Password))
                    { ValidationHandlers = { new(c => c.Text is { Length: >= 8 }, "password too short or empty") } }
            )
        };
    }

    private GroupBox CourseData()
    {
        return new()
        {
            Text = "Course",
            Padding = new(10),
            Content = StackLayout.Stretched(
                new Label { Text = "Course ID" },
                new StatefulBox<DropDown>(new DropDown()
                    .Bind(this, e => e.DataStore, e => e.AvailableSites)
                    .Bind(this, e => e.SelectedIndexBinding, e => e.SelectedSiteIndex)),
                new StatefulBox<DropDown>(new DropDown()
                    .Bind(this, e => e.SelectedIndexBinding, e => e.SelectedCourseIndex)
                    .Bind(this, e => e.DataStore, e => e.CoursesForSite)
                    .Bind(this, e => e.Enabled, e => e.EnableCourseSelection)),
                new Label { Text = "Update Interval" },
                new DateTimePicker { Mode = DateTimePickerMode.Time, Value = DateTime.MinValue }
                    .Bind(this, e => e.ValueBinding.Cast<DateTime>(), e => e.UpdateInterval, e => e.Convert(f => DateTime.MinValue.Add(f), f => f.TimeOfDay))
            )
        };
    }

    private GroupBox MoodleData()
    {
        return new()
        {
            Text = "Moodle",
            Padding = new(10),
            Content = StackLayout.Stretched(
                new Label()
            )
        };
    }

    protected override void OnLoadComplete(EventArgs e)
    {
        _ = Task.Run(async () =>
        {
            string[] courses;
            try
            {
                courses = await _dhbwAppApi.GetAllCourses();
            }
            catch (Exception ex)
            {
                courses = [ex.Message];
            }
            Utils.UI.AsyncInvoke(() =>
            {
                Model.AvailableCourses = [.. courses.Order()];
                Model.AvailableSites = [.. courses.Select(f => f.Split('-', 2)[0]).Distinct()];
                Model.SelectedSiteIndex = Model.AvailableSites.IndexOf(CourseConfig.Course.Split('-', 2)[0]);
                Model.SelectedCourseIndex = Model.CoursesForSite.IndexOf(CourseConfig.Course);
            });
        });
        base.OnLoadComplete(e);
    }


    void Save()
    {
        foreach (var control in Children)
        {
            if (control is StatefulBoxBase statefulBoxBase && statefulBoxBase.HasValidationErrors())
                return;
        }

        var settingsFile = JsonNode.Parse(File.ReadAllText("preferences.json")) ?? new JsonObject(properties: [new("Course", new JsonObject()), new("Moodle", new JsonObject())]);
        var courseSettings = settingsFile["Course"]!;
        courseSettings[nameof(CourseConfig.Course)] = Model.CoursesForSite[Model.SelectedCourseIndex];
        courseSettings[nameof(CourseConfig.UpdateInterval)] = Model.UpdateInterval.ToString();
        courseSettings[nameof(CourseConfig.WlanUserName)] = Model.Email;
        courseSettings[nameof(CourseConfig.WlanPassword)] = Model.Password;

        File.WriteAllText("preferences.json", settingsFile.ToJsonString(new() { WriteIndented = true }));

        Close();
    }


    [GeneratedRegex("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")]
    private partial Regex EmailRegex();

    internal sealed class SettingsViewModel : ViewModel<SettingsViewModel>
    {
        // public string? CourseName { get; set => SetAndRaise(ref field, value); }
        public int SelectedCourseIndex { get; set => SetAndRaise(ref field, value); } = -1;
        public int SelectedSiteIndex { get; set => SetAndRaise(ref field, value, [nameof(EnableCourseSelection), nameof(CoursesForSite)]); } = -1;
        public string? Email { get; set => SetAndRaise(ref field, value); }
        public string? Password { get; set => SetAndRaise(ref field, value); }
        public TimeSpan UpdateInterval { get; set => SetAndRaise(ref field, value); }
        public string[] AvailableCourses { get; set => SetAndRaise(ref field, value); } = [];
        public string[] AvailableSites { get; set => SetAndRaise(ref field, value); } = [];
        public string[] CoursesForSite => SelectedSiteIndex == -1 ? [] : [.. AvailableCourses.Where(e => e.StartsWith(AvailableSites[SelectedSiteIndex]))];
        public bool EnableCourseSelection => SelectedSiteIndex != -1;
    }
}
