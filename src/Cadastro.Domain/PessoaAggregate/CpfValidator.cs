namespace Cadastro.Domain.PessoaAggregate;

/// <summary>
/// Brazilian individual taxpayer id (CPF) validation, using the two mod-11 check digits.
/// </summary>
public static class CpfValidator
{
    public const int Length = 11;

    /// <summary>
    /// Removes the usual punctuation ("123.456.789-09" becomes "12345678909").
    /// </summary>
    public static string Normalize(string cpf)
    {
        ArgumentNullException.ThrowIfNull(cpf);
        return cpf.Trim().Replace(".", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal);
    }

    public static bool IsValid(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
        {
            return false;
        }

        var digits = Normalize(cpf);
        if (digits.Length != Length || !digits.All(char.IsAsciiDigit))
        {
            return false;
        }

        // Sequences such as 111.111.111-11 pass the checksum but are not valid CPFs.
        if (digits.All(c => c == digits[0]))
        {
            return false;
        }

        return digits[9] - '0' == CheckDigit(digits, 9)
            && digits[10] - '0' == CheckDigit(digits, 10);
    }

    private static int CheckDigit(string digits, int count)
    {
        var sum = 0;
        for (var i = 0; i < count; i++)
        {
            sum += (digits[i] - '0') * (count + 1 - i);
        }

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
