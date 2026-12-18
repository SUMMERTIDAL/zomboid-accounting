using System.Text;
using Zomboid.Core.Models;

namespace Zomboid.Cli;

internal static class TableFormatter
{
    public static string Format(IReadOnlyList<Item> items)
    {
        string[] headers = { "ID", "Name", "Type", "Condition", "Amount" };
        var rows = items.Select(i => new[] { i.Id.ToString(), i.Name, i.Type, i.Condition.ToString(), i.Amount.ToString() }).ToList();

        var widths = headers.Select((h, c) => Math.Max(h.Length, rows.Count == 0 ? 0 : rows.Max(r => r[c].Length))).ToArray();

        var sb = new StringBuilder();
        AppendRow(sb, headers, widths);
        sb.AppendLine(string.Join("  ", widths.Select(w => new string('-', w))));
        foreach (var row in rows) AppendRow(sb, row, widths);
        return sb.ToString();
    }

    private static void AppendRow(StringBuilder sb, string[] cells, int[] widths)
    {
        for (int c = 0; c < cells.Length; c++)
        {
            if (c > 0) sb.Append("  ");
            // числові колонки (ID, Amount) вирівнюємо праворуч
            sb.Append(c is 0 or 4 ? cells[c].PadLeft(widths[c]) : cells[c].PadRight(widths[c]));
        }
        sb.AppendLine();
    }
}
