#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetEventTemplatesResult
    {
        public ConnectionState State { get; set; }
        public GetEventTemplatesResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetEventTemplatesResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetEventTemplatesResult Ready(GetEventTemplatesResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.EventTemplatesRetrieved
            };
        }

        public static GetEventTemplatesResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
