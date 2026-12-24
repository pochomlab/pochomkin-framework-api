#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class ResumeSessionResult
    {
        public ConnectionState State { get; set; }
        public ResumeSessionResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static ResumeSessionResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static ResumeSessionResult Ready(ResumeSessionResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.ResumeSessionSuccessfully
            };
        }

        public static ResumeSessionResult Error(string message, ResumeSessionResponse? response = null)
        {
            return new()
            {
                State = ConnectionState.Error,
                Response = response,
                Message = string.IsNullOrWhiteSpace(message)
                    ? MSG.ResumeSessionFailed
                    : message
            };
        }
    }
}
