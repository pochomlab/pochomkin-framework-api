#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetValuesResult
    {
        public ConnectionState State { get; set; }
        public GetValuesResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetValuesResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetValuesResult Ready(GetValuesResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.ParametersSuccessfullyRetrieved
            };
        }

        public static GetValuesResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
