#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class CreateLlmJobResult
    {
        public ConnectionState State { get; set; }
        public CreateLlmJobResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static CreateLlmJobResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static CreateLlmJobResult Ready(CreateLlmJobResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.LlmJobCreationSuccessful
            };
        }

        public static CreateLlmJobResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = string.IsNullOrWhiteSpace(message)
                    ? MSG.LlmJobCreationFailed
                    : message
            };
        }
    }
}
