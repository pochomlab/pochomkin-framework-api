#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class PrepareSessionResult
    {
        public ConnectionState State { get; set; }
        public PrepareSessionResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static PrepareSessionResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static PrepareSessionResult Ready(PrepareSessionResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.ParametersRegisteredSuccessfully
            };
        }

        public static PrepareSessionResult Error(string message, PrepareSessionResponse? Response = null)
        {
            return new()
            {
                State = ConnectionState.Error,
                Response = Response,
                Message = message
            };
        }
    }
}
