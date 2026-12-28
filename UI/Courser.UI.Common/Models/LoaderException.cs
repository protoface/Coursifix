namespace Courser.UI.Common.Models;

public class LoaderException(string file, Exception exception) : Exception(file, exception)
{
    public string FilePath => Message;
}