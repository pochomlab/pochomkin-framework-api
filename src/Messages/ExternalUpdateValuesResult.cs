#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class ExternalUpdateValuesResult
    {
        public ConnectionState State { get; set; }
        public ExternalUpdateResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static ExternalUpdateValuesResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static ExternalUpdateValuesResult Ready(ExternalUpdateResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.ExternalParametersUpdated
            };
        }

        public static ExternalUpdateValuesResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}