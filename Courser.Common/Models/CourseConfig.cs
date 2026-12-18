using System.ComponentModel.DataAnnotations;

namespace Courser.Common.Models;

public class CourseConfig
{
    [Required]
    public required string Course { get; set; }

    public TimeSpan UpdateInterval { get; set; } = TimeSpan.FromMinutes(30);

    public string? NotesRoot { get; set; }

    [MinLength(1)]
    public string? WlanUserName { get; set; }

    [MinLength(1)]
    public string? WlanPassword { get; set; }

    [MinLength(1)]
    public Uri? LoginUri { get; set; }

    [MinLength(1)]
    public Uri LoginRedirectUri { get; set; } = new("http://www.msftconnecttest.com/redirect");
}
