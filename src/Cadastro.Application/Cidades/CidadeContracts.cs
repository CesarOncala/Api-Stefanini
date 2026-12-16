using Cadastro.Domain.CidadeAggregate;

namespace Cadastro.Application.Cidades;

public sealed record CreateCidadeRequest(string Nome, string Uf);

public sealed record UpdateCidadeRequest(string Nome, string Uf);

public sealed record CidadeResponse(int Id, string Nome, string Uf)
{
    internal static CidadeResponse From(Cidade cidade) => new(cidade.Id, cidade.Nome, cidade.Uf);
}

public sealed record CidadeDetailsResponse(int Id, string Nome, string Uf, IReadOnlyList<PessoaDaCidadeResponse> Pessoas)
{
    internal static CidadeDetailsResponse From(Cidade cidade) => new(
        cidade.Id,
        cidade.Nome,
        cidade.Uf,
        [.. cidade.Pessoas.OrderBy(p => p.Id).Select(p => new PessoaDaCidadeResponse(p.Id, p.Nome))]);
}

public sealed record PessoaDaCidadeResponse(int Id, string Nome);
