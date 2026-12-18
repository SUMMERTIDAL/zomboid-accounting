using System.Text;

namespace Zomboid.Core.Readers;

internal readonly record struct CsvRecord(int LineNumber, string[] Fields);

/// <summary>
/// Потоковий парсер CSV (RFC 4180): лапки, подвоєні лапки "", переноси рядків усередині лапок,
/// CRLF/LF. Читає по символах, тому не завантажує весь файл у пам'ять.
/// </summary>
internal static class CsvParser
{
    public static IEnumerable<CsvRecord> Parse(TextReader reader, char delimiter = ',')
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        bool inQuotes = false, fieldWasQuoted = false, hasContent = false;
        int line = 1, recordStart = 1;
        int c;

        while ((c = reader.Read()) != -1)
        {
            char ch = (char)c;

            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (reader.Peek() == '"') { reader.Read(); field.Append('"'); }
                    else inQuotes = false;
                }
                else
                {
                    if (ch == '\n') line++;
                    field.Append(ch);
                }
                continue;
            }

            if (ch == '"' && field.Length == 0 && !fieldWasQuoted)
            {
                inQuotes = true;
                fieldWasQuoted = true;
                hasContent = true;
            }
            else if (ch == delimiter)
            {
                fields.Add(field.ToString());
                field.Clear();
                fieldWasQuoted = false;
                hasContent = true;
            }
            else if (ch == '\r')
            {
                // ігноруємо: кінець рядка обробляється по '\n'
            }
            else if (ch == '\n')
            {
                if (hasContent || field.Length > 0)
                {
                    fields.Add(field.ToString());
                    yield return new CsvRecord(recordStart, fields.ToArray());
                }
                fields.Clear();
                field.Clear();
                fieldWasQuoted = false;
                hasContent = false;
                line++;
                recordStart = line;
            }
            else
            {
                field.Append(ch);
                hasContent = true;
            }
        }

        if (inQuotes)
            throw new ItemFormatException(recordStart, "Unterminated quoted field.");

        if (hasContent || field.Length > 0)
        {
            fields.Add(field.ToString());
            yield return new CsvRecord(recordStart, fields.ToArray());
        }
    }
}
