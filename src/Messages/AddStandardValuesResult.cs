#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class AddStandardValuesResult
    {
        public ConnectionState State { get; set; }
        public AddStandardValuesResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static AddStandardValuesResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static AddStandardValuesResult Ready(AddStandardValuesResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.StandardParametersAdded
            };
        }

        public static AddStandardValuesResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
