using Eto.Forms;

namespace Courser.UI.Common.Utils;

public static class UIThread
{
    public static void Invoke(Action action) => Application.Instance.Invoke(action);
    public static T Get<T>(Func<T> func) => Application.Instance.Invoke(func);

    public static void AsyncInvoke(Action action) => Application.Instance.AsyncInvoke(action);
    public static Task InvokeAsync(Func<Task> action) => Application.Instance.InvokeAsync(action);
    public static Task<T> GetAsync<T>(Func<T> func) => Application.Instance.InvokeAsync(func);
}
