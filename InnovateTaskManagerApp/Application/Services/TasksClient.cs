using System.Net.Http;
using System.Text;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Application.Session;
using Newtonsoft.Json;

namespace Client.Application.Services
{
    public class TasksClient : ApiClientBase, ITasksClient
    {
        public TasksClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
        }

        public async Task<List<TaskResponse>> GetMyTasks()
        {
            ApplyAuthorizationHeader();

            HttpResponseMessage response = await HttpClient.GetAsync("api/tasks");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Cannot load tasks");
            }

            string body = await response.Content.ReadAsStringAsync();
            List<TaskResponse>? tasks = JsonConvert.DeserializeObject<List<TaskResponse>>(body);

            if (tasks == null)
            {
                return new List<TaskResponse>();
            }

            return tasks;
        }

        public async Task<TaskResponse> Create(CreateTaskRequest request)
        {
            ApplyAuthorizationHeader();

            string json = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PostAsync("api/tasks", content);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Cannot create task");
            }

            string body = await response.Content.ReadAsStringAsync();
            TaskResponse? created = JsonConvert.DeserializeObject<TaskResponse>(body);

            if (created == null)
            {
                throw new Exception("Server returned empty task");
            }

            return created;
        }

        public async Task Update(int id, UpdateTaskRequest request)
        {
            ApplyAuthorizationHeader();

            string json = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PutAsync("api/tasks/" + id, content);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Cannot update task");
            }
        }

        public async Task Delete(int id)
        {
            ApplyAuthorizationHeader();

            HttpResponseMessage response = await HttpClient.DeleteAsync("api/tasks/" + id);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Cannot delete task");
            }
        }
    }
}