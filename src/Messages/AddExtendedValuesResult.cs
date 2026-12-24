#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class AddExtendedValuesResult
    {
        public ConnectionState State { get; set; }
        public AddExtendedValuesResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static AddExtendedValuesResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static AddExtendedValuesResult Ready(AddExtendedValuesResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.ExternalParametersAdded
            };
        }

        public static AddExtendedValuesResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
