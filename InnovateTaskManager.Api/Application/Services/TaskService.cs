using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;

namespace Api.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _tasks;

        public TaskService(ITaskRepository tasks)
        {
            _tasks = tasks;
        }

        public async Task<List<TaskResponse>> GetMyTasks(int userId)
        {
            List<TaskItem> tasks = await _tasks.GetByOwnerUserId(userId);

            List<TaskResponse> result = new List<TaskResponse>();
            foreach (TaskItem task in tasks)
            {
                TaskResponse dto = MapToResponse(task);
                result.Add(dto);
            }

            return result;
        }

        public async Task<TaskResponse> Create(int userId, CreateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ValidationException("Title is required");
            }

            TaskItem task = new TaskItem();
            task.OwnerUserId = userId;
            task.Title = request.Title.Trim();
            task.Description = request.Description;
            task.Status = TaskItemStatus.New;

            await _tasks.Add(task);
            await _tasks.SaveChanges();

            TaskResponse response = MapToResponse(task);
            return response;
        }

        public async Task<TaskResponse> GetById(int userId, int id)
        {
            TaskItem? task = await _tasks.GetById(id);
            if (task == null)
            {
                throw new NotFoundException("Task not found");
            }

            if (task.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this task");
            }

            TaskResponse response = MapToResponse(task);
            return response;
        }

        public async Task Update(int userId, int id, UpdateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ValidationException("Title is required");
            }

            TaskItem? task = await _tasks.GetById(id);
            if (task == null)
            {
                throw new NotFoundException("Task not found");
            }

            if (task.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this task");
            }

            task.Title = request.Title.Trim();
            task.Description = request.Description;

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                TaskItemStatus parsedStatus;
                bool parsed = Enum.TryParse(request.Status, true, out parsedStatus);
                if (!parsed)
                {
                    throw new ValidationException("Invalid status");
                }

                task.Status = parsedStatus;
            }

            await _tasks.SaveChanges();
        }

        public async Task Delete(int userId, int id)
        {
            TaskItem? task = await _tasks.GetById(id);
            if (task == null)
            {
                throw new NotFoundException("Task not found");
            }

            if (task.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this task");
            }

            _tasks.Remove(task);
            await _tasks.SaveChanges();
        }

        private static TaskResponse MapToResponse(TaskItem task)
        {
            TaskResponse response = new TaskResponse(
                task.Id,
                task.Title,
                task.Description,
                task.Status.ToString()
            );

            return response;
        }
    }
}