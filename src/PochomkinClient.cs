#nullable enable
using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Messages;
using PochomLab.PochomkinFrameworkApi.Utils;
using System.Net.Http.Headers;
using System.Text;

#if UNITY_5_3_OR_NEWER
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
#endif

namespace PochomLab.PochomkinFrameworkApi
{
    using MSG = Constants.ErrorMessages;

    public sealed class PochomkinClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _appId;
        private string EscapedAppId => Uri.EscapeDataString(_appId);

        public PochomkinClient(
            string url,
            string appId,
            TimeSpan? timeout = null
        )
        {
            Uri address = new(url);

            if (string.IsNullOrWhiteSpace(appId))
            {
                throw new ArgumentException(MSG.ApplicationIdIsBlank, nameof(appId));
            }

            _appId = appId;

            _httpClient = new HttpClient()
            {
                BaseAddress = address,
                Timeout = timeout ?? TimeSpan.FromSeconds(2)
            };
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }

        #region startup
        public async Task<CheckReadyResult> CheckReadyAsync()
        {
            try
            {
                string jsonResponse = await _httpClient.GetStringAsync("/ready");

                CheckReadyResponse? response = JsonConvert.DeserializeObject<CheckReadyResponse>(jsonResponse);

                if (response == null || !response.Ok)
                {
                    return CheckReadyResult.Error(MSG.InvalidError);
                }

                return CheckReadyResult.Ready(response);
            }
            catch (HttpRequestException)
            {
                return CheckReadyResult.NotRunning();
            }
            catch (TaskCanceledException)
            {
                return CheckReadyResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return CheckReadyResult.Error(MSG.ConnectionFailed);
            }
        }

