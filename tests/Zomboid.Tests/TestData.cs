using System.Text;
using Zomboid.Core.Models;

namespace Zomboid.Tests;

internal static class TestData
{
    public const string SampleCsv =
        "ID,Name,Type,Condition,Amount\n" +
        "1,Hammer,Tool,Mint,10\n" +
        "2,Nails,Fasteners,Good,450\n" +
        "2,Nails,Fasteners,Bad,100\n" +
        "3,Nail Gun,Tool,Average,5\n";

    public static MemoryStream ToStream(string text) => new(new UTF8Encoding(false).GetBytes(text));

    public static List<Item> SampleItems() => new()
    {
        new Item(1, "Hammer", "Tool", Condition.Mint, 10),
        new Item(2, "Nails", "Fasteners", Condition.Good, 450),
        new Item(2, "Nails", "Fasteners", Condition.Bad, 100),
        new Item(3, "Nail Gun", "Tool", Condition.Average, 5),
    };

    /// <summary>Створює тимчасовий файл і видаляє його після використання.</summary>
    public sealed class TempFile : IDisposable
    {
        public string Path { get; }

        public TempFile(string content, string extension = ".csv")
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid() + extension);
            File.WriteAllText(Path, content);
        }

        public void Dispose()
        {
            if (File.Exists(Path)) File.Delete(Path);
        }
    }
}
