namespace Cadastro.Domain.CidadeAggregate;

public interface ICidadeRepository
{
    Task<IReadOnlyList<Cidade>> ListAsync(CancellationToken cancellationToken = default);

    Task<Cidade?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Cidade?> GetByIdWithPessoasAsync(int id, CancellationToken cancellationToken = default);

    void Add(Cidade cidade);

    void Remove(Cidade cidade);
}
