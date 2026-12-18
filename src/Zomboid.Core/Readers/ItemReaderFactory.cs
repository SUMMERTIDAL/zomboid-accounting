using Zomboid.Core.Models;

namespace Zomboid.Core.Readers;

/// <summary>
/// Реєстр читачів за розширенням файлу. Точка розширення бібліотеки:
/// для JSON/XML достатньо викликати <see cref="Register"/> з новим <see cref="IItemReader"/>.
/// </summary>
public sealed class ItemReaderFactory
{
    private readonly Dictionary<string, IItemReader> _readers = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Фабрика з усіма вбудованими читачами (зараз — CSV).</summary>
    public static ItemReaderFactory CreateDefault()
    {
        var factory = new ItemReaderFactory();
        factory.Register(new CsvItemReader());
        return factory;
    }

    public void Register(IItemReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        foreach (var ext in reader.SupportedExtensions)
            _readers[Normalize(ext)] = reader;
    }

    public IItemReader GetReader(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string ext = Normalize(Path.GetExtension(path));
        return _readers.TryGetValue(ext, out var reader)
            ? reader
            : throw new NotSupportedException($"Unsupported file format '{ext}'. Supported: {string.Join(", ", _readers.Keys.Order())}.");
    }

    /// <summary>Читає всі предмети з файлу, обравши читача за розширенням.</summary>
    public IReadOnlyList<Item> ReadAll(string path)
    {
        var reader = GetReader(path);
        using var stream = File.OpenRead(path);
        return reader.Read(stream).ToList();
    }

    private static string Normalize(string ext) =>
        ext.Length > 0 && ext[0] != '.' ? "." + ext : ext;
}
