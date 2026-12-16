using Cadastro.Application.Common;
using Cadastro.Domain.CidadeAggregate;

namespace Cadastro.Application.CidadeService.Service
{
    public class GetAllCidadeResponse : BaseResponse
    {
        public ICollection<Cidade> Cidades { get; set; }
    }
}