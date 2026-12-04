using System.Reflection;
using DatabaseApi.Repositories;
using FluentAssertions;
using Xunit;

namespace DatabaseApi.Tests;

public class InteractionRepositoryContractTests
{
    [Fact]
    public void IInteractionRepository_ExposesOnlyInsertAndExportOperations()
    {
        var methods = typeof(IInteractionRepository)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Select(method => method.Name)
            .ToList();

        methods.Should().BeEquivalentTo(
            nameof(IInteractionRepository.InsertAsync),
            nameof(IInteractionRepository.GetForExportAsync));

        methods.Should().NotContain(method =>
            method.Contains("Update", StringComparison.OrdinalIgnoreCase) ||
            method.Contains("Delete", StringComparison.OrdinalIgnoreCase) ||
            method.Contains("Patch", StringComparison.OrdinalIgnoreCase) ||
            method.Contains("Replace", StringComparison.OrdinalIgnoreCase));
    }
}
