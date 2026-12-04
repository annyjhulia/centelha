using DatabaseApi.Cache;
using FluentAssertions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace DatabaseApi.Tests.Cache;

/// <summary>
/// Testes unitários do <see cref="CatalogCache"/> — componente introduzido na Sprint 5
/// (#342) para aliviar o caminho de leitura do catálogo. Cobre regras de negócio do cache:
/// MISS (executa a factory e armazena), HIT (serve do cache sem reexecutar), entrada inválida
/// (resultado nulo não é cacheado) e falha de dependência (exceção da factory propaga sem
/// poluir o cache). Determinísticos e sem rede: usam <see cref="MemoryDistributedCache"/> real.
/// </summary>
public class CatalogCacheTests
{
    private readonly MemoryDistributedCache _backing =
        new(Options.Create(new MemoryDistributedCacheOptions()));
    private readonly CatalogCache _sut;

    public CatalogCacheTests()
    {
        _sut = new CatalogCache(_backing, NullLogger<CatalogCache>.Instance);
    }

    private sealed record Sample(int Id, string Name);

    // ---------- Cenário positivo: MISS popula e devolve ----------

    [Fact]
    public async Task GetOrSetAsync_WhenKeyMissing_InvokesFactoryAndReturnsValue()
    {
        var calls = 0;
        Func<Task<Sample?>> factory = () => { calls++; return Task.FromResult<Sample?>(new Sample(1, "Hamlet")); };

        var result = await _sut.GetOrSetAsync("show:1", factory);

        calls.Should().Be(1);
        result.Should().BeEquivalentTo(new Sample(1, "Hamlet"));
    }

    [Fact]
    public async Task GetOrSetAsync_OnMiss_StoresUnderPrefixedKey()
    {
        await _sut.GetOrSetAsync("show:42", () => Task.FromResult<Sample?>(new Sample(42, "Fausto")));

        // A política de chave do cache prefixa com "catalog:"; o valor cru deve estar lá.
        var raw = await _backing.GetAsync("catalog:show:42");
        raw.Should().NotBeNull();
    }

    // ---------- HIT: segunda chamada serve do cache sem reexecutar a factory ----------

    [Fact]
    public async Task GetOrSetAsync_OnSecondCall_ServesFromCache_WithoutInvokingFactoryAgain()
    {
        var calls = 0;
        Func<Task<Sample?>> factory = () => { calls++; return Task.FromResult<Sample?>(new Sample(7, "Otelo")); };

        var first = await _sut.GetOrSetAsync("show:7", factory);
        var second = await _sut.GetOrSetAsync("show:7", factory);

        calls.Should().Be(1, "a segunda leitura deve ser HIT e não tocar a factory (= não tocar o banco)");
        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public async Task GetOrSetAsync_OnHit_ReturnsDeserializedCopy_NotSameReference()
    {
        var original = new Sample(9, "Macbeth");
        await _sut.GetOrSetAsync("show:9", () => Task.FromResult<Sample?>(original));

        var hit = await _sut.GetOrSetAsync("show:9", () => Task.FromResult<Sample?>(null));

        hit.Should().NotBeSameAs(original);          // veio do JSON do cache, não da factory
        hit.Should().BeEquivalentTo(original);        // mas é equivalente por valor
    }

    [Fact]
    public async Task GetOrSetAsync_DistinctKeys_AreIsolated()
    {
        var a = await _sut.GetOrSetAsync("show:a", () => Task.FromResult<Sample?>(new Sample(1, "A")));
        var b = await _sut.GetOrSetAsync("show:b", () => Task.FromResult<Sample?>(new Sample(2, "B")));

        a!.Name.Should().Be("A");
        b!.Name.Should().Be("B");
    }

    // ---------- Entrada inexistente: cache negativo de curta duração ----------

    [Fact]
    public async Task GetOrSetAsync_WhenFactoryReturnsNull_CachesNegatively_WithoutReInvoking()
    {
        var calls = 0;
        Func<Task<Sample?>> nullFactory = () => { calls++; return Task.FromResult<Sample?>(null); };

        var first = await _sut.GetOrSetAsync("missing", nullFactory);
        var second = await _sut.GetOrSetAsync("missing", nullFactory);

        first.Should().BeNull();
        second.Should().BeNull();
        // Cache negativo (TTL curto): a 2ª leitura é HIT na sentinela de nulo e não
        // reexecuta a factory, evitando reconsultar o banco para IDs inexistentes.
        calls.Should().Be(1, "um resultado nulo é cacheado por curto período (negative caching)");
        (await _backing.GetAsync("catalog:missing")).Should().NotBeNull("a sentinela de nulo deve estar no cache");
    }

    // ---------- Falha de dependência: exceção da factory propaga e nada é cacheado ----------

    [Fact]
    public async Task GetOrSetAsync_WhenFactoryThrows_PropagatesException_AndCachesNothing()
    {
        Func<Task<Sample?>> faultyFactory = () => throw new InvalidOperationException("falha no repositório");

        var act = async () => await _sut.GetOrSetAsync("show:err", faultyFactory);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("falha no repositório");
        (await _backing.GetAsync("catalog:show:err")).Should().BeNull();
    }
}
