using System;

namespace Cadastro.Domain.ExampleAggregate
{
    public class InvalidAgeExceptions : ArgumentException
    {
        public InvalidAgeExceptions(): base("Example cannot be that old.")
        {
        }
    }
}
