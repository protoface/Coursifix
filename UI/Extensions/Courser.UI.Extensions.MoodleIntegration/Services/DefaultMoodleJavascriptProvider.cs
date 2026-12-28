using System.Diagnostics.CodeAnalysis;
using Courser.Common.Models;
using Courser.UI.Extensions.MoodleIntegration.Interfaces;
using Courser.UI.Extensions.MoodleIntegration.Models;

namespace Courser.UI.Extensions.MoodleIntegration.Services;

public class DefaultMoodleJavascriptProvider(GeneralConfig generalConfig, MoodleConfig moodleConfig) : IMoodleJavascriptProvider
{
    private const string LoginTypeSelectPath = "/simplesaml/module.php/multiauth/discovery";
    private const string LoginPath = "/simplesaml/module.php/core/loginuserpassorg";

    public string GetJavascriptForPath(string path) =>
        GetStyleScript(path) +
        path switch
        {
            LoginTypeSelectPath => LoginSelectScript,
            LoginPath when generalConfig is { Password.Length: not 0, Email.Length: not 0 } => LoginAutofillScript,
            _ => ""
        };

    private string GetStyleScript(string path) => moodleConfig.EnableDarkMode
        ? path is LoginTypeSelectPath or LoginPath ? DarkLoginStyleScript : DarkCssInjectScript
        : "";

    [StringSyntax("javascript")]
    private string LoginAutofillScript => $$"""
                                            if(window.courserLogin === true) return;
                                            [
                                                {prop: 'username', value: '{{generalConfig.Email}}'},
                                                {prop: 'password', value: '{{generalConfig.Password}}'},
                                                {prop: 'organization', value: '{{generalConfig.EmailDomain}}'}
                                            ].map(e => document.getElementById(e.prop).value = e.value);
                                            if(document.getElementsByClassName('message-box error').length === 0) {
                                                const submit_button = document.getElementById('submit_button');
                                                submit_button.click();
                                                submit_button.disabled = true;
                                            }
                                            window.courserLogin = true;
                                            """;

    [StringSyntax("javascript")] private const string DarkLoginStyleScript = """
                                                                             if(window.courserStyleApplied !== true) {
                                                                                 document.body.style.backgroundColor = "black";
                                                                                 document.body.style.color = "white";
                                                                                 document.getElementById("header").style.background = "black";
                                                                                 document.querySelector("#header #logo img").style.background = "transparent";
                                                                                 document.querySelector(".pure-form select").style.background = "black";
                                                                                 document.querySelector(".pure-form select").style.color = "white";
                                                                                 window.courserStyleApplied = true;                                                                         
                                                                             }

                                                                             """;

    [StringSyntax("javascript")] private const string LoginSelectScript = """
                                                                          if(window.courserSelected === true) return;
                                                                          document.getElementById('button-Student').click();
                                                                          window.courserSelected = true;
                                                                          """;

    [StringSyntax("javascript")] private static readonly string DarkCssInjectScript = $"""
                                                                                       if(window.styleInjected === true) return;
                                                                                       const node = document.createElement("style");
                                                                                       node.innerText = `{DarkCss()}`;
                                                                                       document.head.appendChild(node);
                                                                                       window.styleInjected = true;
                                                                                       """;

    private static string DarkCss()
    {
        using var stream = typeof(DefaultMoodleJavascriptProvider).Assembly.GetManifestResourceStream("moodle-dark-mode.css");
        using var reader = new StreamReader(stream!);
        return reader.ReadToEnd();
    }
}