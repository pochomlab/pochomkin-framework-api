#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class DeleteLlmJobResult
    {
        public ConnectionState State { get; set; }
        public DeleteLlmJobResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static DeleteLlmJobResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static DeleteLlmJobResult Ready(DeleteLlmJobResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.LlmJobDeleted
            };
        }

        public static DeleteLlmJobResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = string.IsNullOrWhiteSpace(message)
                    ? MSG.LlmJobDeleteFailed
                    : message
            };
        }
    }
}
