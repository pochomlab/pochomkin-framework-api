#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetVersionResult
    {
        public ConnectionState State { get; set; }
        public GetVersionResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetVersionResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetVersionResult Ready(GetVersionResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.VersionInfoRetrievedSuccessfully
            };
        }

        public static GetVersionResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
