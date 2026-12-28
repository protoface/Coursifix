using System.Runtime.CompilerServices;

namespace Courser.Common.Models;

public readonly union Result<T>(T, Error) where T : notnull;

public readonly union Maybe<T>(T?, Error)
{
    public static Maybe<T> Empty => null!;
}

public readonly union Result(Ok, Error);

public readonly struct Ok;

static class ResultExtensions
{
    extension(object)
    {
        public static Maybe<T> Catch<T>(Func<T> func)
        {
            try
            {
                return func();
            }
            catch (Exception e)
            {
                return new Error(e);
            }
        }

        public static async Task<Maybe<T>> Catch<T>(Func<Task<T>> func)
        {
            try
            {
                return await func();
            }
            catch (Exception e)
            {
                return new Error(e);
            }
        }
    }
}

public sealed class Error(string message, Exception? ex = null, [CallerMemberName] string memberName = "")
{
    public Error(Exception ex, [CallerMemberName] string memberName = "") : this(ex.Message, ex, memberName)
    {
    }

    public string Message { get; } = message;
    public Exception? Ex { get; } = ex;
    public string MemberName { get; } = memberName;

    public static implicit operator Error(Exception ex) => new(ex);

    public override string ToString() => Ex != null ? Ex.ToString() : string.IsNullOrWhiteSpace(MemberName) ? Message : $"{MemberName}: {Message}";
}