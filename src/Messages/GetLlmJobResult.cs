#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetLlmJobResult
    {
        public ConnectionState State { get; set; }
        public GetLlmJobResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetLlmJobResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetLlmJobResult Ready(GetLlmJobResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.LlmJobRetrieved
            };
        }

        public static GetLlmJobResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = string.IsNullOrWhiteSpace(message)
                    ? MSG.LlmJobRetrieveFailed
                    : message
            };
        }
    }
}
