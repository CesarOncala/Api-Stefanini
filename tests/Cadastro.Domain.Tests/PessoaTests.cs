using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;
using Cadastro.Domain.PessoaAggregate;

namespace Cadastro.Domain.Tests;

public sealed class PessoaTests
{
    private const string ValidCpf = "529.982.247-25";

    private readonly Cidade _campinas = Cidade.Create("Campinas", "SP");

    [Fact]
    public void Create_sets_the_properties_and_stores_the_cpf_as_digits()
    {
        var pessoa = Pessoa.Create(" Maria Silva ", ValidCpf, 30, _campinas);

        pessoa.Nome.ShouldBe("Maria Silva");
        pessoa.Cpf.ShouldBe("52998224725");
        pessoa.Idade.ShouldBe(30);
        pessoa.Cidade.ShouldBeSameAs(_campinas);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_requires_a_name(string? nome) =>
        Should.Throw<DomainException>(() => Pessoa.Create(nome!, ValidCpf, 30, _campinas))
            .Message.ShouldBe("O nome da pessoa é obrigatório.");

    [Fact]
    public void Create_rejects_names_longer_than_the_column() =>
        Should.Throw<DomainException>(() => Pessoa.Create(new string('a', Pessoa.NomeMaxLength + 1), ValidCpf, 30, _campinas));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("12345678900")]
    [InlineData("11111111111")]
    [InlineData("abc")]
    public void Create_rejects_an_invalid_cpf(string? cpf) =>
        Should.Throw<InvalidCpfException>(() => Pessoa.Create("Maria", cpf!, 30, _campinas));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_requires_a_positive_age(int idade) =>
        Should.Throw<InvalidIdadeException>(() => Pessoa.Create("Maria", ValidCpf, idade, _campinas));

    [Fact]
    public void Create_requires_an_existing_city() =>
        Should.Throw<DomainException>(() => Pessoa.Create("Maria", ValidCpf, 30, cidade: null))
            .Message.ShouldBe("A cidade informada não existe.");

    [Fact]
    public void Update_changes_every_property()
    {
        var pessoa = Pessoa.Create("Maria", ValidCpf, 30, _campinas);
        var recife = Cidade.Create("Recife", "PE");

        pessoa.Update("Maria Souza", "111.444.777-35", 31, recife);

        pessoa.Nome.ShouldBe("Maria Souza");
        pessoa.Cpf.ShouldBe("11144477735");
        pessoa.Idade.ShouldBe(31);
        pessoa.Cidade.ShouldBeSameAs(recife);
    }

    [Fact]
    public void Update_with_invalid_data_keeps_the_previous_state()
    {
        var pessoa = Pessoa.Create("Maria", ValidCpf, 30, _campinas);

        Should.Throw<InvalidIdadeException>(() => pessoa.Update("Outra", ValidCpf, 0, _campinas));

        pessoa.Nome.ShouldBe("Maria");
        pessoa.Idade.ShouldBe(30);
    }
}
