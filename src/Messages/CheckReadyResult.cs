#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class CheckReadyResult
    {
        public ConnectionState State { get; set; }
        public CheckReadyResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static CheckReadyResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static CheckReadyResult Ready(CheckReadyResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.ReadyForLinking
            };
        }

        public static CheckReadyResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
