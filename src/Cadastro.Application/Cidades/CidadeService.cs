using Cadastro.Application.Common;
using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Cadastro.Application.Cidades;

public sealed partial class CidadeService(
    ICidadeRepository cidades,
    IUnitOfWork unitOfWork,
    ILogger<CidadeService> logger) : ICidadeService
{
    private const string Resource = "Cidade";

    public async Task<IReadOnlyList<CidadeResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await cidades.ListAsync(cancellationToken);
        return [.. result.Select(CidadeResponse.From)];
    }

    public async Task<CidadeDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var cidade = await cidades.GetByIdWithPessoasAsync(id, cancellationToken)
            ?? throw NotFoundException.For(Resource, id);

        return CidadeDetailsResponse.From(cidade);
    }

    public async Task<CidadeResponse> CreateAsync(CreateCidadeRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var cidade = Cidade.Create(request.Nome, request.Uf);
        cidades.Add(cidade);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogCreated(cidade.Id, cidade.Uf);
        return CidadeResponse.From(cidade);
    }

    public async Task<CidadeResponse> UpdateAsync(int id, UpdateCidadeRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var cidade = await cidades.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For(Resource, id);

        cidade.Update(request.Nome, request.Uf);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogUpdated(cidade.Id);
        return CidadeResponse.From(cidade);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var cidade = await cidades.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For(Resource, id);

        cidades.Remove(cidade);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogDeleted(id);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Cidade {CidadeId} created in {Uf}")]
    private partial void LogCreated(int cidadeId, string uf);

    [LoggerMessage(Level = LogLevel.Information, Message = "Cidade {CidadeId} updated")]
    private partial void LogUpdated(int cidadeId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Cidade {CidadeId} deleted")]
    private partial void LogDeleted(int cidadeId);
}
