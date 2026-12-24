using PochomLab.PochomkinFrameworkApi;
using PochomLab.PochomkinFrameworkApi.Definitions;
using PochomLab.PochomkinFrameworkApi.Messages;
using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace PochomLab.InnerDive
{
    public class ProcessBehaviour : MonoBehaviour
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
                Button1Click();
            });

            _button2.onClick.AddListener(() =>
            {
                Button2Click();
            });
        }

        private async void Button1Click()
        {
            if (_aiCoreProcess != null)
                return;

            bool hasProcess = await StartingProcessAsync(null);

            if (hasProcess)
            {
                Debug.Log("Process was started successfully.");

                // The AI Core is ready.
                // Create a PochomkinClient to communicate with the API.
                // using PochomkinClient client = new(_aiCoreProcess.Url, _appId);
            }
        }

        private async Task<bool> StartingProcessAsync(IProgress<int> progress)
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
                await ClosingProcessAsync();
                Debug.Log("ai-pochomkin-core.exe startup failure.");
                Debug.Log($" - {readyResult.Message}");
                return false;
            }

            return true;
        }

        private async void Button2Click()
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

            Debug.Log("Process stopped.");
        }

        private async void OnDestroy()
        {
            await ClosingProcessAsync();
        }
    }
}
