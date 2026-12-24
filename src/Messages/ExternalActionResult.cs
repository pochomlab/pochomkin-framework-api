#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class ExternalActionResult
    {
        public ConnectionState State { get; set; }
        public ExternalActionResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static ExternalActionResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static ExternalActionResult Ready(
            ExternalActionResponse response,
            string message
        )
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = message
            };
        }

        public static ExternalActionResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = string.IsNullOrWhiteSpace(message)
                    ? MSG.OperationFailed
                    : message
            };
        }
    }
}
