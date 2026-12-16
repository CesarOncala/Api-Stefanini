namespace Cadastro.Application.Pessoas;

public interface IPessoaService
{
    Task<IReadOnlyList<PessoaResponse>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PessoaResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PessoaResponse> CreateAsync(CreatePessoaRequest request, CancellationToken cancellationToken = default);

    Task<PessoaResponse> UpdateAsync(int id, UpdatePessoaRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
