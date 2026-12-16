using Cadastro.Application.Common;
using Cadastro.Application.Pessoas;
using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;
using Cadastro.Domain.PessoaAggregate;
using Microsoft.Extensions.Logging.Abstractions;

namespace Cadastro.Application.Tests;

public sealed class PessoaServiceTests
{
    private const string ValidCpf = "529.982.247-25";

    private readonly IPessoaRepository _pessoas = Substitute.For<IPessoaRepository>();
    private readonly ICidadeRepository _cidades = Substitute.For<ICidadeRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly PessoaService _service;

    public PessoaServiceTests()
    {
        _service = new PessoaService(_pessoas, _cidades, _unitOfWork, NullLogger<PessoaService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetAllAsync_maps_people_with_their_city()
    {
        var campinas = Cidade.Create("Campinas", "SP");
        _pessoas.ListAsync(Ct).Returns([Pessoa.Create("Maria", ValidCpf, 30, campinas)]);

        var result = await _service.GetAllAsync(Ct);

        var maria = result.ShouldHaveSingleItem();
        maria.Nome.ShouldBe("Maria");
        maria.Cpf.ShouldBe("52998224725");
        maria.Cidade.Nome.ShouldBe("Campinas");
    }

    [Fact]
    public async Task GetByIdAsync_throws_not_found_for_an_unknown_id()
    {
        _pessoas.GetByIdAsync(3, Ct).Returns((Pessoa?)null);

        var ex = await Should.ThrowAsync<NotFoundException>(() => _service.GetByIdAsync(3, Ct));

        ex.Message.ShouldBe("Pessoa com id 3 não foi encontrada.");
    }

    [Fact]
    public async Task CreateAsync_links_the_person_to_the_city_and_saves()
    {
        var campinas = Cidade.Create("Campinas", "SP");
        _cidades.GetByIdAsync(10, Ct).Returns(campinas);

        var response = await _service.CreateAsync(new CreatePessoaRequest("Maria", ValidCpf, 30, 10), Ct);

        response.Nome.ShouldBe("Maria");
        response.Cidade.Nome.ShouldBe("Campinas");
        _pessoas.Received(1).Add(Arg.Is<Pessoa>(p => p.Cidade == campinas));
        await _unitOfWork.Received(1).SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task CreateAsync_rejects_an_unknown_city_without_saving()
    {
        _cidades.GetByIdAsync(99, Ct).Returns((Cidade?)null);

        var ex = await Should.ThrowAsync<DomainException>(() => _service.CreateAsync(new CreatePessoaRequest("Maria", ValidCpf, 30, 99), Ct));

        ex.Message.ShouldBe("A cidade informada não existe.");
        _pessoas.DidNotReceive().Add(Arg.Any<Pessoa>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_rejects_an_invalid_cpf_without_saving()
    {
        _cidades.GetByIdAsync(10, Ct).Returns(Cidade.Create("Campinas", "SP"));

        await Should.ThrowAsync<InvalidCpfException>(() => _service.CreateAsync(new CreatePessoaRequest("Maria", "123", 30, 10), Ct));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_keeping_the_same_city_does_not_look_it_up_again()
    {
        var campinas = Cidade.Create("Campinas", "SP");
        var pessoa = Pessoa.Create("Maria", ValidCpf, 30, campinas);
        _pessoas.GetByIdAsync(1, Ct).Returns(pessoa);

        var response = await _service.UpdateAsync(1, new UpdatePessoaRequest("Maria Souza", ValidCpf, 31, pessoa.CidadeId), Ct);

        response.Nome.ShouldBe("Maria Souza");
        response.Idade.ShouldBe(31);
        await _cidades.DidNotReceive().GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task UpdateAsync_moves_the_person_to_another_city()
    {
        var pessoa = Pessoa.Create("Maria", ValidCpf, 30, Cidade.Create("Campinas", "SP"));
        var recife = Cidade.Create("Recife", "PE");
        _pessoas.GetByIdAsync(1, Ct).Returns(pessoa);
        _cidades.GetByIdAsync(20, Ct).Returns(recife);

        var response = await _service.UpdateAsync(1, new UpdatePessoaRequest("Maria", ValidCpf, 30, 20), Ct);

        response.Cidade.Nome.ShouldBe("Recife");
        pessoa.Cidade.ShouldBeSameAs(recife);
    }

    [Fact]
    public async Task UpdateAsync_throws_not_found_for_an_unknown_id()
    {
        _pessoas.GetByIdAsync(5, Ct).Returns((Pessoa?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.UpdateAsync(5, new UpdatePessoaRequest("Maria", ValidCpf, 30, 1), Ct));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_removes_the_person_and_saves()
    {
        var pessoa = Pessoa.Create("Maria", ValidCpf, 30, Cidade.Create("Campinas", "SP"));
        _pessoas.GetByIdAsync(1, Ct).Returns(pessoa);

        await _service.DeleteAsync(1, Ct);

        _pessoas.Received(1).Remove(pessoa);
        await _unitOfWork.Received(1).SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task DeleteAsync_throws_not_found_for_an_unknown_id()
    {
        _pessoas.GetByIdAsync(5, Ct).Returns((Pessoa?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.DeleteAsync(5, Ct));

        _pessoas.DidNotReceive().Remove(Arg.Any<Pessoa>());
    }
}
