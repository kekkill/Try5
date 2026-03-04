using System.Net.Http;
using System.Net.Http.Headers;
using Client.Application.Session;

namespace Client.Application.Services
{
    public abstract class ApiClientBase
    {
        private readonly AuthSession _session;

        protected ApiClientBase(HttpClient httpClient, AuthSession session)
        {
            HttpClient = httpClient;
            _session = session;
        }

        protected HttpClient HttpClient { get; }

        protected void ApplyAuthorizationHeader()
        {
            if (_session.IsAuthenticated)
            {
                HttpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _session.Token);
            }
            else
            {
                HttpClient.DefaultRequestHeaders.Authorization = null;
            }
        }
    }
}