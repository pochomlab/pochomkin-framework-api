#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;
using PochomLab.PochomkinFrameworkApi.Messages;
using PochomLab.PochomkinFrameworkApi.Utils;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

#if UNITY_5_3_OR_NEWER
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
#endif

namespace PochomLab.PochomkinFrameworkApi
{
    public sealed class PochomkinCoreProcess : IDisposable
    {
        private enum StateKind
        {
            Stopped,
            Starting,
            Running,
            Stopping,
            Disposed
        }
        private StateKind _state = StateKind.Stopped;

        private const string ExeName = "ai-pochomkin-core.exe";
        private const string Host = "127.0.0.1";
        private const string ModeName = "core";

        private readonly int _primaryPort;
        private readonly int _secondaryPort;

        private Process? _process;
        private int _port;

        private readonly string _appId;
        private readonly string _rootPath;
        private readonly string _dataRootPath;

        public string Url => $"http://{Host}:{_port}";

        private const int ReadyCheckIntervalMilliseconds = 250;

        public bool IsLog;

        public PochomkinCoreProcess(string appId, string rootPath, string dataRootPath, int primaryPort, int secondaryPort)
        {
            _primaryPort = Math.Clamp(primaryPort, 1, 65535);
            _secondaryPort = Math.Clamp(secondaryPort, 1, 65535);
            _port = _primaryPort;
            _appId = appId;
            _rootPath = rootPath;
            _dataRootPath = dataRootPath;
            _state = StateKind.Stopped;
        }

        private void Log(string value)
        {
            if (IsLog)
                DLog.Print(value);
        }

