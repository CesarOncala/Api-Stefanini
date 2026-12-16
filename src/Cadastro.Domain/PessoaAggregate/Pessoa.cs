using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;

namespace Cadastro.Domain.PessoaAggregate;

public sealed class Pessoa
{
    public const int NomeMaxLength = 300;

    // Required by EF Core.
    private Pessoa()
    {
    }

    public int Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    /// <summary>CPF stored as 11 digits, without punctuation.</summary>
    public string Cpf { get; private set; } = string.Empty;

    public int Idade { get; private set; }

    public int CidadeId { get; private set; }

    public Cidade Cidade { get; private set; } = null!;

    /// <param name="cidade">The city the person lives in; <see langword="null"/> when it was not found.</param>
    public static Pessoa Create(string nome, string cpf, int idade, Cidade? cidade)
    {
        var pessoa = new Pessoa();
        pessoa.Update(nome, cpf, idade, cidade);
        return pessoa;
    }

    /// <param name="cidade">The city the person lives in; <see langword="null"/> when it was not found.</param>
    public void Update(string nome, string cpf, int idade, Cidade? cidade)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new DomainException("O nome da pessoa é obrigatório.");
        }

        nome = nome.Trim();
        if (nome.Length > NomeMaxLength)
        {
            throw new DomainException($"O nome da pessoa deve ter no máximo {NomeMaxLength} caracteres.");
        }

        if (!CpfValidator.IsValid(cpf))
        {
            throw new InvalidCpfException();
        }

        if (idade <= 0)
        {
            throw new InvalidIdadeException();
        }

        if (cidade is null)
        {
            throw new DomainException("A cidade informada não existe.");
        }

        Nome = nome;
        Cpf = CpfValidator.Normalize(cpf);
        Idade = idade;
        Cidade = cidade;
        CidadeId = cidade.Id;
    }
}
