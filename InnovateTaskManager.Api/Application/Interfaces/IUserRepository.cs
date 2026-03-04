using Api.Domain.Entities;

namespace Api.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> UserNameExists(string userName);
        Task<User?> GetByUserName(string userName);
        Task Add(User user);
    }
}