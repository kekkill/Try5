using System;
using System.Collections.ObjectModel;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using Prism.Commands;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class TasksViewModel : BindableBase
    {
        private readonly ITasksClient _tasksClient;

        private ObservableCollection<TaskResponse> _tasks;
        private TaskResponse? _selectedTask;
        private string _newTitle;
        private string _newDescription;
        private string _statusText;

        public TasksViewModel(ITasksClient tasksClient)
        {
            _tasksClient = tasksClient;

            _tasks = new ObservableCollection<TaskResponse>();
            _newTitle = string.Empty;
            _newDescription = string.Empty;
            _statusText = "Tasks tab is ready.";

            RefreshCommand = new DelegateCommand(ExecuteRefresh);
            CreateCommand = new DelegateCommand(ExecuteCreate);
            DeleteCommand = new DelegateCommand(ExecuteDelete);
        }

        public ObservableCollection<TaskResponse> Tasks
        {
            get
            {
                return _tasks;
            }
            set
            {
                SetProperty(ref _tasks, value);
            }
        }

        public TaskResponse? SelectedTask
        {
            get
            {
                return _selectedTask;
            }
            set
            {
                SetProperty(ref _selectedTask, value);
            }
        }

        public string NewTitle
        {
            get
            {
                return _newTitle;
            }
            set
            {
                SetProperty(ref _newTitle, value);
            }
        }

        public string NewDescription
        {
            get
            {
                return _newDescription;
            }
            set
            {
                SetProperty(ref _newDescription, value);
            }
        }

        public string StatusText
        {
            get
            {
                return _statusText;
            }
            set
            {
                SetProperty(ref _statusText, value);
            }
        }

        public DelegateCommand RefreshCommand { get; private set; }
        public DelegateCommand CreateCommand { get; private set; }
        public DelegateCommand DeleteCommand { get; private set; }

        private async void ExecuteRefresh()
        {
            try
            {
                StatusText = "Loading tasks...";

                var tasks = await _tasksClient.GetMyTasks();

                Tasks.Clear();

                foreach (TaskResponse task in tasks)
                {
                    Tasks.Add(task);
                }

                StatusText = "Tasks loaded: " + Tasks.Count;
            }
            catch (Exception ex)
            {
                StatusText = "Load failed: " + ex.Message;
            }
        }

        private async void ExecuteCreate()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewTitle))
                {
                    StatusText = "Title is required.";
                    return;
                }

                CreateTaskRequest request = new CreateTaskRequest();
                request.Title = NewTitle;
                request.Description = NewDescription;

                TaskResponse created = await _tasksClient.Create(request);

                Tasks.Add(created);

                NewTitle = string.Empty;
                NewDescription = string.Empty;

                StatusText = "Task created. Id = " + created.Id;
            }
            catch (Exception ex)
            {
                StatusText = "Create failed: " + ex.Message;
            }
        }

        private async void ExecuteDelete()
        {
            try
            {
                if (SelectedTask == null)
                {
                    StatusText = "Select a task first.";
                    return;
                }

                int id = SelectedTask.Id;

                await _tasksClient.Delete(id);

                Tasks.Remove(SelectedTask);
                SelectedTask = null;

                StatusText = "Task deleted. Id = " + id;
            }
            catch (Exception ex)
            {
                StatusText = "Delete failed: " + ex.Message;
            }
        }
    }
}