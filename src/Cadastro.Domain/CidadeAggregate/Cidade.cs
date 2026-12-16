using Cadastro.Domain.Common;
using Cadastro.Domain.PessoaAggregate;

namespace Cadastro.Domain.CidadeAggregate;

public sealed class Cidade
{
    public const int NomeMaxLength = 200;

    private readonly List<Pessoa> _pessoas = [];

    // Required by EF Core.
    private Cidade()
    {
    }

    public int Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string Uf { get; private set; } = string.Empty;

    public IReadOnlyCollection<Pessoa> Pessoas => _pessoas.AsReadOnly();

    public static Cidade Create(string nome, string uf)
    {
        var cidade = new Cidade();
        cidade.Update(nome, uf);
        return cidade;
    }

    public void Update(string nome, string uf)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new DomainException("O nome da cidade é obrigatório.");
        }

        nome = nome.Trim();
        if (nome.Length > NomeMaxLength)
        {
            throw new DomainException($"O nome da cidade deve ter no máximo {NomeMaxLength} caracteres.");
        }

        var normalizedUf = UnidadeFederativa.Normalize(uf);

        Nome = nome;
        Uf = normalizedUf;
    }
}
