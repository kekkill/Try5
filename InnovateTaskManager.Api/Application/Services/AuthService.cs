using Api.Application.Interfaces;
using Api.Application.Security;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos;

namespace Api.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IPasswordService _passwords;
        private readonly IJwtTokenService _jwt;

        public AuthService(IUserRepository users, IPasswordService passwords, IJwtTokenService jwt)
        {
            _users = users;
            _passwords = passwords;
            _jwt = jwt;
        }

        public async Task Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                throw new ValidationException("UserName is required");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ValidationException("Password is required");
            }

            bool exists = await _users.UserNameExists(request.UserName);
            if (exists)
            {
                throw new ValidationException("UserName already exists");
            }

            User user = new User();
            user.UserName = request.UserName.Trim();
            user.PasswordHash = _passwords.Hash(request.Password);
            user.Role = "User";

            await _users.Add(user);
        }

        public async Task<AuthResponse> Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                throw new ValidationException("UserName is required");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ValidationException("Password is required");
            }

            User? user = await _users.GetByUserName(request.UserName);
            if (user == null)
            {
                throw new UnauthorizedAccessException();
            }

            bool ok = _passwords.Verify(user, request.Password);
            if (!ok)
            {
                throw new UnauthorizedAccessException();
            }

            string token = _jwt.CreateToken(user);
            AuthResponse response = new AuthResponse(token);
            return response;
        }
    }
}