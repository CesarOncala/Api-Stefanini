using System;

namespace Cadastro.Domain.PessoaAggregate
{
    public class InvalidCPFException : ArgumentException
    {
        public InvalidCPFException(): base("Invalid CPF.")
        {
        }
    }
}
