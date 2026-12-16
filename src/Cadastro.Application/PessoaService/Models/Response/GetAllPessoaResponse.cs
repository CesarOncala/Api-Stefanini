using Cadastro.Application.Common;
using Cadastro.Domain.PessoaAggregate;

namespace Cadastro.Application.PessoaService.Service
{
    public class GetAllPessoaResponse : BaseResponse
    {
        public ICollection<Pessoa> Pessoas { get; set; }
    }
}