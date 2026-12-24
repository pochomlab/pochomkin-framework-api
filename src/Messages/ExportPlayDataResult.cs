#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class ExportPlayDataResult
    {
        public ConnectionState State { get; set; }
        public ExportPlayDataResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static ExportPlayDataResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static ExportPlayDataResult Ready(ExportPlayDataResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.EpubExportSuccessful
            };
        }

        public static ExportPlayDataResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
