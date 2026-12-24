#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class LoadPlaySaveResult
    {
        public ConnectionState State { get; set; }
        public LoadPlaySaveResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static LoadPlaySaveResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static LoadPlaySaveResult Ready(LoadPlaySaveResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.PlayDataLoadSuccessful
            };
        }

        public static LoadPlaySaveResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