        public async Task<QuitCoreResult> QuitCoreAsync()
        {
            try
            {
                using HttpResponseMessage httpResponse = await _httpClient.PostAsync("/core/quit", null);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return QuitCoreResult.Error(MSG.CoreShutdownFailed);
                }

                string jsonResponse = await httpResponse.Content.ReadAsStringAsync();

                QuitCoreResponse? response = JsonConvert.DeserializeObject<QuitCoreResponse>(jsonResponse);

                if (response == null)
                {
                    return QuitCoreResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return QuitCoreResult.Error(MSG.CoreShutdownFailed);
                }

                return QuitCoreResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return QuitCoreResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return QuitCoreResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return QuitCoreResult.Error(MSG.CoreShutdownFailed);
            }
        }
        #endregion

        #region version
        public async Task<GetVersionResult> GetVersionAsync()
        {
            try
            {
                string jsonResponse = await _httpClient.GetStringAsync("/version");

                GetVersionResponse? response = JsonConvert.DeserializeObject<GetVersionResponse>(jsonResponse);

                if (response == null)
                {
                    return GetVersionResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetVersionResult.Error(MSG.VersionInfoFailed);
                }

                return GetVersionResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetVersionResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetVersionResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetVersionResult.Error(MSG.ConnectionFailed);
            }
        }
        #endregion

        #region Initialize
        public async Task<GetLibraryBooksResult> GetLibraryBooksAsync()
        {
            try
            {
                string jsonResponse = await _httpClient.GetStringAsync("/books");

                GetLibraryBooksResponse? response =
                    JsonConvert.DeserializeObject<GetLibraryBooksResponse>(jsonResponse);

                if (response == null || !response.Ok)
                {
                    return GetLibraryBooksResult.Error(MSG.InvalidError);
                }

                return GetLibraryBooksResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetLibraryBooksResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetLibraryBooksResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetLibraryBooksResult.Error(MSG.ConnectionFailed);
            }
        }

        public async Task<CreateBookSaveResult> CreateBookSaveAsync(string bookId, string name)
        {
            try
            {
                CreateBookSaveRequest request = new()
                {
                    BookId = bookId,
                    Name = name
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse = await _httpClient.PostAsync("/books/saves", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return CreateBookSaveResult.Error(MSG.SaveDataCreationFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                CreateBookSaveResponse? response =
                    JsonConvert.DeserializeObject<CreateBookSaveResponse>(responseJson);

                if (response == null)
                {
                    return CreateBookSaveResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return CreateBookSaveResult.Error(MSG.SaveDataCreationFailed);
                }

                if (string.IsNullOrWhiteSpace(response.Save.Path))
                {
                    return CreateBookSaveResult.Error(MSG.SavePathWasNotReturned);
                }

                return CreateBookSaveResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return CreateBookSaveResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return CreateBookSaveResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return CreateBookSaveResult.Error(MSG.SaveDataCreationFailed);
            }
        }

        public async Task<GetBookSavesResult> GetBookSavesAsync(string? bookId = null)
        {
            try
            {
                string path = "/books/saves";

                if (!string.IsNullOrWhiteSpace(bookId))
                {
                    path += "?book_id=" + Uri.EscapeDataString(bookId);
                }

                string jsonResponse = await _httpClient.GetStringAsync(path);

                GetBookSavesResponse? response = JsonConvert.DeserializeObject<GetBookSavesResponse>(jsonResponse);

                if (response == null)
                {
                    return GetBookSavesResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetBookSavesResult.Error(MSG.FailedToRetrieveSaveDataList);
                }

                return GetBookSavesResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetBookSavesResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetBookSavesResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetBookSavesResult.Error(MSG.FailedToRetrieveSaveDataList);
            }
        }

        public async Task<UploadBookResult> UploadBookAsync(string epubPath)
        {
            if (!File.Exists(epubPath))
            {
                return UploadBookResult.Error(MSG.EpubFileNotFound);
            }

            try
            {
                await using FileStream stream = File.OpenRead(epubPath);

                using MultipartFormDataContent content = new();
                using StreamContent fileContent = new(stream);

                fileContent.Headers.ContentType =
                    new MediaTypeHeaderValue("application/epub+zip");

                content.Add(fileContent, "file", Path.GetFileName(epubPath));

                HttpResponseMessage httpResponse = await _httpClient.PostAsync("/books/upload", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return UploadBookResult.Error(MSG.EpubUploadFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                UploadBookResponse? response = JsonConvert.DeserializeObject<UploadBookResponse>(responseJson);

                if (response == null)
                {
                    return UploadBookResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return UploadBookResult.Error(response.Error);
                }

                return UploadBookResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return UploadBookResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return UploadBookResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return UploadBookResult.Error(MSG.EpubUploadFailed);
            }
        }

        public async Task<LoadPlaySaveResult> LoadPlaySaveAsync(string savePath)
        {
            try
            {
                LoadPlaySaveRequest request = new()
                {
                    SavePath = savePath
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse = await _httpClient.PostAsync("/play/load", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return LoadPlaySaveResult.Error(MSG.PlayDataLoadFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                LoadPlaySaveResponse? response = JsonConvert.DeserializeObject<LoadPlaySaveResponse>(responseJson);

                if (response == null)
                {
                    return LoadPlaySaveResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return LoadPlaySaveResult.Error(MSG.PlayDataLoadFailed);
                }

                return LoadPlaySaveResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return LoadPlaySaveResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return LoadPlaySaveResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return LoadPlaySaveResult.Error(MSG.PlayDataLoadFailed);
            }
        }

        public async Task<CheckStatusResult> CheckStatusAsync()
        {
            try
            {
                string jsonResponse = await _httpClient.GetStringAsync("/external/ready");

                CheckStatusResponse? response = JsonConvert.DeserializeObject<CheckStatusResponse>(jsonResponse);

                if (response == null || !response.Ok)
                {
                    return CheckStatusResult.Error(MSG.InvalidError);
                }

                return CheckStatusResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return CheckStatusResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return CheckStatusResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return CheckStatusResult.Error(MSG.ConnectionFailed);
            }
        }

        public async Task<CheckPlayedResult> CheckPlayedAsync()
        {
            try
            {
                string jsonResponse = await _httpClient.GetStringAsync($"/external/played/{EscapedAppId}");

                CheckPlayedResponse? response = JsonConvert.DeserializeObject<CheckPlayedResponse>(jsonResponse);

                if (response == null || !response.Ok)
                {
                    return CheckPlayedResult.Error(MSG.InvalidError);
                }

                return CheckPlayedResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return CheckPlayedResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return CheckPlayedResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return CheckPlayedResult.Error(MSG.RegistrationFailed);
            }
        }

        public async Task<PrepareSessionResult> PrepareSessionAsync(PrepareSessionRequest request)
        {
            try
            {
                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/prepare", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return PrepareSessionResult.Error(MSG.AdditionalParametersFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                PrepareSessionResponse? response =
                    JsonConvert.DeserializeObject<PrepareSessionResponse>(responseJson);

                if (response == null)
                {
                    return PrepareSessionResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return PrepareSessionResult.Error(MSG.ParametersConflictOccurred, response);
                }

                return PrepareSessionResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return PrepareSessionResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return PrepareSessionResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return PrepareSessionResult.Error(MSG.ParametersRegistrationFailed);
            }
        }

        public async Task<ResumeSessionResult> ResumeSessionAsync(string appName, IReadOnlyList<string> paths)
        {
            try
            {
                ResumeSessionRequest request = new()
                {
                    AppId = _appId,
                    AppName = appName,
                    Paths = new List<string>(paths)
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/resume", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return ResumeSessionResult.Error(MSG.AdditionalParametersFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                ResumeSessionResponse? response =
                    JsonConvert.DeserializeObject<ResumeSessionResponse>(responseJson);

                if (response == null)
                {
                    return ResumeSessionResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return ResumeSessionResult.Error(MSG.ParametersMissing, response);
                }

                return ResumeSessionResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return ResumeSessionResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return ResumeSessionResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return ResumeSessionResult.Error(MSG.AdditionalParametersFailed);
            }
        }

        public async Task<ExportPlayDataResult> ExportPlayDataAsync()
        {
            try
            {
                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/epub/export", null);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return ExportPlayDataResult.Error(MSG.EpubExportFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                ExportPlayDataResponse? response =
                    JsonConvert.DeserializeObject<ExportPlayDataResponse>(responseJson);

                if (response == null)
                {
                    return ExportPlayDataResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return ExportPlayDataResult.Error(MSG.EpubExportFailed);
                }

                return ExportPlayDataResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return ExportPlayDataResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return ExportPlayDataResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return ExportPlayDataResult.Error(MSG.EpubExportFailed);
            }
        }
        #endregion

        #region get
        public async Task<GetStateResult> GetStateAsync()
        {
            try
            {
                string jsonResponse = await _httpClient.GetStringAsync("/state");

                GetStateResponse? response = JsonConvert.DeserializeObject<GetStateResponse>(jsonResponse);

                if (response == null || !response.Ok)
                {
                    return GetStateResult.Error(MSG.InvalidError);
                }

                if (!response.Loaded)
                {
                    return GetStateResult.Error(MSG.IsRunningButPlayDataNotLoaded);
                }

                return GetStateResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetStateResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetStateResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetStateResult.Error(MSG.FailedToRetrieveStatus);
            }
        }

        public async Task<GetDefinitionsResult> GetStandardDefinitionsAsync(IReadOnlyList<string> paths)
        {
            try
            {
                GetDefinitionsRequest request = new()
                {
                    AppId = _appId,
                    Paths = new List<string>(paths)
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/status/standard/definitions", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return GetDefinitionsResult.Error(MSG.FailedToRetrieveDefinitions);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                GetDefinitionsResponse? response =
                    JsonConvert.DeserializeObject<GetDefinitionsResponse>(responseJson);

                if (response == null)
                {
                    return GetDefinitionsResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetDefinitionsResult.Error(MSG.ExternalSessionNotPrepared);
                }

                return GetDefinitionsResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetDefinitionsResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetDefinitionsResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetDefinitionsResult.Error(MSG.FailedToRetrieveDefinitions);
            }
        }

        public async Task<GetDefinitionsResult> GetExtendedDefinitionsAsync(IReadOnlyList<string> paths)
        {
            try
            {
                GetDefinitionsRequest request = new()
                {
                    AppId = _appId,
                    Paths = new List<string>(paths)
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/status/extended/definitions", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return GetDefinitionsResult.Error(MSG.FailedToRetrieveDefinitions);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                GetDefinitionsResponse? response =
                    JsonConvert.DeserializeObject<GetDefinitionsResponse>(responseJson);

                if (response == null)
                {
                    return GetDefinitionsResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetDefinitionsResult.Error(MSG.ExternalSessionNotPrepared);
                }

                return GetDefinitionsResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetDefinitionsResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetDefinitionsResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetDefinitionsResult.Error(MSG.FailedToRetrieveDefinitions);
            }
        }

        public async Task<GetValuesResult> GetValuesAsync(IReadOnlyList<string> paths)
        {
            try
            {
                GetValuesRequest request = new()
                {
                    AppId = _appId,
                    Paths = new List<string>(paths)
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/status/values", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return GetValuesResult.Error(MSG.FailedToRetrieveParameters);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                GetValuesResponse? response = JsonConvert.DeserializeObject<GetValuesResponse>(responseJson);

                if (response == null)
                {
                    return GetValuesResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetValuesResult.Error(MSG.ExternalSessionNotPrepared);
                }

                return GetValuesResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetValuesResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetValuesResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetValuesResult.Error(MSG.FailedToRetrieveParameters);
            }
        }

        public async Task<GetGrowthResult> GetGrowthAsync()
        {
            try
            {
                GetGrowthRequest request = new()
                {
                    AppId = _appId
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/status/growth", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return GetGrowthResult.Error(MSG.FailedToRetrieveGrowth);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                GetGrowthResponse? response = JsonConvert.DeserializeObject<GetGrowthResponse>(responseJson);

                if (response == null)
                {
                    return GetGrowthResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetGrowthResult.Error(MSG.ExternalSessionNotPrepared);
                }

                return GetGrowthResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetGrowthResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetGrowthResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetGrowthResult.Error(MSG.FailedToRetrieveGrowth);
            }
        }
        #endregion

        #region update
        public async Task<ExternalUpdateValuesResult> UpdateExternalValuesAsync(Dictionary<string, object?> values)
        {
            try
            {
                ExternalUpdateRequest request = new()
                {
                    AppId = _appId,
                    Values = values
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/status/update", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return ExternalUpdateValuesResult.Error(MSG.FailedToUpdateExtendedParameters);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                ExternalUpdateResponse? response = JsonConvert.DeserializeObject<ExternalUpdateResponse>(responseJson);

                if (response == null)
                {
                    return ExternalUpdateValuesResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return ExternalUpdateValuesResult.Error(MSG.ExternalSessionNotPrepared);
                }

                return ExternalUpdateValuesResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return ExternalUpdateValuesResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return ExternalUpdateValuesResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return ExternalUpdateValuesResult.Error(MSG.FailedToUpdateExtendedParameters);
            }
        }
        #endregion

        #region add
        public async Task<AddStandardValuesResult> AddStandardValuesAsync(Dictionary<string, double> values)
        {
            try
            {
                AddStandardValuesRequest request = new()
                {
                    AppId = _appId,
                    Values = values
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/status/standard/add", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return AddStandardValuesResult.Error(MSG.FailedToAddStandardParameters);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                AddStandardValuesResponse? response =
                    JsonConvert.DeserializeObject<AddStandardValuesResponse>(responseJson);

                if (response == null)
                {
                    return AddStandardValuesResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return AddStandardValuesResult.Error(MSG.ExternalSessionNotPrepared);
                }

                return AddStandardValuesResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return AddStandardValuesResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return AddStandardValuesResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return AddStandardValuesResult.Error(MSG.FailedToAddStandardParameters);
            }
        }

        public async Task<AddExtendedValuesResult> AddExtendedValuesAsync(Dictionary<string, double> values)
        {
            try
            {
                AddExtendedValuesRequest request = new()
                {
                    AppId = _appId,
                    Values = values
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/status/extended/add", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return AddExtendedValuesResult.Error(MSG.FailedToUpdateExtendedParameters);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                AddExtendedValuesResponse? response =
                  JsonConvert.DeserializeObject<AddExtendedValuesResponse>(responseJson);

                if (response == null)
                {
                    return AddExtendedValuesResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return AddExtendedValuesResult.Error(MSG.ExternalSessionNotPrepared);
                }

                return AddExtendedValuesResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return AddExtendedValuesResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return AddExtendedValuesResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return AddExtendedValuesResult.Error(MSG.FailedToAddExtendedParameters);
            }
        }
        #endregion

        #region actions
        public Task<ExternalActionResult> SaveAsync()
        {
            ExternalActionRequest request = new()
            {
                AppId = _appId
            };

            return SendExternalActionAsync(
                "/external/action/save",
                request,
                MSG.SaveProcessingSuccessful,
                MSG.SaveProcessingFailed
            );
        }

        public Task<ExternalActionResult> EatAsync(
            string label,
            int eatCount,
            double fullnessRecoveryMin,
            double fullnessRecoveryMax
        )
        {
            ExternalEatActionRequest request = new()
            {
                AppId = _appId,
                Label = label,
                EatCount = eatCount,
                FullnessRecovery = new()
                {
                    Min = fullnessRecoveryMin,
                    Max = fullnessRecoveryMax
                }
            };

            return SendExternalActionAsync(
                "/external/action/eat",
                request,
                MSG.MealProcessingSuccessful,
                MSG.MealProcessingFailed
            );
        }

        public Task<ExternalActionResult> SleepAsync()
        {
            ExternalActionRequest request = new()
            {
                AppId = _appId
            };

            return SendExternalActionAsync(
                "/external/action/sleep",
                request,
                MSG.SleepProcessingSuccessful,
                MSG.SleepProcessingFailed
            );
        }

        public Task<ExternalActionResult> WakeupAsync()
        {
            ExternalActionRequest request = new()
            {
                AppId = _appId
            };

            return SendExternalActionAsync(
                "/external/action/wakeup",
                request,
                MSG.WakeUpProcessingSuccessful,
                MSG.WakeUpProcessingFailed
            );
        }

        public Task<ExternalActionResult> MoodAsync(string mood)
        {
            ExternalMoodActionRequest request = new()
            {
                AppId = _appId,
                Mood = mood
            };

            return SendExternalActionAsync(
                "/external/action/mood",
                request,
                MSG.MoodProcessingSuccessful,
                MSG.MoodProcessingFailed
            );
        }

        private async Task<ExternalActionResult> SendExternalActionAsync(
            string path,
            object request,
            string successMessage,
            string failureMessage
        )
        {
            try
            {
                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync(path, content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return ExternalActionResult.Error(failureMessage);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                ExternalActionResponse? response =
                    JsonConvert.DeserializeObject<ExternalActionResponse>(responseJson);

                if (response == null)
                {
                    return ExternalActionResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return ExternalActionResult.Error(failureMessage);
                }

                return ExternalActionResult.Ready(response, successMessage);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return ExternalActionResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return ExternalActionResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return ExternalActionResult.Error(failureMessage);
            }
        }
        #endregion

        #region event
        public async Task<GetEventTemplatesResult> GetEventTemplatesAsync()
        {
            try
            {
                using HttpResponseMessage httpResponse =
                    await _httpClient.GetAsync("/external/event/templates");

                if (!httpResponse.IsSuccessStatusCode)
                {
                    string errorText = await httpResponse.Content.ReadAsStringAsync();
                    DLog.Error(errorText);
                    return GetEventTemplatesResult.Error(MSG.EventTemplatesRetrievalFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                GetEventTemplatesResponse? response = JsonConvert.DeserializeObject<GetEventTemplatesResponse>(responseJson);

                if (response == null)
                {
                    return GetEventTemplatesResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetEventTemplatesResult.Error(MSG.EventTemplatesRetrievalFailed);
                }

                return GetEventTemplatesResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetEventTemplatesResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetEventTemplatesResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetEventTemplatesResult.Error(MSG.EventTemplatesRetrievalFailed);
            }
        }

        public async Task<UploadEventTemplateResult> UploadEventTemplateAsync(string yamlPath)
        {
            if (!File.Exists(yamlPath))
            {
                return UploadEventTemplateResult.Error(MSG.EventTemplateFileNotFound);
            }

            try
            {
                await using FileStream stream = File.OpenRead(yamlPath);

                using MultipartFormDataContent content = new();
                using StreamContent fileContent = new(stream);

                fileContent.Headers.ContentType =
                    new MediaTypeHeaderValue("application/x-yaml");

                content.Add(fileContent, "file", Path.GetFileName(yamlPath));

                HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/event/templates/upload", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return UploadEventTemplateResult.Error(MSG.EventTemplateUploadFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                UploadEventTemplateResponse? response =
                    JsonConvert.DeserializeObject<UploadEventTemplateResponse>(responseJson);

                if (response == null)
                {
                    return UploadEventTemplateResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return UploadEventTemplateResult.Error(MSG.EventTemplateUploadFailed);
                }

                return UploadEventTemplateResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return UploadEventTemplateResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return UploadEventTemplateResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return UploadEventTemplateResult.Error(MSG.EventTemplateUploadFailed);
            }
        }

        public async Task<ExternalEventPageResult> CreateEventPageWithBackgroundImagePathAsync(
            string eventId,
            string backgroundImagePath,
            string templateId = "default"
        )
        {
            try
            {
                byte[] bytes = await File.ReadAllBytesAsync(backgroundImagePath);
                string base64 = Convert.ToBase64String(bytes);

                ExternalEventPageRequest request = new()
                {
                    AppId = _appId,
                    EventId = eventId,
                    TemplateId = templateId,
                    Background = new()
                    {
                        FileName = Path.GetFileName(backgroundImagePath),
                        ContentType = GetImageContentType(backgroundImagePath),
                        Data = base64
                    }
                };

                return await CreateEventPageAsync(request);
            }
            catch (FileNotFoundException ex)
            {
                DLog.Exception(ex);
                return ExternalEventPageResult.Error(MSG.EventPageImageNotFound);
            }
            catch (DirectoryNotFoundException ex)
            {
                DLog.Exception(ex);
                return ExternalEventPageResult.Error(MSG.EventPageImagesFolderNotFound);
            }
            catch (IOException ex)
            {
                DLog.Exception(ex);
                return ExternalEventPageResult.Error(MSG.EventPageImagesLoadingFailed);
            }
        }

        private static string GetImageContentType(string imagePath)
        {
            return Path.GetExtension(imagePath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".webp" => "image/webp",
                _ => "image/png"
            };
        }

        public async Task<ExternalEventPageResult> CreateEventPageAsync(ExternalEventPageRequest request)
        {
            const string path = "/external/event/page";

            try
            {
                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse = await _httpClient.PostAsync(path, content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return ExternalEventPageResult.Error(MSG.EventPageCreationFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                ExternalEventPageResponse? response =
                    JsonConvert.DeserializeObject<ExternalEventPageResponse>(responseJson);

                if (response == null)
                {
                    return ExternalEventPageResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return ExternalEventPageResult.Error(MSG.EventPageCreationFailed);
                }

                return ExternalEventPageResult.Ready(response, MSG.EventPageCreationSuccessful);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return ExternalEventPageResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return ExternalEventPageResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return ExternalEventPageResult.Error(MSG.EventPageCreationFailed);
            }
        }
        #endregion

        #region images
        public Task<byte[]?> GetSpriteImageBytesAsync()
        {
            return GetImageBytesAsync(
                $"/external/image/sprite?app_id={EscapedAppId}",
                "sprite image"
            );
        }

        public Task<byte[]?> GetBackgroundImageBytesAsync()
        {
            return GetImageBytesAsync(
                $"/external/image/background?app_id={EscapedAppId}",
                "background image"
            );
        }

        public Task<byte[]?> GetPoseImageBytesAsync(string poseName)
        {
            string escapedPoseName = Uri.EscapeDataString(poseName);

            return GetImageBytesAsync(
                $"/external/image/pose/{escapedPoseName}?app_id={EscapedAppId}",
                $"pose image: {poseName}"
            );
        }

        private async Task<byte[]?> GetImageBytesAsync(string path, string debugName)
        {
            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(path);

                if (!response.IsSuccessStatusCode)
                {
                    DLog.Print($"{debugName} failed: {response.StatusCode}");
                    return null;
                }

                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return null;
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return null;
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return null;
            }
        }
        #endregion

        #region llm
        public async Task<CreateLlmJobResult> CreateLlmJobAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return CreateLlmJobResult.Error(MSG.LlmPromptIsBlank);
            }

            try
            {
                CreateLlmJobRequest request = new()
                {
                    AppId = _appId,
                    Prompt = prompt
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage httpResponse =
                    await _httpClient.PostAsync("/external/llm/jobs", content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return CreateLlmJobResult.Error(MSG.LlmJobCreationFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                CreateLlmJobResponse? response =
                  JsonConvert.DeserializeObject<CreateLlmJobResponse>(responseJson);

                if (response == null)
                {
                    return CreateLlmJobResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return CreateLlmJobResult.Error(response.Error);
                }

                if (string.IsNullOrWhiteSpace(response.JobId))
                {
                    return CreateLlmJobResult.Error(MSG.LlmJobCreationFailed);
                }

                return CreateLlmJobResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return CreateLlmJobResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return CreateLlmJobResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return CreateLlmJobResult.Error(MSG.LlmJobCreationFailed);
            }
        }

        public async Task<GetLlmJobResult> GetLlmJobAsync(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
            {
                return GetLlmJobResult.Error(MSG.LlmJobIdIsBlank);
            }

            try
            {
                string path = "/external/llm/jobs/" + Uri.EscapeDataString(jobId);

                string jsonResponse = await _httpClient.GetStringAsync(path);

                GetLlmJobResponse? response = JsonConvert.DeserializeObject<GetLlmJobResponse>(jsonResponse);

                if (response == null)
                {
                    return GetLlmJobResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return GetLlmJobResult.Error(response.Error);
                }

                return GetLlmJobResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return GetLlmJobResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return GetLlmJobResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return GetLlmJobResult.Error(MSG.LlmJobRetrieveFailed);
            }
        }

        public async Task<DeleteLlmJobResult> DeleteLlmJobAsync(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
            {
                return DeleteLlmJobResult.Error(MSG.LlmJobIdIsBlank);
            }

            try
            {
                string path = "/external/llm/jobs/" + Uri.EscapeDataString(jobId);

                using HttpResponseMessage httpResponse = await _httpClient.DeleteAsync(path);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return DeleteLlmJobResult.Error(MSG.LlmJobDeleteFailed);
                }

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                DeleteLlmJobResponse? response = JsonConvert.DeserializeObject<DeleteLlmJobResponse>(responseJson);

                if (response == null)
                {
                    return DeleteLlmJobResult.Error(MSG.InvalidError);
                }

                if (!response.Ok)
                {
                    return DeleteLlmJobResult.Error(response.Error);
                }

                return DeleteLlmJobResult.Ready(response);
            }
            catch (HttpRequestException ex)
            {
                DLog.Exception(ex);
                return DeleteLlmJobResult.NotRunning();
            }
            catch (TaskCanceledException ex)
            {
                DLog.Exception(ex);
                return DeleteLlmJobResult.NotRunning();
            }
            catch (Exception ex)
            {
                DLog.Exception(ex);
                return DeleteLlmJobResult.Error(MSG.LlmJobDeleteFailed);
            }
        }
        #endregion
    }
}
