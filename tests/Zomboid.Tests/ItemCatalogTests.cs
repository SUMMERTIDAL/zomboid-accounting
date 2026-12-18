using Zomboid.Core.Models;
using Zomboid.Core.Services;
using Xunit;

namespace Zomboid.Tests;

public class ItemCatalogTests
{
    private static ItemCatalog Catalog() => new(TestData.SampleItems());

    [Fact]
    public void GetById_ReturnsAllRowsWithThatId()
    {
        var items = Catalog().GetById(2);

        Assert.Equal(2, items.Count);
        Assert.True(items.All(i => i.Name == "Nails"));
    }

    [Fact]
    public void GetById_UnknownIdReturnsEmpty()
    {
        Assert.Empty(Catalog().GetById(999));
    }

    [Fact]
    public void SearchByName_IsCaseInsensitiveSubstring()
    {
        var found = Catalog().SearchByName("nAiL");

        Assert.Equal(3, found.Count); // Nails x2 + Nail Gun
    }

    [Fact]
    public void SearchByName_NoMatchReturnsEmpty()
    {
        Assert.Empty(Catalog().SearchByName("zzz"));
    }

    [Fact]
    public void SearchByName_BlankQueryThrows()
    {
        Assert.Throws<ArgumentException>(() => Catalog().SearchByName("  "));
    }

    [Fact]
    public void GetPage_ReturnsRequestedSlice()
    {
        var page = Catalog().GetPage(2, 3);

        Assert.Equal(1, page.Items.Count);
        Assert.Equal(3, page.Items[0].Id);
        Assert.Equal(4, page.TotalItems);
        Assert.Equal(2, page.TotalPages);
    }

    [Fact]
    public void GetPage_BeyondLastPageIsEmptyButKeepsTotals()
    {
        var page = Catalog().GetPage(10, 3);

        Assert.Empty(page.Items);
        Assert.Equal(4, page.TotalItems);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(-1, 5)]
    public void GetPage_InvalidArgumentsThrow(int pageNumber, int pageSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Catalog().GetPage(pageNumber, pageSize));
    }

    [Fact]
    public void GetPage_WorksForHugeCatalogs()
    {
        var items = Enumerable.Range(1, 150_000).Select(i => new Item(i, $"Item {i}", "T", Condition.Good, 1));
        var catalog = new ItemCatalog(items);

        var last = catalog.GetPage(15, 10_000);

        Assert.Equal(10_000, last.Items.Count);
        Assert.Equal(150_000, last.Items[^1].Id);
        Assert.Equal(15, last.TotalPages);
    }

    [Fact]
    public void ConditionReport_ForAllItemsIsWeightedByAmount()
    {
        var report = Catalog().GetConditionReport(); // total 565

        Assert.Equal(565, report.TotalAmount);
        Assert.Equal(4, report.Shares.Count);
        Assert.Equal(10 * 100.0 / 565, report.Shares.Single(s => s.Condition == Condition.Mint).Percent, 6);
        Assert.Equal(450 * 100.0 / 565, report.Shares.Single(s => s.Condition == Condition.Good).Percent, 6);
        Assert.Equal(100.0, report.Shares.Sum(s => s.Percent), 6);
    }

    [Fact]
    public void ConditionReport_ForNameUsesExactCaseInsensitiveMatch()
    {
        var report = Catalog().GetConditionReport("nails");

        Assert.Equal(550, report.TotalAmount);
        Assert.Equal(450 * 100.0 / 550, report.Shares.Single(s => s.Condition == Condition.Good).Percent, 6);
        Assert.Equal(100 * 100.0 / 550, report.Shares.Single(s => s.Condition == Condition.Bad).Percent, 6);
        Assert.Equal(0.0, report.Shares.Single(s => s.Condition == Condition.Mint).Percent, 6);
    }

    [Fact]
    public void ConditionReport_ForUnknownNameIsEmpty()
    {
        var report = Catalog().GetConditionReport("Unicorn");

        Assert.Equal(0, report.TotalAmount);
        Assert.True(report.Shares.All(s => s.Percent == 0));
    }

    [Fact]
    public void LoadFromFile_ReadsCsv()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var catalog = ItemCatalog.LoadFromFile(file.Path);

        Assert.Equal(4, catalog.Count);
    }

    [Fact]
    public void LoadFromFile_MissingFileThrows()
    {
        Assert.Throws<FileNotFoundException>(() => ItemCatalog.LoadFromFile(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".csv")));
    }
}
