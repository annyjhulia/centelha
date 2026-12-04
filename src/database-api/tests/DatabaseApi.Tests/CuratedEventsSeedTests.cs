using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace DatabaseApi.Tests;

/// <summary>
/// Garante que os 50 espetaculos curados (src/database/curadoria_espetaculos.md) foram
/// inseridos no seed do catalogo com descricao, periodo e link reais, respeitando as
/// restricoes do schema (ordem de datas e regex de purchase_link).
/// </summary>
public class CuratedEventsSeedTests
{
    private const string PlaceholderStart = "2021-01-01 00:00:00";

    // purchase_link CHECK definido em src/database/01_create_database.sql
    private static readonly Regex PurchaseLink =
        new(@"^https?://[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}(/\S*)?$", RegexOptions.Compiled);

    // Titulos da curadoria que diferem do titulo historico do seed por subtitulo.
    private static readonly Dictionary<string, string> ManualTitleMap = new()
    {
        ["VIVA O POVO BRASILEIRO"] = "VIVA O POVO BRASILEIRO [DE NAE A DAFE]",
    };

    [Fact]
    public void CuratedEvents_EnrichedSet_MatchesCurationDoc()
    {
        var curated = LoadCuratedTitles()
            .Select(t => ManualTitleMap.TryGetValue(t, out var mapped) ? mapped : t)
            .ToHashSet();
        var enriched = EnrichedRows().Select(r => Normalize(r.Title)).ToHashSet();

        curated.Should().HaveCount(50);
        enriched.Should().BeEquivalentTo(curated);
    }

    [Fact]
    public void EnrichedEvents_HaveCompleteAndOrderedDateRange()
    {
        foreach (var row in EnrichedRows())
        {
            row.End.Should().NotBeNull($"o evento curado '{row.Title}' deve ter end_date");
            string.CompareOrdinal(row.End!, row.Start).Should().BeGreaterOrEqualTo(
                0, $"end_date deve ser >= start_date em '{row.Title}'");
        }
    }

    [Fact]
    public void AllPurchaseLinks_SatisfySchemaCheckConstraint()
    {
        foreach (var row in AllRows().Where(r => r.Link is not null))
            PurchaseLink.IsMatch(row.Link!).Should()
                .BeTrue($"purchase_link fora do padrao do schema em '{row.Title}': {row.Link}");
    }

    [Fact]
    public void VivaOPovoBrasileiro_TrickyTitle_WasEnriched()
    {
        var row = AllRows().Single(r => r.Title.Contains("VIVA O POVO BRASILEIRO"));
        row.Start.Should().NotBe(PlaceholderStart);
    }

    [Fact]
    public void ANovicaRebelde_HasExpectedCuratedData()
    {
        var row = AllRows().Single(r => Normalize(r.Title) == "A NOVICA REBELDE");

        row.Description.Should().Contain("Larissa Manoela");
        row.Start.Should().Be("2024-01-06 00:00:00");
        row.End.Should().Be("2024-12-05 00:00:00");
        row.Link.Should().NotBeNull();
    }

    // ---------- parsing helpers ----------

    private sealed record SeedRow(string Title, string Description, string Start, string? End, string? Link);

    private static readonly Regex RowRx = new(
        @"\('[0-9a-f-]{36}',\s*\d+,\s*'(?<title>(?:''|[^'])*)',\s*'(?<desc>(?:''|[^'])*)',\s*(?:TRUE|FALSE),\s*'(?<start>[^']*)',\s*(?:'(?<end>[^']*)'|NULL),\s*(?:'(?<link>(?:''|[^'])*)'|NULL)",
        RegexOptions.Compiled);

    private static IReadOnlyList<SeedRow> AllRows()
    {
        var seed = File.ReadAllText(RepoPath("src/database/02_initial_data.sql"));
        var block = Regex.Match(seed, @"INSERT INTO cultural_events[\s\S]*?;\s*\n\s*INSERT INTO sessions").Value;
        block.Should().NotBeEmpty();

        return RowRx.Matches(block).Select(m => new SeedRow(
            Title: m.Groups["title"].Value.Replace("''", "'"),
            Description: m.Groups["desc"].Value.Replace("''", "'"),
            Start: m.Groups["start"].Value,
            End: m.Groups["end"].Success ? m.Groups["end"].Value : null,
            Link: m.Groups["link"].Success ? m.Groups["link"].Value.Replace("''", "'") : null)).ToList();
    }

    private static IEnumerable<SeedRow> EnrichedRows() =>
        AllRows().Where(r => r.Start != PlaceholderStart);

    private static IReadOnlyCollection<string> LoadCuratedTitles()
    {
        var md = File.ReadAllText(RepoPath("src/database/curadoria_espetaculos.md"));
        var titles = new List<string>();
        foreach (var line in md.Split('\n'))
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith('|') || trimmed.StartsWith("| Titulo")) continue;
            var cells = trimmed.Trim('|').Split('|').Select(c => c.Trim()).ToArray();
            if (cells.Length < 11 || cells[0].Length == 0 || cells.All(c => c.All(ch => ch is '-' or ' ')))
                continue;
            titles.Add(Normalize(cells[0]));
        }
        return titles;
    }

    private static string Normalize(string value)
    {
        var noMarks = new string(value
            .Replace('–', '-').Replace('—', '-')
            .Normalize(NormalizationForm.FormD)
            .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            .ToArray());
        noMarks = Regex.Replace(noMarks, "[\"']", " ");
        noMarks = Regex.Replace(noMarks, @"\s*([?\-])\s*", " $1 ");
        return Regex.Replace(noMarks, @"\s+", " ").Trim().ToUpperInvariant();
    }

    private static string RepoPath(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
                return candidate;
            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException($"Could not locate repository file {relativePath}.");
    }
}
