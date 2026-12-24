#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class CheckPlayedResult
    {
        public ConnectionState State { get; set; }
        public CheckPlayedResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static CheckPlayedResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static CheckPlayedResult Ready(CheckPlayedResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.CheckPlayedSuccessful
            };
        }

        public static CheckPlayedResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
