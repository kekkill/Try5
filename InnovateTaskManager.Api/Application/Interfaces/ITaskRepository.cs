using Api.Domain.Entities;

namespace Api.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetByOwnerUserId(int ownerUserId);
        Task<TaskItem?> GetById(int id);

        Task Add(TaskItem task);
        void Remove(TaskItem task);

        Task SaveChanges();
    }
}