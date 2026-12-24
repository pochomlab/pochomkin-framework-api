#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class UploadEventTemplateResult
    {
        public ConnectionState State { get; set; }
        public UploadEventTemplateResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static UploadEventTemplateResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static UploadEventTemplateResult Ready(UploadEventTemplateResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.EventTemplateUploadSuccessful
            };
        }

        public static UploadEventTemplateResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
