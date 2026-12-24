#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetBookSavesResult
    {
        public ConnectionState State { get; set; }
        public GetBookSavesResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetBookSavesResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetBookSavesResult Ready(GetBookSavesResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.SaveDataListRetrieved
            };
        }

        public static GetBookSavesResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
