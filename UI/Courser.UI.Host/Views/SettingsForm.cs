using System.Collections.ObjectModel;
using Courser.Common.Interfaces;
using Courser.Common.Interfaces.Settings;
using Courser.UI.Common.Interfaces;
using Courser.UI.Common.Utils;
using Eto.Drawing;
using Eto.Forms;
using Microsoft.VisualBasic;

namespace Courser.UI.Host.Views;

internal sealed class SettingsForm : Form
{
    private readonly IEnumerable<ISettingsPage> _pages;
    private readonly ISettingsTransaction _transaction;
    private readonly TabControl _tabControl = new();

    public SettingsForm(IEnumerable<ISettingsPage> pages, ISettingsManager settingsManager)
    {
        _pages = pages;
        _transaction = settingsManager.StartTransaction();

        Title = "Settings";
        Size = new(600, 400);

        foreach (var settingsPage in _pages)
        {
            _tabControl.Pages.Add(new SettingsTabPage(settingsPage));
        }

        Content = new TableLayout(
            TableRow.Scaled(_tabControl),
            new TableRow(
                new StackLayout(
                    new Button((_, _) => Save())
                    {
                        Text = "Save", BackgroundColor = SystemColors.Highlight,
                        TextColor = SystemColors.HighlightText
                    })
                {
                    Orientation = Orientation.Vertical,
                    HorizontalContentAlignment = HorizontalAlignment.Right
                })
        ) { Padding = new(5) };
    }

    protected override void OnLoadComplete(EventArgs e)
    {
        foreach (var page in _pages)
        {
            page.LoadComplete();
        }

        base.OnLoadComplete(e);
    }

    void Save()
    {
        foreach (var tabPage in _tabControl.Pages)
        {
            if (tabPage is SettingsTabPage settingsTabPage && !settingsTabPage.Check()) return;
        }

        _transaction.Commit();

        Close();
    }

    private class SettingsTabPage : TabPage
    {
        private readonly ISettingsPage _settingsPage;

        public SettingsTabPage(ISettingsPage settingsPage) : base(
            new Scrollable
            {
                Style = "no-horizontal",
                Border = BorderType.None,
                Content = settingsPage.Content
            }, new(5))
        {
            _settingsPage = settingsPage;
            Text = settingsPage.Header;
        }

        public bool Check()
        {
            if (_settingsPage.InputsValid) return true;
            Focus();
            return false;
        }
    }
}