using Client.Application.Models;
using Client.Application.Session;
using InnovateTaskManagerApp.Application.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;

namespace InnovateTaskManagerApp.Application.Services
{
    public class SystemClient
    {
        private readonly HttpClient _httpClient;
        private readonly AuthSession _session;

        public SystemClient(HttpClient httpClient, AuthSession session)
        {
            _httpClient = httpClient;
            _session = session;
        }

        public async Task<PingResponse> Ping()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("api/ping");
            string body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(body);
            }

            PingResponse? ping = JsonConvert.DeserializeObject<PingResponse>(body);
            if (ping == null)
            {
                throw new Exception("Ping response is empty");
            }

            return ping;
        }

        public async Task<MeResponse> Me()
        {
            if (!_session.IsAuthenticated)
            {
                throw new Exception("Not authenticated. Please login first.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _session.Token);

            HttpResponseMessage response = await _httpClient.GetAsync("api/auth/me");
            string body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(body);
            }

            MeResponse? me = JsonConvert.DeserializeObject<MeResponse>(body);
            if (me == null)
            {
                throw new Exception("Me response is empty");
            }

            return me;
        }
    }
}