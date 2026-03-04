using Client.Application.Models;

namespace Client.Application.Interfaces
{
    public interface IAuthClient
    {
        Task Register(RegisterRequest request);
        Task<AuthResponse> Login(LoginRequest request);
    }
}