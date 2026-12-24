#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class UploadBookResult
    {
        public ConnectionState State { get; set; }
        public UploadBookResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static UploadBookResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static UploadBookResult Ready(UploadBookResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.EpubUploadSuccessful
            };
        }

        public static UploadBookResult Error(string? message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = string.IsNullOrWhiteSpace(message) ? MSG.EpubUploadFailed : message
            };
        }
    }
}
