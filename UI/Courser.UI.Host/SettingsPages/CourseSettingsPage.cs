using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Courser.Common.Interfaces;
using Courser.Common.Models;
using Courser.UI.Common.Controls;
using Courser.UI.Common.Interfaces;
using Courser.UI.Common.Utils;
using Eto.Forms;

namespace Courser.UI.Host.SettingsPages;

public class CourseSettingsPage : ISettingsPage
{
    private readonly CourseConfig _courseConfig;
    private readonly IDhbwAppApi _dhbwAppApi;
    private readonly CourseSelectionViewModel _courseSelectionViewModel = new();


    private StatefulBox<DropDown> _siteInputValidationBox, _courseInputValidationBox;


    public Control Content { get; }
    public string Header { get; }

    public bool InputsValid => !_siteInputValidationBox.HasValidationErrors() && !_courseInputValidationBox.HasValidationErrors();

    public CourseSettingsPage(CourseConfig courseConfig, IDhbwAppApi dhbwAppApi)
    {
        _courseConfig = courseConfig;
        _dhbwAppApi = dhbwAppApi;

        Header = "Course";
        Content = CourseData();
    }

    [MemberNotNull(nameof(_siteInputValidationBox), nameof(_courseInputValidationBox))]
    private StackLayout CourseData() => StackLayout.Stretched(
        new Label { Text = "Course ID" },
        _siteInputValidationBox = new StatefulBox<DropDown>(new DropDown()
            .BindDirect(e => e.DataStore, _courseSelectionViewModel, e => e.AvailableSites)
            .BindDirect(e => e.SelectedIndex, _courseSelectionViewModel, e => e.SelectedSiteIndex))
        {
            ValidationHandlers = { new(box => box is { SelectedIndex: not -1 }, "Please select a site") }
        },
        _courseInputValidationBox = new StatefulBox<DropDown>(new DropDown()
            .BindDirect(e => e.SelectedIndex, _courseSelectionViewModel, e => e.SelectedCourseIndex)
            .BindDirect(e => e.DataStore, _courseSelectionViewModel, e => e.CoursesForSite)
            .BindDirect(e => e.Enabled, _courseSelectionViewModel, e => e.EnableCourseSelection))
        {
            ValidationHandlers = { new(box => box is { SelectedIndex: not -1 }, "Please select a course") }
        }
    );

    public void LoadComplete()
    {
        _ = Task.Run(async () =>
        {
            var courses = await _dhbwAppApi.GetAllCourses() switch
            {
                string[] result => result,
                Error error => [error.Message]
            };
            UIThread.Invoke(() =>
            {
                _courseSelectionViewModel.AvailableCourses = [.. courses.Order()];
                _courseSelectionViewModel.AvailableSites = [.. courses.Select(f => f.Split('-', 2)[0]).Distinct()];
                _courseSelectionViewModel.SelectedSiteIndex = _courseSelectionViewModel.AvailableSites.IndexOf(_courseConfig.Course.Split('-', 2)[0]);
                _courseSelectionViewModel.SelectedCourseIndex = _courseSelectionViewModel.CoursesForSite.IndexOf(_courseConfig.Course);
            });
            _courseSelectionViewModel.PropertyChanged += SyncChangesToConfig;
        });
    }

    private void SyncChangesToConfig(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CourseSelectionViewModel.SelectedCourseIndex) || _courseSelectionViewModel.SelectedCourseIndex < 0) return;
        _courseConfig.Course = _courseSelectionViewModel.CoursesForSite[_courseSelectionViewModel.SelectedCourseIndex];
    }

    private sealed class CourseSelectionViewModel : ViewModel<CourseSelectionViewModel>
    {
        public int SelectedCourseIndex { get; set => SetAndRaise(ref field, value); } = -1;

        public int SelectedSiteIndex { get; set => SetAndRaise(ref field, value, [nameof(EnableCourseSelection), nameof(CoursesForSite)]); } = -1;

        public string[] AvailableCourses { get; set => SetAndRaise(ref field, value); } = [];

        public string[] AvailableSites { get; set => SetAndRaise(ref field, value); } = [];
        private int _cachedForSite = -1;

        public string[] CoursesForSite
        {
            get
            {
                if (!EnableCourseSelection) return [];
                if (_cachedForSite == SelectedSiteIndex) return field!;

                _cachedForSite = SelectedSiteIndex;
                var sitePrefix = AvailableSites[SelectedSiteIndex];
                return field = [.. AvailableCourses.Where(e => e.StartsWith(sitePrefix))];
            }
        }

        public bool EnableCourseSelection => SelectedSiteIndex != -1;
    }
}