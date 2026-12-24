using PochomLab.PochomkinFrameworkApi;
using PochomLab.PochomkinFrameworkApi.Definitions;
using PochomLab.PochomkinFrameworkApi.Messages;
using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace UnitySample
{
    public class ProcessBehaviourCoroutine : MonoBehaviour
    {
        private PochomkinCoreProcess _aiCoreProcess;
        private readonly string _appId = "unity-sample";

        [SerializeField]
        private Button _button1;

        [SerializeField]
        private Button _button2;

        private void Start()
        {
            _button1.onClick.AddListener(() =>
            {
                StartCoroutine(StartProcessCoroutine());
            });

            _button2.onClick.AddListener(() =>
            {
                StartCoroutine(ClosingProcessCoroutine());
            });
        }

        private IEnumerator StartProcessCoroutine()
        {
            if (_aiCoreProcess != null)
            {
                yield break;
            }

            Task<bool> task = StartingProcessAsync();

            yield return new WaitUntil(() => task.IsCompleted);

            if (task.Exception != null)
            {
                Debug.LogException(task.Exception);
                yield break;
            }

            if (task.Result)
            {
                Debug.Log("Process was started successfully.");

                // The AI Core is ready.
                // Create a PochomkinClient to communicate with the API.
                // using PochomkinClient client = new(_aiCoreProcess.Url, _appId);
            }
        }

        private async Task<bool> StartingProcessAsync()
        {
            string root = Application.isEditor 
                ? Path.GetDirectoryName(Application.dataPath) 
                : AppDomain.CurrentDomain.BaseDirectory;

            string dataRoot = Path.Combine(root, "data");

            _aiCoreProcess = new PochomkinCoreProcess(
                _appId,
                root,
                dataRoot,
                8000,
                8001
            );

            if (!_aiCoreProcess.Start())
            {
                Debug.Log("ai-pochomkin-core.exe startup failure.");
                return false;
            }

            CheckReadyResult readyResult = await _aiCoreProcess.WaitForReadyAsync();

            if (readyResult.State != ConnectionState.Ready)
            {
                await _aiCoreProcess.StopAsync();

                Debug.Log("ai-pochomkin-core.exe startup failure.");
                Debug.Log($" - {readyResult.Message}");

                _aiCoreProcess = null;

                return false;
            }

            return true;
        }

        private IEnumerator ClosingProcessCoroutine()
        {
            if (_aiCoreProcess == null)
            {
                yield break;
            }

            Task stopTask = _aiCoreProcess.RequestStopAsync();

            yield return new WaitUntil(() => stopTask.IsCompleted);

            _aiCoreProcess.Dispose();
            _aiCoreProcess = null;

            Debug.Log("Process stopped.");
        }

        private void OnDestroy()
        {
            if (_aiCoreProcess != null)
            {
                StartCoroutine(ClosingProcessCoroutine());
            }
        }
    }
}
