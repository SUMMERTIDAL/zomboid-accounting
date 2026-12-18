using Zomboid.Core.Models;
using Zomboid.Core.Readers;
using Xunit;

namespace Zomboid.Tests;

public class CsvItemReaderTests
{
    private static List<Item> Read(string csv) => new CsvItemReader().Read(TestData.ToStream(csv)).ToList();

    [Fact]
    public void ReadsItemsFromSampleTable()
    {
        var items = Read(TestData.SampleCsv);

        Assert.Equal(4, items.Count);
        Assert.Equal(new Item(1, "Hammer", "Tool", Condition.Mint, 10), items[0]);
        Assert.Equal(new Item(2, "Nails", "Fasteners", Condition.Bad, 100), items[2]);
    }

    [Fact]
    public void SameIdWithDifferentConditionsProducesSeparateRows()
    {
        var items = Read(TestData.SampleCsv).Where(i => i.Id == 2).ToList();

        Assert.Equal(2, items.Count);
    }

    [Fact]
    public void ColumnOrderAndHeaderCaseDoNotMatter()
    {
        var items = Read("amount,CONDITION,name,Type,id\n7,good,Axe,Tool,9\n");

        Assert.Equal(new Item(9, "Axe", "Tool", Condition.Good, 7), items.Single());
    }

    [Fact]
    public void IgnoresExtraColumnsAndBlankRows()
    {
        var items = Read("ID,Name,Type,Condition,Amount,Notes\n1,Axe,Tool,Mint,1,sharp\n,,,,,\n");

        Assert.Equal(1, items.Count);
    }

    [Fact]
    public void ToleratesUtf8Bom()
    {
        var bytes = new byte[] { 0xEF, 0xBB, 0xBF }
            .Concat(System.Text.Encoding.UTF8.GetBytes("ID,Name,Type,Condition,Amount\n1,Axe,Tool,Mint,1\n"))
            .ToArray();

        var items = new CsvItemReader().Read(new MemoryStream(bytes)).ToList();

        Assert.Equal(1, items.Count);
    }

    [Fact]
    public void EmptyFileGivesNoItems()
    {
        Assert.Empty(Read(""));
    }

    [Fact]
    public void ThrowsWhenRequiredColumnIsMissing()
    {
        var ex = Assert.Throws<ItemFormatException>(() => Read("ID,Name,Type,Amount\n1,Axe,Tool,1\n"));

        Assert.Equal(1, ex.LineNumber);
        Assert.Contains("Condition", ex.Message);
    }

    [Theory]
    [InlineData("x,Axe,Tool,Mint,1", "ID")]
    [InlineData("1,Axe,Tool,Broken,1", "Condition")]
    [InlineData("1,Axe,Tool,3,1", "Condition")]
    [InlineData("1,Axe,Tool,Mint,abc", "Amount")]
    [InlineData("1,Axe,Tool,Mint,-5", "Amount")]
    [InlineData("1,,Tool,Mint,5", "Name")]
    public void ThrowsOnInvalidValueWithLineNumber(string row, string expectedInMessage)
    {
        var ex = Assert.Throws<ItemFormatException>(() => Read("ID,Name,Type,Condition,Amount\n" + row + "\n"));

        Assert.Equal(2, ex.LineNumber);
        Assert.Contains(expectedInMessage, ex.Message);
    }

    [Fact]
    public void ThrowsWhenRowHasTooFewFields()
    {
        var ex = Assert.Throws<ItemFormatException>(() => Read("ID,Name,Type,Condition,Amount\n1,Axe,Tool\n"));

        Assert.Equal(2, ex.LineNumber);
    }
}
