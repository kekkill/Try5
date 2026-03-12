using System;
using System.Net.Http;
using System.Threading.Tasks;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Application.Session;

namespace Client.Application.Services
{
    public class AuthClient : ApiClientBase, IAuthClient
    {
        private readonly AuthSession _session;

        public AuthClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
            _session = session;
        }

        public async Task Register(RegisterRequest request)
        {
            await PostAsync("api/auth/register", request, false);
        }

        public async Task<AuthResponse> Login(LoginRequest request)
        {
            AuthResponse auth = await PostAsync<LoginRequest, AuthResponse>(
                "api/auth/login",
                request,
                false);

            if (string.IsNullOrWhiteSpace(auth.Token))
            {
                throw new Exception("Token was not returned by server.");
            }

            _session.SetToken(auth.Token);

            return auth;
        }
    }
}