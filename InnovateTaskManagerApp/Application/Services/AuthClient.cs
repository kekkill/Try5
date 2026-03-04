using System.Net.Http;
using System.Text;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Application.Session;
using Newtonsoft.Json;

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
            string json = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PostAsync("api/auth/register", content);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public async Task<AuthResponse> Login(LoginRequest request)
        {
            string json = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PostAsync("api/auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Login failed");
            }

            string body = await response.Content.ReadAsStringAsync();
            AuthResponse? auth = JsonConvert.DeserializeObject<AuthResponse>(body);

            if (auth == null || string.IsNullOrWhiteSpace(auth.Token))
            {
                throw new Exception("Token was not returned by server");
            }

            _session.SetToken(auth.Token);
            return auth;
        }
    }
}