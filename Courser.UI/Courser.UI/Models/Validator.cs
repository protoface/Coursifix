using System;

namespace Courser.UI.Models;

public record struct Validator<T>(Func<T, bool> Assert, string? ErrorMessage);
