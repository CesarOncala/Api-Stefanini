namespace Cadastro.Application.Cidades;

public interface ICidadeService
{
    Task<IReadOnlyList<CidadeResponse>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<CidadeDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<CidadeResponse> CreateAsync(CreateCidadeRequest request, CancellationToken cancellationToken = default);

    Task<CidadeResponse> UpdateAsync(int id, UpdateCidadeRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
