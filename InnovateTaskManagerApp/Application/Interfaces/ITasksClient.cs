using Client.Application.Models;

namespace Client.Application.Interfaces
{
    public interface ITasksClient
    {
        Task<List<TaskResponse>> GetMyTasks();
        Task<TaskResponse> Create(CreateTaskRequest request);
        Task Update(int id, UpdateTaskRequest request);
        Task Delete(int id);
    }
}