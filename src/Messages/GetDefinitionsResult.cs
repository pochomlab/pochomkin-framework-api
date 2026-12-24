#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetDefinitionsResult
    {
        public ConnectionState State { get; set; }
        public GetDefinitionsResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetDefinitionsResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetDefinitionsResult Ready(GetDefinitionsResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.DefinitionsSuccessfullyRetrieved
            };
        }

        public static GetDefinitionsResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
