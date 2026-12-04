using DatabaseApi.Models;
using DatabaseApi.Repositories;
using FluentAssertions;
using Moq;
using MongoDB.Driver;
using Xunit;

namespace DatabaseApi.Tests;

public class InteractionRepositoryTests
{
    private readonly Mock<IMongoCollection<Interaction>> _mockCollection;
    private readonly InteractionRepository _sut;

    public InteractionRepositoryTests()
    {
        _mockCollection = new Mock<IMongoCollection<Interaction>>();
        _sut = new InteractionRepository(_mockCollection.Object);
    }

    [Fact]
    public async Task InsertAsync_CallsInsertOneAsync_Once()
    {
        var interaction = new Interaction { UserId = "u1", Type = "view" };

        _mockCollection
            .Setup(x => x.InsertOneAsync(
                It.IsAny<Interaction>(),
                It.IsAny<InsertOneOptions?>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _sut.InsertAsync(interaction);

        _mockCollection.Verify(x => x.InsertOneAsync(
            interaction,
            It.IsAny<InsertOneOptions?>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetForExportAsync_ReturnsCursorItems()
    {
        var interactions = new List<Interaction>
        {
            new() { UserId = "u1", Type = "view" },
            new() { UserId = "u2", Type = "click" }
        };

        SetupFindAsync(interactions);

        var result = await _sut.GetForExportAsync(null, 1000);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetForExportAsync_ClampsLimitTo5000()
    {
        FindOptions<Interaction, Interaction>? captured = null;

        var mockCursor = BuildEmptyCursor();
        _mockCollection
            .Setup(x => x.FindAsync(
                It.IsAny<FilterDefinition<Interaction>>(),
                It.IsAny<FindOptions<Interaction, Interaction>?>(),
                It.IsAny<CancellationToken>()))
            .Callback<FilterDefinition<Interaction>, FindOptions<Interaction, Interaction>?, CancellationToken>(
                (_, opts, _) => captured = opts)
            .ReturnsAsync(mockCursor.Object);

        await _sut.GetForExportAsync(null, 99_999);

        captured!.Limit.Should().Be(5000);
    }

    [Fact]
    public async Task GetForExportAsync_WithSince_PassesDateFilter()
    {
        FilterDefinition<Interaction>? capturedFilter = null;
        var since = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var mockCursor = BuildEmptyCursor();
        _mockCollection
            .Setup(x => x.FindAsync(
                It.IsAny<FilterDefinition<Interaction>>(),
                It.IsAny<FindOptions<Interaction, Interaction>?>(),
                It.IsAny<CancellationToken>()))
            .Callback<FilterDefinition<Interaction>, FindOptions<Interaction, Interaction>?, CancellationToken>(
                (f, _, _) => capturedFilter = f)
            .ReturnsAsync(mockCursor.Object);

        await _sut.GetForExportAsync(since, 100);

        // A filter was passed (not empty)
        capturedFilter.Should().NotBeNull();
        capturedFilter.Should().NotBe(Builders<Interaction>.Filter.Empty);
    }

    // ---- helpers ----

    private void SetupFindAsync(List<Interaction> items)
    {
        var mockCursor = new Mock<IAsyncCursor<Interaction>>();
        mockCursor.SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);
        mockCursor.Setup(x => x.Current).Returns(items);

        _mockCollection
            .Setup(x => x.FindAsync(
                It.IsAny<FilterDefinition<Interaction>>(),
                It.IsAny<FindOptions<Interaction, Interaction>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
    }

    private static Mock<IAsyncCursor<Interaction>> BuildEmptyCursor()
    {
        var mock = new Mock<IAsyncCursor<Interaction>>();
        mock.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);
        mock.Setup(x => x.Current).Returns([]);
        return mock;
    }
}
