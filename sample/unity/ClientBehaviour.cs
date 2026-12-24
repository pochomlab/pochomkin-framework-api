using PochomLab.PochomkinFrameworkApi;
using PochomLab.PochomkinFrameworkApi.Definitions;
using PochomLab.PochomkinFrameworkApi.Messages;
using PochomLab.PochomkinFrameworkApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace UnitySample
{
    public class ClientBehaviour : MonoBehaviour
    {
        private PochomkinClient _client = null;
        private readonly string _ipAddress = "http://127.0.0.1:8000";
        private readonly string _appId = "unity-sample";
        private readonly string _appName = "UnitySample";

        [SerializeField]
        private Button _button;

        private void Start()
        {
            _button.onClick.AddListener(() =>
            {
                ButtonClick();
            });
        }

        private async void ButtonClick()
        {
            // First, check the operational status.
            bool checkState = await CheckState();

            if (!checkState)
            {
                Debug.Log("Status check failed.");
                return;
            }

            Debug.Log("Status check successful.");

            // Next, check whether there is any play history.
            bool checkPlayed = await CheckPlayed();

            if (!checkPlayed)
            {
                // Prepare the session during the first play session.  
                Debug.Log("No play history found. Preparing...");
                bool prepare = await PrepareSession();

                if (prepare)
                {
                    Debug.Log("Preparation successful.");
                }
                else
                {
                    Debug.Log("Preparation failed.");
                }
            }
            else
            {
                // For subsequent sessions, use the resume function.
                Debug.Log("Play history found. Resuming...");
                bool resume = await ResumeSession();

                if (resume)
                {
                    Debug.Log("Resuming successful.");
                    bool addParameter = await AddParameter(1.0);

                    if (addParameter)
                    {
                        Debug.Log("Parameter added successfully.");
                    }
                    else
                    {
                        Debug.Log("Parameter added failed.");
                    }
                }
                else
                {
                    Debug.Log("Resuming failed.");
                }
            }
        }

        private async Task<bool> CheckState()
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            CheckStatusResult checkStatus = await _client.CheckStatusAsync();

            if (checkStatus.State != ConnectionState.Ready)
                return false;

            CheckStatusResponse response = checkStatus.Response;

            Debug.Log("- CheckStatusResponse");
            Debug.Log("  Loaded: " + response?.Loaded);
            Debug.Log("  BookPath: " + response?.BookPath);

            GetStateResult getStateResult = await _client.GetStateAsync();

            if (getStateResult.State != ConnectionState.Ready || getStateResult.Response?.Status == null)
                return false;

            StandardStatus status = getStateResult.Response.Status;

            Debug.Log("- StandardStatus");
            Debug.Log("  name: " + status.Name);
            Debug.Log("  stamina: " + status.Vitality.Stamina);
            Debug.Log("  fullness: " + status.Vitality.Fullness);
            Debug.Log("  activity: " + status.Vitality.Activity);

            return true;
        }

        private async Task<bool> CheckPlayed()
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            CheckPlayedResult checkPlayed = await _client.CheckPlayedAsync();

            if (checkPlayed.State != ConnectionState.Ready)
                return false;

            PlayedInfo played = checkPlayed.Response?.Played;

            if (checkPlayed.Response?.Played != null)
            {
                Debug.Log("- PlayedInfo");
                Debug.Log("  Label: " + played?.Label);
                Debug.Log("  FirstDate: " + played?.FirstDate);
                Debug.Log("  LastDate: " + played?.LastDate);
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
                RequiredParams = new List<RequiredParam>()
            };

            PrepareSessionResult prepareResult = await _client.PrepareSessionAsync(prepareRequest);

            if (prepareResult.State != ConnectionState.Ready || prepareResult.Response == null || !prepareResult.Response.Ok)
                return false;

            return true;
        }

        private async Task<bool> ResumeSession()
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            IReadOnlyList<string> paths = new List<string>();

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
