using PochomLab.PochomkinFrameworkApi;
using PochomLab.PochomkinFrameworkApi.Messages;
using PochomLab.PochomkinFrameworkApi.Definitions;
using System.Diagnostics;

namespace VisualStudioSample
{
    public partial class ProcessForm : Form
    {
        private PochomkinCoreProcess? _aiCoreProcess;
        private readonly string _appId = "visual-studio-sample";
        private readonly string _dataRoot = Path.Combine(AppContext.BaseDirectory, "data");

        public ProcessForm()
        {
            InitializeComponent();
        }

        private async void Button1_Click(object sender, EventArgs e)
        {
            if (_aiCoreProcess != null)
                return;

            bool hasProcess = await StartingProcessAsync(null);

            if (hasProcess)
            {
                Debug.Print("Process was started successfully.");

                // The AI Core is ready.
                // Create a PochomkinClient to communicate with the API.
                // using PochomkinClient client = new(_aiCoreProcess.Url, _appId);
            }
        }

        private async Task<bool> StartingProcessAsync(IProgress<int>? progress)
        {
            _aiCoreProcess = new PochomkinCoreProcess(
                _appId,
                AppContext.BaseDirectory,
                _dataRoot,
                8000,
                8001
            );

            if (!_aiCoreProcess.Start())
            {
                Debug.Print("ai-pochomkin-core.exe startup failure.");
                return false;
            }

            CheckReadyResult readyResult = await _aiCoreProcess.WaitForReadyAsync();

            if (readyResult.State != ConnectionState.Ready)
            {
                await ClosingProcessAsync();
                Debug.Print("ai-pochomkin-core.exe startup failure.");
                Debug.Print($" - {readyResult.Message}");
                return false;
            }

            return true;
        }

        private async void Button2_Click(object sender, EventArgs e)
        {
            await ClosingProcessAsync();
        }

        private async Task ClosingProcessAsync()
        {
            if (_aiCoreProcess != null)
            {
                await _aiCoreProcess.RequestStopAsync();
                _aiCoreProcess.Dispose();
                _aiCoreProcess = null;
            }
        }

        private async void ProcessForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            await ClosingProcessAsync();
        }
    }
}
