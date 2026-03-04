using InnovateTaskManagerApp.Application.Services;
using Prism.Commands;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class DebugViewModel : BindableBase
    {
        private readonly SystemClient _systemClient;

        private string _outputText;

        public DebugViewModel(SystemClient systemClient)
        {
            _systemClient = systemClient;
            _outputText = string.Empty;

            PingCommand = new DelegateCommand(ExecutePing);
            MeCommand = new DelegateCommand(ExecuteMe);
        }

        public string OutputText
        {
            get
            {
                return _outputText;
            }
            set
            {
                SetProperty(ref _outputText, value);
            }
        }

        public DelegateCommand PingCommand { get; private set; }
        public DelegateCommand MeCommand { get; private set; }

        private async void ExecutePing()
        {
            try
            {
                OutputText = "Calling /api/ping ...";

                var ping = await _systemClient.Ping();

                OutputText =
                    "Message: " + ping.Message + Environment.NewLine +
                    "ServerTimeUtc: " + ping.ServerTimeUtc.ToString("O");
            }
            catch (Exception ex)
            {
                OutputText = "Error: " + ex.Message;
            }
        }

        private async void ExecuteMe()
        {
            try
            {
                OutputText = "Calling /api/auth/me ...";

                var me = await _systemClient.Me();

                OutputText =
                    "UserId: " + me.UserId + Environment.NewLine +
                    "UserName: " + me.UserName + Environment.NewLine +
                    "Role: " + me.Role;
            }
            catch (Exception ex)
            {
                OutputText = "Error: " + ex.Message;
            }
        }
    }
}