        public bool Start()
        {
            if (_state != StateKind.Stopped)
                return false;

            string exePath = Path.Combine(_rootPath, ExeName);

            if (!File.Exists(exePath))
            {
                Log("[AI Core] ai-pochomkin-core.exe cannot be found.");
                return false;
            }

            if (!TrySelectAvailablePort(out int port))
            {
                Log($"[AI Core] Ports {_primaryPort} / {_secondaryPort} are already in use.");
                return false;
            }

            try
            {
                _port = port;

                ProcessStartInfo startInfo = new()
                {
                    FileName = exePath,
                    WorkingDirectory = _dataRootPath,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                startInfo.ArgumentList.Add("--host");
                startInfo.ArgumentList.Add(Host);
                startInfo.ArgumentList.Add("--port");
                startInfo.ArgumentList.Add(port.ToString());
                startInfo.ArgumentList.Add("--data-dir");
                startInfo.ArgumentList.Add(_dataRootPath);

                Process process = new()
                {
                    StartInfo = startInfo,
                    EnableRaisingEvents = true
                };

                if (!process.Start())
                {
                    process.Dispose();
                    Log($"[AI Core] Failed to launch AI Pochomkin Core.");
                    return false;
                }

                _state = StateKind.Starting;
                process.Exited += OnProcessExited;
                _process = process;

                Log("[AI Core] started.");
                Log("[AI Core] exe: " + exePath);
                Log("[AI Core] data: " + _dataRootPath);
                Log("[AI Core] url: " + Url);

                return true;
            }
            catch (Exception ex)
            {
                Log("[AI Core] start exception: " + ex);
                Log($"[AI Core] Failed to launch AI Pochomkin Core.");
                return false;
            }
        }

        private void OnProcessExited(object? sender, EventArgs e)
        {
            Log("[AI Core] exited.");
        }

        public async Task<CheckReadyResult> WaitForReadyAsync(int timeout = 10, int clientTimeout = 500, CancellationToken token = default)
        {
            if (_state != StateKind.Starting)
                return CheckReadyResult.Error("AI Core Process has not started.");

            using PochomkinClient client = new(
                Url,
                _appId,
                TimeSpan.FromMilliseconds(clientTimeout)
            );

            DateTime deadline = DateTime.UtcNow + TimeSpan.FromSeconds(timeout);

            try
            {
                while (DateTime.UtcNow < deadline)
                {
                    token.ThrowIfCancellationRequested();

                    if (_process == null || _process.HasExited)
                    {
                        _state = StateKind.Stopped;
                        return CheckReadyResult.NotRunning();
                    }

                    if (!await CanConnectToApiPortAsync(_port, token))
                    {
                        await Task.Delay(ReadyCheckIntervalMilliseconds, token);
                        continue;
                    }

                    CheckReadyResult result = await client.CheckReadyAsync();

                    if (result.State == ConnectionState.Ready)
                    {
                        if (result.Response?.Mode != ModeName)
                            return CheckReadyResult.Error("An API other than AI Core responded.");

                        _state = StateKind.Running;
                        Log("[AI Core] API ready.");
                        return result;
                    }

                    await Task.Delay(ReadyCheckIntervalMilliseconds, token);
                }

                return CheckReadyResult.Error(Constants.ErrorMessages.ConnectionFailed);
            }
            catch (OperationCanceledException)
            {
                Log("[AI Core] WaitForReadyAsync canceled.");
                return CheckReadyResult.Error("Operation cancelled.");
            }
            catch (Exception ex)
            {
                Log("[AI Core] Exception while waiting for API: " + ex.Message);
                return CheckReadyResult.Error(ex.Message);
            }
        }

        public async Task RequestStopAsync(int timeout = 1000)
        {
            if (_state != StateKind.Running)
                return;

            if (_process == null || _process.HasExited)
                return;

            try
            {
                using PochomkinClient client = new(
                    Url,
                    _appId,
                    TimeSpan.FromMilliseconds(timeout)
                );

                QuitCoreResult result = await client.QuitCoreAsync();

                if (result.State == ConnectionState.Ready)
                {
                    Log("[AI Core] quit API requested.");
                }
                else
                {
                    Log("[AI Core] quit API failed: " + result.Message);
                }
            }
            catch (Exception ex)
            {
                Log("[AI Core] quit API exception: " + ex);
            }
            finally
            {
                _state = StateKind.Stopping;
            }
        }

        public void Dispose()
        {
            if (_state == StateKind.Disposed)
                return;

            try
            {
                if (_process != null)
                {
                    _process.Exited -= OnProcessExited;

                    if (!_process.HasExited)
                    {
                        KillProcessTreeByTaskKill(_process.Id);
                    }
                }
            }
            finally
            {
                _process?.Dispose();
                _process = null;

                _state = StateKind.Disposed;

                GC.SuppressFinalize(this);
            }
        }

        #region stop method
        private void KillProcessTreeByTaskKill(int processId, int stopTimeoutMilliseconds = 3000)
        {
            if (processId <= 0)
                return;

            ProcessStartInfo startInfo = new()
            {
                FileName = "taskkill",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            startInfo.ArgumentList.Add("/PID");
            startInfo.ArgumentList.Add(processId.ToString());
            startInfo.ArgumentList.Add("/T");
            startInfo.ArgumentList.Add("/F");

            using Process taskKill = new()
            {
                StartInfo = startInfo
            };

            try
            {
                taskKill.Start();
                taskKill.WaitForExit(stopTimeoutMilliseconds);

                Log("[AI Core] taskkill exit code: " + taskKill.ExitCode);
            }
            catch (Exception ex)
            {
                Log("[AI Core] taskkill failed: " + ex.Message);
            }
        }
        #endregion

        #region port
        private bool TrySelectAvailablePort(out int port)
        {
            if (CanBindApiPort(_primaryPort))
            {
                port = _primaryPort;
                return true;
            }

            if (CanBindApiPort(_secondaryPort))
            {
                port = _secondaryPort;
                return true;
            }

            port = 0;
            return false;

            static bool CanBindApiPort(int port)
            {
                TcpListener? listener = null;
                try
                {
                    listener = new TcpListener(IPAddress.Loopback, port);
                    listener.Start();
                    return true;
                }
                catch (SocketException)
                {
                    return false;
                }
                finally
                {
                    listener?.Stop();
                }
            }
        }

        private static async Task<bool> CanConnectToApiPortAsync(int port, CancellationToken token, int timeout = 200)
        {
            using Socket socket = new(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp
            );

            using SocketAsyncEventArgs args = new()
            {
                RemoteEndPoint = new IPEndPoint(IPAddress.Parse(Host), port)
            };

            TaskCompletionSource<SocketError> completion = new(
                TaskCreationOptions.RunContinuationsAsynchronously
            );

            args.Completed += OnCompleted;

            try
            {
                bool pending = socket.ConnectAsync(args);

                if (!pending)
                {
                    return args.SocketError == SocketError.Success;
                }

                using (token.Register(() => completion.TrySetCanceled()))
                {
                    Task completedTask = await Task.WhenAny(
                        completion.Task,
                        Task.Delay(timeout, token)
                    );

                    if (completedTask == completion.Task && completion.Task.IsCompletedSuccessfully)
                    {
                        return await completion.Task == SocketError.Success;
                    }

                    return false;
                }
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            finally
            {
                args.Completed -= OnCompleted;
            }

            void OnCompleted(object? sender, SocketAsyncEventArgs e)
            {
                completion.TrySetResult(e.SocketError);
            }
        }
        #endregion
    }
}
