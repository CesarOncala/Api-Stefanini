using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;

namespace Cadastro.Domain.Tests;

public sealed class CidadeTests
{
    [Fact]
    public void Create_sets_trimmed_name_and_upper_case_uf()
    {
        var cidade = Cidade.Create("  Campinas ", "sp");

        cidade.Nome.ShouldBe("Campinas");
        cidade.Uf.ShouldBe("SP");
        cidade.Pessoas.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_requires_a_name(string? nome) =>
        Should.Throw<DomainException>(() => Cidade.Create(nome!, "SP"))
            .Message.ShouldBe("O nome da cidade é obrigatório.");

    [Fact]
    public void Create_rejects_names_longer_than_the_column() =>
        Should.Throw<DomainException>(() => Cidade.Create(new string('a', Cidade.NomeMaxLength + 1), "SP"));

    [Fact]
    public void Create_accepts_a_name_with_the_maximum_length() =>
        Cidade.Create(new string('a', Cidade.NomeMaxLength), "SP").Nome.Length.ShouldBe(Cidade.NomeMaxLength);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("XX")]
    [InlineData("SPX")]
    [InlineData("S")]
    public void Create_rejects_an_invalid_uf(string? uf) =>
        Should.Throw<DomainException>(() => Cidade.Create("Campinas", uf!))
            .Message.ShouldStartWith("UF inválida");

    [Fact]
    public void Update_changes_name_and_uf()
    {
        var cidade = Cidade.Create("Campinas", "SP");

        cidade.Update("Belo Horizonte", "mg");

        cidade.Nome.ShouldBe("Belo Horizonte");
        cidade.Uf.ShouldBe("MG");
    }

    [Fact]
    public void Update_with_invalid_data_keeps_the_previous_state()
    {
        var cidade = Cidade.Create("Campinas", "SP");

        Should.Throw<DomainException>(() => cidade.Update("Outra", "ZZ"));

        cidade.Nome.ShouldBe("Campinas");
        cidade.Uf.ShouldBe("SP");
    }

    [Fact]
    public void All_27_federative_units_are_accepted()
    {
        string[] ufs =
        [
            "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA",
            "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO",
        ];

        ufs.ShouldAllBe(uf => UnidadeFederativa.IsValid(uf));
    }
}
