using Cadastro.Domain.Common;

namespace Cadastro.Domain.CidadeAggregate;

/// <summary>
/// The 26 Brazilian states plus the Federal District.
/// </summary>
public static class UnidadeFederativa
{
    private static readonly HashSet<string> Siglas = new(StringComparer.Ordinal)
    {
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA",
        "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO",
    };

    public static bool IsValid(string? uf) =>
        uf is not null && Siglas.Contains(uf.Trim().ToUpperInvariant());

    /// <summary>
    /// Returns the upper-case abbreviation, or throws <see cref="DomainException"/> when it is not a valid UF.
    /// </summary>
    public static string Normalize(string? uf)
    {
        if (!IsValid(uf))
        {
            throw new DomainException($"UF inválida: '{uf}'. Informe a sigla de um estado brasileiro, por exemplo SP.");
        }

        return uf!.Trim().ToUpperInvariant();
    }
}
