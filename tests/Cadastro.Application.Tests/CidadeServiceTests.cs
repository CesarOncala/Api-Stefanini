using Cadastro.Application.Cidades;
using Cadastro.Application.Common;
using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;
using Microsoft.Extensions.Logging.Abstractions;

namespace Cadastro.Application.Tests;

public sealed class CidadeServiceTests
{
    private readonly ICidadeRepository _cidades = Substitute.For<ICidadeRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CidadeService _service;

    public CidadeServiceTests()
    {
        _service = new CidadeService(_cidades, _unitOfWork, NullLogger<CidadeService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetAllAsync_maps_every_city()
    {
        _cidades.ListAsync(Ct).Returns([Cidade.Create("Campinas", "SP"), Cidade.Create("Recife", "PE")]);

        var result = await _service.GetAllAsync(Ct);

        result.Select(c => (c.Nome, c.Uf)).ShouldBe([("Campinas", "SP"), ("Recife", "PE")]);
    }

    [Fact]
    public async Task GetByIdAsync_throws_not_found_for_an_unknown_id()
    {
        _cidades.GetByIdWithPessoasAsync(42, Ct).Returns((Cidade?)null);

        var ex = await Should.ThrowAsync<NotFoundException>(() => _service.GetByIdAsync(42, Ct));

        ex.Message.ShouldBe("Cidade com id 42 não foi encontrada.");
    }

    [Fact]
    public async Task CreateAsync_adds_the_city_and_saves()
    {
        var response = await _service.CreateAsync(new CreateCidadeRequest("Campinas", "sp"), Ct);

        response.Nome.ShouldBe("Campinas");
        response.Uf.ShouldBe("SP");
        _cidades.Received(1).Add(Arg.Is<Cidade>(c => c.Nome == "Campinas"));
        await _unitOfWork.Received(1).SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task CreateAsync_does_not_save_when_the_domain_rejects_the_city()
    {
        await Should.ThrowAsync<DomainException>(() => _service.CreateAsync(new CreateCidadeRequest("Campinas", "XX"), Ct));

        _cidades.DidNotReceive().Add(Arg.Any<Cidade>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_changes_the_city_and_saves()
    {
        var cidade = Cidade.Create("Campinas", "SP");
        _cidades.GetByIdAsync(1, Ct).Returns(cidade);

        var response = await _service.UpdateAsync(1, new UpdateCidadeRequest("Santos", "SP"), Ct);

        response.Nome.ShouldBe("Santos");
        cidade.Nome.ShouldBe("Santos");
        await _unitOfWork.Received(1).SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task UpdateAsync_throws_not_found_for_an_unknown_id()
    {
        _cidades.GetByIdAsync(7, Ct).Returns((Cidade?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.UpdateAsync(7, new UpdateCidadeRequest("Santos", "SP"), Ct));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_removes_the_city_and_saves()
    {
        var cidade = Cidade.Create("Campinas", "SP");
        _cidades.GetByIdAsync(1, Ct).Returns(cidade);

        await _service.DeleteAsync(1, Ct);

        _cidades.Received(1).Remove(cidade);
        await _unitOfWork.Received(1).SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task DeleteAsync_throws_not_found_for_an_unknown_id()
    {
        _cidades.GetByIdAsync(7, Ct).Returns((Cidade?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.DeleteAsync(7, Ct));

        _cidades.DidNotReceive().Remove(Arg.Any<Cidade>());
    }
}
