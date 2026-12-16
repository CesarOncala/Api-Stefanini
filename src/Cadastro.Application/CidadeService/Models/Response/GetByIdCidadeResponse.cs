using Cadastro.Application.Common;
using Cadastro.Domain.CidadeAggregate;

namespace Cadastro.Application.CidadeService.Service
{
    public class GetByIdCidadeResponse : BaseResponse
    {
        public Cidade Cidade { get; set; }
    }
}