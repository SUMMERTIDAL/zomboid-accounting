using System.Globalization;
using Zomboid.Core.Models;
using Zomboid.Core.Readers;
using Zomboid.Core.Services;

namespace Zomboid.Cli;

/// <summary>
/// Командний рядок: zomboid &lt;command&gt; &lt;file&gt; [options].
/// Коди завершення: 0 — успіх, 1 — помилка використання, 2 — помилка файлу/даних.
/// </summary>
public sealed class CliApp
{
    private const int DefaultPageSize = 20;

    private readonly TextWriter _out;
    private readonly TextWriter _err;
    private readonly ItemReaderFactory _factory;

    public CliApp(TextWriter output, TextWriter error, ItemReaderFactory? factory = null)
    {
        _out = output;
        _err = error;
        _factory = factory ?? ItemReaderFactory.CreateDefault();
    }

    public int Run(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage(_err);
            return 1;
        }
        if (args[0] is "-h" or "--help" or "help")
        {
            PrintUsage(_out);
            return 0;
        }

        string command = args[0].ToLowerInvariant();
        string[] allowed = command switch
        {
            "list" => new[] { "page", "page-size" },
            "get" => new[] { "id" },
            "search" => new[] { "name", "page", "page-size" },
            "stats" => new[] { "name" },
            _ => Array.Empty<string>()
        };
        if (command is not ("list" or "get" or "search" or "stats"))
            return UsageError($"Unknown command '{args[0]}'.");
        if (args.Length < 2)
            return UsageError("Missing <file> argument.");

        CliOptions options;
        try
        {
            options = CliOptions.Parse(args.Skip(2), allowed);
        }
        catch (ArgumentException ex)
        {
            return UsageError(ex.Message);
        }

        ItemCatalog catalog;
        try
        {
            catalog = ItemCatalog.LoadFromFile(args[1], _factory);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            _err.WriteLine($"Error: file '{args[1]}' not found.");
            return 2;
        }
        catch (Exception ex) when (ex is ItemFormatException or NotSupportedException or IOException)
        {
            _err.WriteLine($"Error: {ex.Message}");
            return 2;
        }

        try
        {
            return command switch
            {
                "list" => List(catalog, options),
                "get" => Get(catalog, options),
                "search" => Search(catalog, options),
                _ => Stats(catalog, options)
            };
        }
        catch (ArgumentException ex) // includes ArgumentOutOfRangeException
        {
            return UsageError(ex.Message);
        }
    }

    private int List(ItemCatalog catalog, CliOptions options)
    {
        var page = catalog.GetPage(options.GetInt("page") ?? 1, options.GetInt("page-size") ?? DefaultPageSize);
        PrintPage(page, "No items on this page.");
        return 0;
    }

    private int Get(ItemCatalog catalog, CliOptions options)
    {
        int? id = options.GetInt("id");
        if (id is null) return UsageError("Option '--id' is required.");

        var items = catalog.GetById(id.Value);
        if (items.Count == 0)
            _out.WriteLine($"No item with ID {id} found.");
        else
            _out.Write(TableFormatter.Format(items));
        return 0;
    }

    private int Search(ItemCatalog catalog, CliOptions options)
    {
        string? name = options.GetString("name");
        if (string.IsNullOrWhiteSpace(name)) return UsageError("Option '--name' is required.");

        var found = catalog.SearchByName(name);
        var page = Page<Item>.Create(found, options.GetInt("page") ?? 1, options.GetInt("page-size") ?? DefaultPageSize);
        PrintPage(page, $"No items matching '{name}' found.");
        return 0;
    }

    private int Stats(ItemCatalog catalog, CliOptions options)
    {
        string? name = options.GetString("name");
        var report = name is null ? catalog.GetConditionReport() : catalog.GetConditionReport(name);

        if (report.TotalAmount == 0)
        {
            _out.WriteLine(name is null ? "No items to calculate statistics." : $"No items named '{name}' found.");
            return 0;
        }

        _out.WriteLine(name is null
            ? $"Condition statistics for all items (total amount: {report.TotalAmount}):"
            : $"Condition statistics for '{name}' (total amount: {report.TotalAmount}):");

        int width = report.Shares.Max(s => s.Condition.ToString().Length);
        foreach (var share in report.Shares)
            _out.WriteLine($"{share.Condition.ToString().PadRight(width)} — {FormatPercent(share.Percent)}");
        return 0;
    }

    private void PrintPage(Page<Item> page, string emptyMessage)
    {
        if (page.TotalItems == 0 || page.Items.Count == 0)
        {
            _out.WriteLine(page.TotalItems == 0
                ? emptyMessage
                : $"{emptyMessage} Total pages: {page.TotalPages}.");
            return;
        }

        _out.Write(TableFormatter.Format(page.Items));
        _out.WriteLine($"Page {page.PageNumber} of {page.TotalPages} ({page.TotalItems} rows total)");
    }

    private static string FormatPercent(double percent)
        => Math.Round(percent, 2).ToString("0.##", CultureInfo.InvariantCulture) + "%";

    private int UsageError(string message)
    {
        _err.WriteLine($"Error: {message}");
        _err.WriteLine();
        PrintUsage(_err);
        return 1;
    }

    private static void PrintUsage(TextWriter writer)
    {
        writer.WriteLine("""
            Zomboid Accounting System — облік предметів першої необхідності

            Usage:
              zomboid list   <file> [--page N] [--page-size N]   Show all items, page by page
              zomboid get    <file> --id N                       Get item by ID
              zomboid search <file> --name TEXT [--page N] [--page-size N]
                                                                 Search items by name (substring, case-insensitive)
              zomboid stats  <file> [--name TEXT]                Percentage by condition (all items, or items with the given name)
              zomboid help                                       Show this help

            Default page size: 20.
            """);
    }
}
