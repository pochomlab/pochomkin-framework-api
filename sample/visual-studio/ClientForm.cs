using PochomLab.PochomkinFrameworkApi;
using PochomLab.PochomkinFrameworkApi.Definitions;
using PochomLab.PochomkinFrameworkApi.Messages;
using PochomLab.PochomkinFrameworkApi.Models;
using System.Diagnostics;

namespace VisualStudioSample
{
    public partial class ClientForm : Form
    {
        private PochomkinClient? _client = null;
        private readonly string _ipAddress = "http://127.0.0.1:8000";
        private readonly string _appId = "visual-studio-sample";
        private readonly string _appName = "VisualStudioSample";

        public ClientForm()
        {
            InitializeComponent();
        }

        private async void Button1_Click(object sender, EventArgs e)
        {
            // First, check the operational status.
            bool checkState = await CheckState();

            if (!checkState)
            {
                Debug.Print("Status check failed.");
                return;
            }

            Debug.Print("Status check successful.");

            // Next, check whether there is any play history.
            bool checkPlayed = await CheckPlayed();

            if (!checkPlayed)
            {
                // Prepare the session during the first play session.  
                Debug.Print("No play history found. Preparing...");
                bool prepare = await PrepareSession();

                if (prepare)
                {
                    Debug.Print("Preparation successful.");
                }
                else
                {
                    Debug.Print("Preparation failed.");
                }
            }
            else
            {
                // For subsequent sessions, use the resume function.
                Debug.Print("Play history found. Resuming...");
                bool resume = await ResumeSession();

                if (resume)
                {
                    Debug.Print("Resuming successful.");
                    bool addParameter = await AddParameter(1.0);

                    if (addParameter)
                    {
                        Debug.Print("Parameter added successfully.");
                    }
                    else
                    {
                        Debug.Print("Parameter added failed.");
                    }
                }
                else
                {
                    Debug.Print("Resuming failed.");
                }
            }
        }

        private async Task<bool> CheckState()
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            CheckStatusResult checkStatus = await _client.CheckStatusAsync();

            if (checkStatus.State != ConnectionState.Ready)
                return false;

            CheckStatusResponse? response = checkStatus.Response;

            Debug.Print("- CheckStatusResponse");
            Debug.Print("  Loaded: " + response?.Loaded);
            Debug.Print("  BookPath: " + response?.BookPath);

            GetStateResult getStateResult = await _client.GetStateAsync();

            if (getStateResult.State != ConnectionState.Ready || getStateResult.Response?.Status == null)
                return false;

            StandardStatus status = getStateResult.Response.Status;

            Debug.Print("- StandardStatus");
            Debug.Print("  name: " + status.Name);
            Debug.Print("  stamina: " + status.Vitality.Stamina);
            Debug.Print("  fullness: " + status.Vitality.Fullness);
            Debug.Print("  activity: " + status.Vitality.Activity);

            return true;
        }

        private async Task<bool> CheckPlayed()
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            CheckPlayedResult checkPlayed = await _client.CheckPlayedAsync();

            if (checkPlayed.State != ConnectionState.Ready)
                return false;

            PlayedInfo? played = checkPlayed.Response?.Played;

            if (checkPlayed.Response?.Played != null)
            {
                Debug.Print("- PlayedInfo");
                Debug.Print("  Label: " + played?.Label);
                Debug.Print("  FirstDate: " + played?.FirstDate);
                Debug.Print("  LastDate: " + played?.LastDate);
                return true;
            }

            return false;
        }

        private async Task<bool> PrepareSession()
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            PrepareSessionRequest prepareRequest = new()
            {
                AppId = _appId,
                AppName = _appName,
                RequiredParams = []
            };

            PrepareSessionResult prepareResult = await _client.PrepareSessionAsync(prepareRequest);

            if (prepareResult.State != ConnectionState.Ready || prepareResult.Response == null || !prepareResult.Response.Ok)
                return false;

            return true;
        }

        private async Task<bool> ResumeSession()
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            IReadOnlyList<string> paths = [];

            ResumeSessionResult resumeResult = await _client.ResumeSessionAsync(_appName, paths);

            if (resumeResult.State != ConnectionState.Ready || resumeResult.Response == null || !resumeResult.Response.Ok)
                return false;

            return true;
        }

        private async Task<bool> AddParameter(double value)
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            Dictionary<string, double> parameter = new()
            {
                ["vitality.stamina"] = value,
            };

            AddStandardValuesResult result = await _client.AddStandardValuesAsync(parameter);

            if (result.State != ConnectionState.Ready || result.Response == null)
            {
                return false;
            }
            return true;
        }
    }
}
