using Zomboid.Core.Models;
using Zomboid.Core.Readers;
using Xunit;

namespace Zomboid.Tests;

public class ItemReaderFactoryTests
{
    /// <summary>Імітація майбутнього JSON-рідера: показує, що розширення не вимагає змін в існуючому коді.</summary>
    private sealed class FakeJsonReader : IItemReader
    {
        public IReadOnlyCollection<string> SupportedExtensions { get; } = new[] { ".json" };

        public IEnumerable<Item> Read(Stream stream)
        {
            yield return new Item(100, "FromJson", "Test", Condition.Good, 1);
        }
    }

    [Fact]
    public void DefaultFactoryReadsCsvCaseInsensitiveExtension()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv, ".CSV");

        var items = ItemReaderFactory.CreateDefault().ReadAll(file.Path);

        Assert.Equal(4, items.Count);
    }

    [Fact]
    public void UnknownExtensionThrowsNotSupported()
    {
        Assert.Throws<NotSupportedException>(() => ItemReaderFactory.CreateDefault().GetReader("items.xml"));
    }

    [Fact]
    public void NewReaderCanBeRegisteredWithoutChangingExistingCode()
    {
        var factory = ItemReaderFactory.CreateDefault();
        factory.Register(new FakeJsonReader());
        using var file = new TestData.TempFile("{}", ".json");

        var items = factory.ReadAll(file.Path);

        Assert.Equal("FromJson", items.Single().Name);
    }

    [Fact]
    public void CatalogWorksWithAnyRegisteredReader()
    {
        var factory = ItemReaderFactory.CreateDefault();
        factory.Register(new FakeJsonReader());
        using var file = new TestData.TempFile("{}", ".json");

        var catalog = Zomboid.Core.Services.ItemCatalog.LoadFromFile(file.Path, factory);

        Assert.Equal(1, catalog.Count);
        Assert.Equal(1, catalog.GetById(100).Count);
    }
}
