namespace Zomboid.Core.Readers;

/// <summary>Файл має некоректний формат. LineNumber — номер рядка у файлі (з 1).</summary>
public sealed class ItemFormatException : Exception
{
    public int LineNumber { get; }

    public ItemFormatException(int lineNumber, string message)
        : base($"Line {lineNumber}: {message}")
    {
        LineNumber = lineNumber;
    }
}
