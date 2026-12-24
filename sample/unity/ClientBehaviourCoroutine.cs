using PochomLab.PochomkinFrameworkApi;
using PochomLab.PochomkinFrameworkApi.Definitions;
using PochomLab.PochomkinFrameworkApi.Messages;
using PochomLab.PochomkinFrameworkApi.Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UnitySample
{
    public class ClientBehaviourCoroutine : MonoBehaviour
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
                StartCoroutine(ButtonClickCoroutine());
            });
        }

        private IEnumerator ButtonClickCoroutine()
        {
            // First, check the operational status.
            bool checkState = false;
            yield return StartCoroutine(CheckStateCoroutine(result => checkState = result));

            if (!checkState)
            {
                Debug.Log("Status check failed.");
                yield break;
            }

            Debug.Log("Status check successful.");

            // Next, check whether there is any play history.
            bool checkPlayed = false;
            yield return StartCoroutine(CheckPlayedCoroutine(result => checkPlayed = result));

            if (!checkPlayed)
            {
                Debug.Log("No play history found. Preparing...");
                bool prepare = false;
                yield return StartCoroutine(PrepareSessionCoroutine(result => prepare = result));

                Debug.Log(prepare ? "Preparation successful." : "Preparation failed.");
            }
            else
            {
                Debug.Log("Play history found. Resuming...");
                bool resume = false;
                yield return StartCoroutine(ResumeSessionCoroutine(result => resume = result));

                if (resume)
                {
                    Debug.Log("Resuming successful.");

                    bool addParameter = false;
                    yield return StartCoroutine(AddParameterCoroutine(1.0, result => addParameter = result));

                    Debug.Log(addParameter ? "Parameter added successfully." : "Parameter add failed.");
                }
                else
                {
                    Debug.Log("Resuming failed.");
                }
            }
        }

        private IEnumerator CheckStateCoroutine(System.Action<bool> callback)
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            var checkStatusTask = _client.CheckStatusAsync();
            yield return new WaitUntil(() => checkStatusTask.IsCompleted);

            CheckStatusResult checkStatus = checkStatusTask.Result;

            if (checkStatus.State != ConnectionState.Ready)
            {
                callback(false);
                yield break;
            }

            CheckStatusResponse response = checkStatus.Response;

            Debug.Log("- CheckStatusResponse");
            Debug.Log("  Loaded: " + response?.Loaded);
            Debug.Log("  BookPath: " + response?.BookPath);

            var getStateTask = _client.GetStateAsync();
            yield return new WaitUntil(() => getStateTask.IsCompleted);

            GetStateResult getStateResult = getStateTask.Result;

            if (getStateResult.State != ConnectionState.Ready || getStateResult.Response?.Status == null)
            {
                callback(false);
                yield break;
            }

            StandardStatus status = getStateResult.Response.Status;

            Debug.Log("- StandardStatus");
            Debug.Log("  name: " + status.Name);
            Debug.Log("  stamina: " + status.Vitality.Stamina);
            Debug.Log("  fullness: " + status.Vitality.Fullness);
            Debug.Log("  activity: " + status.Vitality.Activity);

            callback(true);
        }

        private IEnumerator CheckPlayedCoroutine(System.Action<bool> callback)
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            var checkPlayedTask = _client.CheckPlayedAsync();
            yield return new WaitUntil(() => checkPlayedTask.IsCompleted);

            CheckPlayedResult checkPlayed = checkPlayedTask.Result;

            if (checkPlayed.State != ConnectionState.Ready)
            {
                callback(false);
                yield break;
            }

            PlayedInfo played = checkPlayed.Response?.Played;

            if (played != null)
            {
                Debug.Log("- PlayedInfo");
                Debug.Log("  Label: " + played.Label);
                Debug.Log("  FirstDate: " + played.FirstDate);
                Debug.Log("  LastDate: " + played.LastDate);

                callback(true);
                yield break;
            }

            callback(false);
        }

        private IEnumerator PrepareSessionCoroutine(System.Action<bool> callback)
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            PrepareSessionRequest prepareRequest = new()
            {
                AppId = _appId,
                AppName = _appName,
                RequiredParams = new List<RequiredParam>()
            };

            var prepareTask = _client.PrepareSessionAsync(prepareRequest);
            yield return new WaitUntil(() => prepareTask.IsCompleted);

            PrepareSessionResult prepareResult = prepareTask.Result;

            bool ok = prepareResult.State == ConnectionState.Ready &&
                      prepareResult.Response != null &&
                      prepareResult.Response.Ok;

            callback(ok);
        }

        private IEnumerator ResumeSessionCoroutine(System.Action<bool> callback)
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            IReadOnlyList<string> paths = new List<string>();

            var resumeTask = _client.ResumeSessionAsync(_appName, paths);
            yield return new WaitUntil(() => resumeTask.IsCompleted);

            ResumeSessionResult resumeResult = resumeTask.Result;

            bool ok = resumeResult.State == ConnectionState.Ready &&
                      resumeResult.Response != null &&
                      resumeResult.Response.Ok;

            callback(ok);
        }

        private IEnumerator AddParameterCoroutine(double value, System.Action<bool> callback)
        {
            _client ??= new PochomkinClient(_ipAddress, _appId);

            Dictionary<string, double> parameter = new()
            {
                ["vitality.stamina"] = value,
            };

            var addTask = _client.AddStandardValuesAsync(parameter);
            yield return new WaitUntil(() => addTask.IsCompleted);

            AddStandardValuesResult result = addTask.Result;

            bool ok = result.State == ConnectionState.Ready && result.Response != null;
            callback(ok);
        }
    }
}
