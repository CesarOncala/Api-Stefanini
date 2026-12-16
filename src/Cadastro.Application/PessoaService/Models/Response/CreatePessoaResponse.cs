using Cadastro.Application.Common;

namespace Cadastro.Application.PessoaService.Service
{
    public class CreatePessoaResponse : BaseResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }
}