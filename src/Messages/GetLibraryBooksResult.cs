#nullable enable
using PochomLab.PochomkinFrameworkApi.Definitions;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    using MSG = Constants.ErrorMessages;

    public sealed class GetLibraryBooksResult
    {
        public ConnectionState State { get; set; }
        public GetLibraryBooksResponse? Response { get; set; }
        public string Message { get; set; } = "";

        public static GetLibraryBooksResult NotRunning()
        {
            return new()
            {
                State = ConnectionState.NotRunning,
                Message = MSG.NotRunning
            };
        }

        public static GetLibraryBooksResult Ready(GetLibraryBooksResponse response)
        {
            return new()
            {
                State = ConnectionState.Ready,
                Response = response,
                Message = MSG.StatusRetrieved
            };
        }

        public static GetLibraryBooksResult Error(string message)
        {
            return new()
            {
                State = ConnectionState.Error,
                Message = message
            };
        }
    }
}
