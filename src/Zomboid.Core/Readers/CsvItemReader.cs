using System.Globalization;
using System.Text;
using Zomboid.Core.Models;

namespace Zomboid.Core.Readers;

/// <summary>
/// Читає .csv, експортований з Google Sheets. Перший рядок — заголовок
/// (ID, Name, Type, Condition, Amount). Порядок колонок довільний, регістр не важливий,
/// зайві колонки ігноруються.
/// </summary>
public sealed class CsvItemReader : IItemReader
{
    private static readonly string[] RequiredColumns = { "ID", "Name", "Type", "Condition", "Amount" };

    public IReadOnlyCollection<string> SupportedExtensions { get; } = new[] { ".csv" };

    public IEnumerable<Item> Read(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        return ReadIterator(stream);
    }

    private static IEnumerable<Item> ReadIterator(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 64 * 1024, leaveOpen: true);

        Dictionary<string, int>? columns = null;

        foreach (var record in CsvParser.Parse(reader))
        {
            if (record.Fields.All(string.IsNullOrWhiteSpace))
                continue; // порожній рядок (Google Sheets інколи додає ",,,,")

            if (columns is null)
            {
                columns = MapHeader(record);
                continue;
            }

            yield return ParseItem(record, columns);
        }
    }

    private static Dictionary<string, int> MapHeader(CsvRecord header)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < header.Fields.Length; i++)
            map.TryAdd(header.Fields[i].Trim(), i);

        var missing = RequiredColumns.Where(c => !map.ContainsKey(c)).ToList();
        if (missing.Count > 0)
            throw new ItemFormatException(header.LineNumber, $"Missing required column(s): {string.Join(", ", missing)}.");

        return map;
    }

    private static Item ParseItem(CsvRecord record, Dictionary<string, int> columns)
    {
        int line = record.LineNumber;
        int maxIndex = columns.Values.Max();
        if (record.Fields.Length <= maxIndex)
            throw new ItemFormatException(line, $"Expected at least {maxIndex + 1} fields, got {record.Fields.Length}.");

        string Get(string column) => record.Fields[columns[column]].Trim();

        if (!int.TryParse(Get("ID"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
            throw new ItemFormatException(line, $"Invalid ID '{Get("ID")}'.");

        string name = Get("Name");
        if (name.Length == 0)
            throw new ItemFormatException(line, "Name must not be empty.");

        string conditionText = Get("Condition");
        if (conditionText.Length == 0 || !char.IsLetter(conditionText[0]) ||
            !Enum.TryParse(conditionText, ignoreCase: true, out Condition condition))
            throw new ItemFormatException(line, $"Invalid Condition '{conditionText}'. Expected: {string.Join(", ", Enum.GetNames<Condition>())}.");

        if (!int.TryParse(Get("Amount"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int amount) || amount < 0)
            throw new ItemFormatException(line, $"Invalid Amount '{Get("Amount")}'. Expected a non-negative integer.");

        return new Item(id, name, Get("Type"), condition, amount);
    }
}
