using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace DatabaseApi.Tests;

public class DatabaseSeedMappingTests
{
    [Fact]
    public void CulturalEventsSeed_SourceItemIds_AreCompleteUniqueAndPositive()
    {
        var seed = File.ReadAllText(RepoPath("src/database/02_initial_data.sql"));
        var sourceItemIds = ExtractSourceItemIds(seed);

        sourceItemIds.Should().HaveCount(571);
        sourceItemIds.Should().OnlyContain(id => id > 0);
        sourceItemIds.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void CulturalEventsSeed_SourceItemIds_MatchHistoricalMapping()
    {
        var seed = File.ReadAllText(RepoPath("src/database/02_initial_data.sql"));
        var mapping = LoadHistoricalMapping();
        var seedRows = ExtractSeedRows(seed);

        seedRows.Should().HaveCount(mapping.Count);

        foreach (var row in seedRows)
        {
            mapping.Should().ContainKey(Normalize(row.Title));
            row.SourceItemId.Should().Be(mapping[Normalize(row.Title)]);
        }
    }

    [Fact]
    public void CulturalEventsSeed_DudaBrack_UsesExpectedHistoricalItemId()
    {
        var seed = File.ReadAllText(RepoPath("src/database/02_initial_data.sql"));
        var row = ExtractSeedRows(seed)
            .Single(r => Normalize(r.Title) == "DUDA BRACK - CACO DE VIDRO");

        row.SourceItemId.Should().Be(3);
    }

    [Fact]
    public void VenuesSeed_AventuraVenues_AreFlaggedByStableIds()
    {
        var seed = File.ReadAllText(RepoPath("src/database/02_initial_data.sql"));
        var venues = ExtractVenueRows(seed).ToDictionary(v => v.Id);

        venues["9a936b3f-4220-5945-ba63-00d3a5e868ed"].AventuraVenue.Should().BeFalse();
        venues["aca34322-7bb7-5dbd-a043-986c278d9d62"].AventuraVenue.Should().BeTrue();
        venues["ad6d2f62-c702-570b-a143-6f6bbc8534d7"].AventuraVenue.Should().BeTrue();
        venues["1a085e0d-cba3-5ebc-ae92-ccd24d94763f"].AventuraVenue.Should().BeTrue();
        venues["0f0bd09d-7407-5eda-b0a2-668fd7f99801"].AventuraVenue.Should().BeTrue();
        venues["df35b0b7-9b55-5b0d-92ef-03aa667ee0f8"].AventuraVenue.Should().BeTrue();
    }

    private static IReadOnlyList<int> ExtractSourceItemIds(string seed) =>
        ExtractSeedRows(seed).Select(row => row.SourceItemId).ToList();

    private static IReadOnlyList<(int SourceItemId, string Title)> ExtractSeedRows(string seed)
    {
        var block = Regex.Match(
            seed,
            @"INSERT INTO cultural_events[\s\S]*?;\s*\n\s*INSERT INTO sessions",
            RegexOptions.Multiline).Value;

        block.Should().NotBeEmpty();

        return Regex.Matches(
                block,
                @"^\s*\('[0-9a-f-]{36}',\s*(\d+),\s*'((?:''|[^'])*)',",
                RegexOptions.Multiline)
            .Select(match => (
                SourceItemId: int.Parse(match.Groups[1].Value),
                Title: match.Groups[2].Value.Replace("''", "'")))
            .ToList();
    }

    private static IReadOnlyList<(string Id, string Name, bool AventuraVenue)> ExtractVenueRows(string seed)
    {
        var block = Regex.Match(
            seed,
            @"INSERT INTO venues[\s\S]*?;\s*\n\s*INSERT INTO cultural_events",
            RegexOptions.Multiline).Value;

        block.Should().NotBeEmpty();

        return Regex.Matches(
                block,
                @"^\s*\('(?<id>[0-9a-f-]{36})',\s*'(?<name>(?:''|[^'])*)',\s*'(?:''|[^'])*',\s*(?<flag>TRUE|FALSE),",
                RegexOptions.Multiline)
            .Select(match => (
                Id: match.Groups["id"].Value,
                Name: match.Groups["name"].Value.Replace("''", "'"),
                AventuraVenue: match.Groups["flag"].Value == "TRUE"))
            .ToList();
    }

    private static Dictionary<string, int> LoadHistoricalMapping()
    {
        var csv = File.ReadAllText(RepoPath("src/dataset/item_id_mapping.csv"));
        return ParseCsv(csv)
            .Skip(1)
            .Where(row => row.Count >= 2)
            .ToDictionary(row => Normalize(row[1]), row => int.Parse(row[0]));
    }

    private static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = string.Empty;
        var inQuotes = false;

        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            var next = i + 1 < text.Length ? text[i + 1] : '\0';

            if (inQuotes)
            {
                if (ch == '"' && next == '"')
                {
                    field += '"';
                    i++;
                }
                else if (ch == '"')
                {
                    inQuotes = false;
                }
                else
                {
                    field += ch;
                }
            }
            else if (ch == '"')
            {
                inQuotes = true;
            }
            else if (ch == ',')
            {
                row.Add(field);
                field = string.Empty;
            }
            else if (ch == '\n')
            {
                row.Add(field.TrimEnd('\r'));
                rows.Add(row);
                row = [];
                field = string.Empty;
            }
            else
            {
                field += ch;
            }
        }

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field);
            rows.Add(row);
        }

        return rows;
    }

    private static string Normalize(string value) =>
        Regex.Replace(
                new string(
                    value.Normalize(System.Text.NormalizationForm.FormD)
                        .Where(ch => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) != System.Globalization.UnicodeCategory.NonSpacingMark)
                        .Select(ch => ch switch
                        {
                            '“' or '”' => '"',
                            '‘' or '’' or '´' or '`' => '\'',
                            _ => ch
                        })
                        .ToArray()),
                @"\s+",
                " ")
            .Trim()
            .Trim('\'', '"')
            .ToUpperInvariant();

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
