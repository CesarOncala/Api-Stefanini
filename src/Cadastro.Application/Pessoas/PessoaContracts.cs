using Cadastro.Application.Cidades;
using Cadastro.Domain.PessoaAggregate;

namespace Cadastro.Application.Pessoas;

public sealed record CreatePessoaRequest(string Nome, string Cpf, int Idade, int CidadeId);

public sealed record UpdatePessoaRequest(string Nome, string Cpf, int Idade, int CidadeId);

public sealed record PessoaResponse(int Id, string Nome, string Cpf, int Idade, CidadeResponse Cidade)
{
    internal static PessoaResponse From(Pessoa pessoa) => new(
        pessoa.Id,
        pessoa.Nome,
        pessoa.Cpf,
        pessoa.Idade,
        CidadeResponse.From(pessoa.Cidade));
}
