#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class CreateBookSaveResult
    {
        public ConnectionState State { get; set; }
        public CreateBookSaveResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static CreateBookSaveResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static CreateBookSaveResult Ready(CreateBookSaveResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.SaveDataCreationSuccessful
            };
        }

        public static CreateBookSaveResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
