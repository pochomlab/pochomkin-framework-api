#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetGrowthResult
    {
        public ConnectionState State { get; set; }
        public GetGrowthResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetGrowthResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetGrowthResult Ready(GetGrowthResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.GrowthSuccessfullyRetrieved
            };
        }

        public static GetGrowthResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
