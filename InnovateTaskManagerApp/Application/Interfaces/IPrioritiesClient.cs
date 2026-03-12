using System.Collections.Generic;
using System.Threading.Tasks;
using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface IPrioritiesClient
    {
        Task<List<PriorityResponse>> GetAll();

        Task<PriorityResponse> Create(CreatePriorityRequest request);
    }
}