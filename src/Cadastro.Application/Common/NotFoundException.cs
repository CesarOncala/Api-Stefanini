namespace Cadastro.Application.Common;

/// <summary>
/// The requested resource does not exist. The API translates it into a 404 response.
/// </summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException()
    {
    }

    public NotFoundException(string message)
        : base(message)
    {
    }

    public NotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public static NotFoundException For(string resource, int id) =>
        new($"{resource} com id {id} não foi encontrada.");
}
