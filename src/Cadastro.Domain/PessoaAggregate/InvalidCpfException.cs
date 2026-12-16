using Cadastro.Domain.Common;

namespace Cadastro.Domain.PessoaAggregate;

public sealed class InvalidCpfException : DomainException
{
    public InvalidCpfException()
        : base("CPF inválido.")
    {
    }

    public InvalidCpfException(string message)
        : base(message)
    {
    }

    public InvalidCpfException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
