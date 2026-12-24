#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class CheckStatusResult
    {
        public ConnectionState State { get; set; }
        public CheckStatusResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static CheckStatusResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static CheckStatusResult Ready(CheckStatusResponse status)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = status,
                Message = MSG.CheckStatusSuccessful
            };
        }

        public static CheckStatusResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
