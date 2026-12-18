namespace Zomboid.Cli;

/// <summary>Розбір опцій виду "--name value".</summary>
internal sealed class CliOptions
{
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    public static CliOptions Parse(IEnumerable<string> args, IReadOnlyCollection<string> allowed)
    {
        var options = new CliOptions();
        var list = args.ToList();
        for (int i = 0; i < list.Count; i++)
        {
            string arg = list[i];
            if (!arg.StartsWith("--", StringComparison.Ordinal))
                throw new ArgumentException($"Unexpected argument '{arg}'.");

            string key = arg[2..];
            if (!allowed.Contains(key, StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException($"Unknown option '--{key}'.");
            if (i + 1 >= list.Count)
                throw new ArgumentException($"Option '--{key}' requires a value.");

            options._values[key] = list[++i];
        }
        return options;
    }

    public string? GetString(string key) => _values.GetValueOrDefault(key);

    public int? GetInt(string key)
    {
        if (!_values.TryGetValue(key, out var raw)) return null;
        return int.TryParse(raw, out int value)
            ? value
            : throw new ArgumentException($"Option '--{key}' must be an integer, got '{raw}'.");
    }
}
