using System;

namespace Cadastro.Domain.PessoaAggregate
{
    public class InvalidIdadeException : ArgumentException
    {
        public InvalidIdadeException(): base("Invalid Idade, must be greather than zero.")
        {
        }
    }
}
