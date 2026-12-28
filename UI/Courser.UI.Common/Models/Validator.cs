namespace Courser.UI.Common.Models;

public record struct Validator<T>(Func<T, bool> Assert, string? ErrorMessage);
