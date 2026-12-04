using DatabaseApi.Data;
using FluentAssertions;
using MongoDB.Driver;
using Xunit;

namespace DatabaseApi.Tests;

public class InteractionIndexDefinitionsTests
{
    [Fact]
    public void Create_DefinesExpectedIndexNames()
    {
        var indexes = InteractionIndexDefinitions.Create();

        indexes.Select(index => index.Options.Name).Should().BeEquivalentTo(
            InteractionIndexDefinitions.UserCreatedAtIndexName,
            InteractionIndexDefinitions.TypeCreatedAtIndexName,
            InteractionIndexDefinitions.EventTypeIndexName,
            InteractionIndexDefinitions.CreatedAtTtlIndexName);
    }

    [Fact]
    public void Create_DefinesCreatedAtTtlIndexWith180DaysRetention()
    {
        var ttlIndex = FindByName(InteractionIndexDefinitions.CreatedAtTtlIndexName);

        ttlIndex.Options.ExpireAfter.Should().Be(TimeSpan.FromDays(180));
        ttlIndex.Options.ExpireAfter.Should().Be(InteractionIndexDefinitions.InteractionRetention);
    }

    [Fact]
    public void Create_DefinesPartialEventIndexBecauseEventIdIsOptional()
    {
        var eventIndex = FindByName(InteractionIndexDefinitions.EventTypeIndexName);

        eventIndex.Options.PartialFilterExpression.Should().NotBeNull();
        eventIndex.Options.Sparse.Should().NotBeTrue();
    }

    private static CreateIndexModel<Models.Interaction> FindByName(string name) =>
        InteractionIndexDefinitions.Create().Single(index => index.Options.Name == name);
}
