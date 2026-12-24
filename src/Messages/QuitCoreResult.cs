#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class QuitCoreResult
    {
        public ConnectionState State { get; set; }
        public QuitCoreResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static QuitCoreResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static QuitCoreResult Ready(QuitCoreResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.CoreShutdownRequested
            };
        }

        public static QuitCoreResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
