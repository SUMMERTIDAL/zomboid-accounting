using Zomboid.Cli;
using Xunit;

namespace Zomboid.Tests;

public class CliAppTests
{
    private static (int Code, string Out, string Err) Run(params string[] args)
    {
        var o = new StringWriter();
        var e = new StringWriter();
        int code = new CliApp(o, e).Run(args);
        return (code, o.ToString(), e.ToString());
    }

    [Fact]
    public void NoArguments_PrintsUsageAndFails()
    {
        var (code, _, err) = Run();

        Assert.Equal(1, code);
        Assert.Contains("Usage", err);
    }

    [Fact]
    public void Help_ExitsWithZero()
    {
        var (code, output, _) = Run("--help");

        Assert.Equal(0, code);
        Assert.Contains("zomboid list", output);
    }

    [Fact]
    public void UnknownCommand_IsUsageError()
    {
        var (code, _, err) = Run("explode", "x.csv");

        Assert.Equal(1, code);
        Assert.Contains("Unknown command", err);
    }

    [Fact]
    public void MissingFile_ReturnsDataError()
    {
        var (code, _, err) = Run("list", Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".csv"));

        Assert.Equal(2, code);
        Assert.Contains("not found", err);
    }

    [Fact]
    public void List_PrintsFirstPageWithFooter()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, output, _) = Run("list", file.Path, "--page", "1", "--page-size", "2");

        Assert.Equal(0, code);
        Assert.Contains("Hammer", output);
        Assert.Contains("Nails", output);
        Assert.False(output.Contains("Nail Gun"));
        Assert.Contains("Page 1 of 2 (4 rows total)", output);
    }

    [Fact]
    public void List_PageBeyondEndGivesFriendlyMessage()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, output, _) = Run("list", file.Path, "--page", "9", "--page-size", "2");

        Assert.Equal(0, code);
        Assert.Contains("No items on this page", output);
    }

    [Fact]
    public void List_InvalidPageIsUsageError()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, _, err) = Run("list", file.Path, "--page", "0");

        Assert.Equal(1, code);
        Assert.Contains("Page number", err);
    }

    [Fact]
    public void Get_ShowsAllRowsOfId()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, output, _) = Run("get", file.Path, "--id", "2");

        Assert.Equal(0, code);
        Assert.Contains("Good", output);
        Assert.Contains("Bad", output);
    }

    [Fact]
    public void Get_UnknownIdSaysNotFound()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, output, _) = Run("get", file.Path, "--id", "42");

        Assert.Equal(0, code);
        Assert.Contains("No item with ID 42", output);
    }

    [Fact]
    public void Get_WithoutIdIsUsageError()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, _, err) = Run("get", file.Path);

        Assert.Equal(1, code);
        Assert.Contains("--id", err);
    }

    [Fact]
    public void Search_FindsByNameSubstring()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, output, _) = Run("search", file.Path, "--name", "nail");

        Assert.Equal(0, code);
        Assert.Contains("Nail Gun", output);
        Assert.False(output.Contains("Hammer"));
    }

    [Fact]
    public void Stats_ForAllItemsPrintsPercentages()
    {
        using var file = new TestData.TempFile("ID,Name,Type,Condition,Amount\n1,A,T,Mint,20\n2,B,T,Good,35\n3,C,T,Average,30\n4,D,T,Bad,15\n");

        var (code, output, _) = Run("stats", file.Path);

        Assert.Equal(0, code);
        Assert.Contains("Mint    — 20%", output);
        Assert.Contains("Good    — 35%", output);
        Assert.Contains("Average — 30%", output);
        Assert.Contains("Bad     — 15%", output);
    }

    [Fact]
    public void Stats_ForNamePrintsOnlyThatItem()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, output, _) = Run("stats", file.Path, "--name", "Nails");

        Assert.Equal(0, code);
        Assert.Contains("'Nails'", output);
        Assert.Contains("Good", output);
        Assert.Contains("81.82%", output);
    }

    [Fact]
    public void Stats_UnknownNameSaysNothingFound()
    {
        using var file = new TestData.TempFile(TestData.SampleCsv);

        var (code, output, _) = Run("stats", file.Path, "--name", "Unicorn");

        Assert.Equal(0, code);
        Assert.Contains("No items named 'Unicorn'", output);
    }

    [Fact]
    public void BrokenCsv_ReturnsDataErrorWithLineNumber()
    {
        using var file = new TestData.TempFile("ID,Name,Type,Condition,Amount\n1,Axe,Tool,Broken,1\n");

        var (code, _, err) = Run("list", file.Path);

        Assert.Equal(2, code);
        Assert.Contains("Line 2", err);
    }

    [Fact]
    public void UnsupportedExtension_ReturnsDataError()
    {
        using var file = new TestData.TempFile("<items/>", ".xml");

        var (code, _, err) = Run("list", file.Path);

        Assert.Equal(2, code);
        Assert.Contains("Unsupported", err);
    }
}
