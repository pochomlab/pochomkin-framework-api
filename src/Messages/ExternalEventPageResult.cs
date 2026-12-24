#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class ExternalEventPageResult
    {
        public ConnectionState State { get; set; }
        public ExternalEventPageResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static ExternalEventPageResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static ExternalEventPageResult Ready(
            ExternalEventPageResponse response,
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

        public static ExternalEventPageResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
