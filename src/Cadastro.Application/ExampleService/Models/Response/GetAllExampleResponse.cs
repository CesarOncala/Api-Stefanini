using System.Collections.Generic;
using Cadastro.Application.Common;
using Cadastro.Application.ExampleService.Models.Dtos;

namespace Cadastro.Application.ExampleService.Models.Response
{
    public class GetAllExampleResponse: BaseResponse
    {
        public List<ExampleDto> Examples { get; set; }
    }
}
