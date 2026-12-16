using Cadastro.Domain.Common;

namespace Cadastro.Domain.PessoaAggregate;

public sealed class InvalidIdadeException : DomainException
{
    public InvalidIdadeException()
        : base("A idade deve ser maior que zero.")
    {
    }

    public InvalidIdadeException(string message)
        : base(message)
    {
    }

    public InvalidIdadeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
