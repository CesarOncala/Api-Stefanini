using Cadastro.Application.Common;
using Cadastro.Application.ExampleService.Models.Dtos;

namespace Cadastro.Application.ExampleService.Models.Response
{
    public class GetByIdExampleResponse : BaseResponse
    {
        public ExampleDto Example { get; set; }
    }
}
