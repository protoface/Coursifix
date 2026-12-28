using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Courser.Common.Models;
using Courser.UI.Common.Controls;
using Courser.UI.Common.Interfaces;
using Courser.UI.Common.Utils;
using Eto.Forms;

namespace Courser.UI.Host.SettingsPages;

public partial class GeneralSettingsPage : ISettingsPage
{
    private readonly GeneralConfig _config;

    private DirectBinding<DateTime?> DataCacheTimeoutBinding => Binding.Property(_config, e => e.DataCacheTimeout)
        .Convert(f => (DateTime?)new DateTime(2001, 9, 11, 0, 0, 0).Add(f), f => f?.TimeOfDay ?? TimeSpan.FromMinutes(30));

    private StatefulBox<TextBox> _emailInputValidationBox;
    private StatefulBox<PasswordBox> _passwordInputValidationBox;


    public Control Content { get; }
    public string Header { get; }
    public bool InputsValid => !_emailInputValidationBox.HasValidationErrors() && !_passwordInputValidationBox.HasValidationErrors();

    public GeneralSettingsPage(GeneralConfig config)
    {
        _config = config;

        Header = "General";
        Content = new StackLayout(GeneralSettings(), LoginData());
    }

    [MemberNotNull(nameof(_emailInputValidationBox), nameof(_passwordInputValidationBox))]
    private GroupBox LoginData()
    {
        return new()
        {
            Text = "DHBW Login",
            Padding = new(10),
            Content = StackLayout.Stretched(
                new Label { Text = "Email" },
                _emailInputValidationBox = new StatefulBox<TextBox>(new TextBox().BindDirect(e => e.Text, _config, e => e.Email))
                    { ValidationHandlers = { new(c => EmailRegex().IsMatch(c.Text), "invalid email") } },
                new Label { Text = "Password" },
                _passwordInputValidationBox = new StatefulBox<PasswordBox>(new PasswordBox().BindDirect(e => e.Text, _config, e => e.Password))
                    { ValidationHandlers = { new(c => c.Text is { Length: >= 8 }, "password too short or empty") } }
            )
        };
    }

    private GroupBox GeneralSettings()
    {
        return new()
        {
            Text = "General",
            Padding = new(10),
            Content = StackLayout.Stretched(
                new Label() { Text = "Pin on Startup" },
                new CheckBox().BindDirect(e => e.Checked, _config, e => e.PinOnStartup),
                new Label() { Text = "Data cache timeout" },
                new DateTimePicker { Mode = DateTimePickerMode.Time, Value = new(2001, 9, 11, 0, 30, 0) }.BindDirect(e => e.Value, DataCacheTimeoutBinding)
            )
        };
    }

    [GeneratedRegex("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")]
    private partial Regex EmailRegex();
}