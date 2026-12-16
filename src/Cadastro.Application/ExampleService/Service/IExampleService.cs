using Cadastro.Application.ExampleService.Models.Request;
using Cadastro.Application.ExampleService.Models.Response;
using System.Threading.Tasks;

namespace Cadastro.Application.ExampleService.Service
{
    public interface IExampleService
    {
        Task<GetAllExampleResponse> GetAllAsync();
        Task<GetByIdExampleResponse> GetByIdAsync(int id);
        Task<CreateExampleResponse> CreateAsync(CreateExampleRequest request);
        Task<UpdateExampleResponse> UpdateAsync(int id, UpdateExampleRequest request);
        Task<DeleteExampleResponse> DeleteAsync(int id);
    }
}
