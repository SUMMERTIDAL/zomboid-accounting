using Zomboid.Core.Readers;
using Xunit;

namespace Zomboid.Tests;

public class CsvParserTests
{
    private static List<CsvRecord> Parse(string text) => CsvParser.Parse(new StringReader(text)).ToList();

    [Fact]
    public void ParsesSimpleRecords()
    {
        var records = Parse("a,b,c\n1,2,3\n");

        Assert.Equal(2, records.Count);
        Assert.Equal(new[] { "a", "b", "c" }, records[0].Fields);
        Assert.Equal(new[] { "1", "2", "3" }, records[1].Fields);
    }

    [Fact]
    public void HandlesCrLfAndMissingTrailingNewline()
    {
        var records = Parse("a,b\r\n1,2");

        Assert.Equal(2, records.Count);
        Assert.Equal(new[] { "1", "2" }, records[1].Fields);
    }

    [Fact]
    public void HandlesQuotedFieldWithDelimiter()
    {
        var records = Parse("1,\"Rope, 10m\",Tool\n");

        Assert.Equal(new[] { "1", "Rope, 10m", "Tool" }, records[0].Fields);
    }

    [Fact]
    public void HandlesEscapedQuotesAndEmbeddedNewline()
    {
        var records = Parse("1,\"He said \"\"hi\"\"\",\"line1\nline2\"\n2,x,y\n");

        Assert.Equal(2, records.Count);
        Assert.Equal("He said \"hi\"", records[0].Fields[1]);
        Assert.Equal("line1\nline2", records[0].Fields[2]);
        Assert.Equal(3, records[1].LineNumber); // рядок враховує перенос усередині лапок
    }

    [Fact]
    public void KeepsEmptyFields()
    {
        var records = Parse("1,,3\n");

        Assert.Equal(new[] { "1", "", "3" }, records[0].Fields);
    }

    [Fact]
    public void SkipsCompletelyEmptyLines()
    {
        var records = Parse("a,b\n\n\n1,2\n");

        Assert.Equal(2, records.Count);
    }

    [Fact]
    public void ReportsLineNumbers()
    {
        var records = Parse("a\nb\nc\n");

        Assert.Equal(new[] { 1, 2, 3 }, records.Select(r => r.LineNumber).ToArray());
    }

    [Fact]
    public void ThrowsOnUnterminatedQuote()
    {
        var ex = Assert.Throws<ItemFormatException>(() => Parse("1,\"abc\n"));

        Assert.Equal(1, ex.LineNumber);
    }
}
