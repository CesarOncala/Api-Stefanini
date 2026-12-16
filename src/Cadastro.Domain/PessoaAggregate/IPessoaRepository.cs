namespace Cadastro.Domain.PessoaAggregate;

public interface IPessoaRepository
{
    /// <summary>Lists every person with its city loaded.</summary>
    Task<IReadOnlyList<Pessoa>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets a person with its city loaded, or <see langword="null"/>.</summary>
    Task<Pessoa?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    void Add(Pessoa pessoa);

    void Remove(Pessoa pessoa);
}
