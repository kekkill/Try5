using System.Net.Http;
using System.Threading.Tasks;
using Client.Application.Models;
using Client.Application.Services;
using Client.Application.Session;
using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Services
{
    public class SystemClient : ApiClientBase
    {
        public SystemClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
        }

        public async Task<PingResponse> Ping()
        {
            return await GetAsync<PingResponse>("api/ping", false);
        }

        public async Task<MeResponse> Me()
        {
            return await GetAsync<MeResponse>("api/auth/me");
        }
    }
}