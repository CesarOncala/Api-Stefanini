using Cadastro.Application.Common;

namespace Cadastro.Application.CidadeService.Service
{
    public class CreateCidadeResponse : BaseResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }
}