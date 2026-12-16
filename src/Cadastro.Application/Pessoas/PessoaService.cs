using Cadastro.Application.Common;
using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;
using Cadastro.Domain.PessoaAggregate;
using Microsoft.Extensions.Logging;

namespace Cadastro.Application.Pessoas;

public sealed partial class PessoaService(
    IPessoaRepository pessoas,
    ICidadeRepository cidades,
    IUnitOfWork unitOfWork,
    ILogger<PessoaService> logger) : IPessoaService
{
    private const string Resource = "Pessoa";

    public async Task<IReadOnlyList<PessoaResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await pessoas.ListAsync(cancellationToken);
        return [.. result.Select(PessoaResponse.From)];
    }

    public async Task<PessoaResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var pessoa = await pessoas.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For(Resource, id);

        return PessoaResponse.From(pessoa);
    }

    public async Task<PessoaResponse> CreateAsync(CreatePessoaRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var cidade = await cidades.GetByIdAsync(request.CidadeId, cancellationToken);
        var pessoa = Pessoa.Create(request.Nome, request.Cpf, request.Idade, cidade);

        pessoas.Add(pessoa);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogCreated(pessoa.Id, pessoa.CidadeId);
        return PessoaResponse.From(pessoa);
    }

    public async Task<PessoaResponse> UpdateAsync(int id, UpdatePessoaRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var pessoa = await pessoas.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For(Resource, id);

        var cidade = request.CidadeId == pessoa.CidadeId
            ? pessoa.Cidade
            : await cidades.GetByIdAsync(request.CidadeId, cancellationToken);

        pessoa.Update(request.Nome, request.Cpf, request.Idade, cidade);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogUpdated(pessoa.Id);
        return PessoaResponse.From(pessoa);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var pessoa = await pessoas.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For(Resource, id);

        pessoas.Remove(pessoa);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogDeleted(id);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Pessoa {PessoaId} created in cidade {CidadeId}")]
    private partial void LogCreated(int pessoaId, int cidadeId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Pessoa {PessoaId} updated")]
    private partial void LogUpdated(int pessoaId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Pessoa {PessoaId} deleted")]
    private partial void LogDeleted(int pessoaId);
}
