using EquityToolsBackground.Entities;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using EquityToolsBackground.Models;
using EquityToolsBackground.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EquityToolsBackground.API
{
    public interface ICommunicationAPI
    {
        Task<ResultModel<CommunicationBatchResponse>> CreateBatch(string token, string deviceIdentifier, CommunicationBatchRequest request);
        // Task<ResultModel<bool>> AddColumns(string token, string deviceIdentifier, int batchId, [FromBody] List<string> columns);
        // Task<ResultModel<bool>> AddRows(string token, string deviceIdentifier, int batchId, [FromBody] List<Dictionary<string, string>> rows);
        // Task<ResultModel<bool>> UpdateBatchDetails(string token, string deviceIdentifier, int batchId, [FromBody] CommunicationBatchUpdateDto dto);
        Task<ResultModel<bool>> GenerateMessages(string token, string deviceIdentifier, int batchId);
        Task<ResultModel<ObjectList<CommunicationBatchResponse>>> Get(string token, string deviceIdentifier, DateTime? fromDate, DateTime? toDate, int pageCount = 10, int currentPage = 1);
        Task<ResultModel<ObjectList<CommunicationBatchFileRowResponse>>> GetRows(string token, string deviceIdentifier, int batchId, int pageCount = 10, int currentPage = 1);
        Task<ResultModel<ObjectList<CommunicationMessageResponse>>> GetMessages(string token, string deviceIdentifier, int batchId, int pageCount = 10, int currentPage = 1);

    }

    public class CommunicationAPI : ICommunicationAPI
    {
        private readonly IEncryptionService _encryptionService;
        private readonly AppSettings _appSettings;
        string token = "";
        string publicKey = "";
        BaseHttp baseHttp;

        public CommunicationAPI(IEncryptionService encryptionService, IOptions<AppSettings> appSettings) {
            _encryptionService = encryptionService;
            _appSettings = appSettings.Value;
            baseHttp = new BaseHttp(_appSettings.CommunicationURL, token);
        }

        public async Task<ResultModel<CommunicationBatchResponse>> CreateBatch(string token, string deviceIdentifier, CommunicationBatchRequest request)
        {
            Log.Info("CommunicationAPI.CreateBatch start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;

            string endpoint = _appSettings.CommunicationCreateBatchEndpoint;
            ResultModel<CommunicationBatchResponse> result = await baseHttp.Post<CommunicationBatchResponse>(endpoint, request, queries);

            Log.Info("CommunicationAPI.CreateBatch end");
            return result;
        }

        public async Task<ResultModel<bool>> AddColumns(string token, string deviceIdentifier, int batchId, List<string> columns)
        {
            Log.Info("CommunicationAPI.AddColumns start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;

            string endpoint = _appSettings.CommunicationAddColumnsEndpoint.Replace("{batchId}", batchId.ToString());
            ResultModel<bool> result = await baseHttp.Post<bool>(endpoint, columns, queries);

            Log.Info("CommunicationAPI.AddColumns end");
            return result;
        }

        public async Task<ResultModel<bool>> AddRows(string token, string deviceIdentifier, int batchId, List<Dictionary<string, string>> rows)
        {
            Log.Info("CommunicationAPI.AddRows start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;

            string endpoint = _appSettings.CommunicationAddRowsEndpoint.Replace("{batchId}", batchId.ToString());
            ResultModel<bool> result = await baseHttp.Post<bool>(endpoint, rows, queries);

            Log.Info("CommunicationAPI.AddRows end");
            return result;
        }

        public async Task<ResultModel<bool>> UpdateBatchDetails(string token, string deviceIdentifier, int batchId, CommunicationBatchUpdateDto dto)
        {
            Log.Info("CommunicationAPI.UpdateBatchDetails start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;

            string endpoint = _appSettings.CommunicationUpdateBatchDetailsEndpoint.Replace("{batchId}", batchId.ToString());
            ResultModel<bool> result = await baseHttp.Put<bool>(endpoint, dto, queries);

            Log.Info("CommunicationAPI.UpdateBatchDetails end");
            return result;
        }

        public async Task<ResultModel<bool>> GenerateMessages(string token, string deviceIdentifier, int batchId)
        {
            Log.Info("CommunicationAPI.GenerateMessages start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;

            string endpoint = _appSettings.CommunicationGenerateMessagesEndpoint.Replace("{batchId}", batchId.ToString());
            ResultModel<bool> result = await baseHttp.Get<bool>(endpoint, queries);

            Log.Info("CommunicationAPI.GenerateMessages end");
            return result;
        }

        public async Task<ResultModel<ObjectList<CommunicationBatchResponse>>> Get(string token, string deviceIdentifier, DateTime? fromDate, DateTime? toDate, int pageCount, int currentPage)
        {
            Log.Info("CommunicationAPI.Get start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;
            queries[$"{pageCount}"] = pageCount.ToString();
            queries[$"{currentPage}"] = currentPage.ToString();

            string endpoint = _appSettings.CommunicationGetEndpoint;
            ResultModel<ObjectList<CommunicationBatchResponse>> result = await baseHttp.Get<ObjectList<CommunicationBatchResponse>>(endpoint, queries);

            Log.Info("CommunicationAPI.Get end");
            return result;
        }

        public async Task<ResultModel<ObjectList<CommunicationBatchFileRowResponse>>> GetRows(string token, string deviceIdentifier, int batchId, int pageCount, int currentPage)
        {
            Log.Info("CommunicationAPI.GetRows start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;
            queries[$"{pageCount}"] = pageCount.ToString();
            queries[$"{currentPage}"] = currentPage.ToString();

            string endpoint = _appSettings.CommunicationGetRowsEndpoint.Replace("{batchId}", batchId.ToString());
            ResultModel<ObjectList<CommunicationBatchFileRowResponse>> result = await baseHttp.Get<ObjectList<CommunicationBatchFileRowResponse>>(endpoint, queries);

            Log.Info("CommunicationAPI.GetRows end");
            return result;
        }

        public async Task<ResultModel<ObjectList<CommunicationMessageResponse>>> GetMessages(string token, string deviceIdentifier, int batchId, int pageCount, int currentPage)
        {
            Log.Info("CommunicationAPI.GetMessages start");
            if (token.IsNullOrEmpty()) await generateToken();

            Dictionary<string, string> queries = new Dictionary<string, string>();
            queries[$"{token}"] = token;
            queries[$"{deviceIdentifier}"] = deviceIdentifier;
            queries[$"{pageCount}"] = pageCount.ToString();
            queries[$"{currentPage}"] = currentPage.ToString();

            string endpoint = _appSettings.CommunicationGetMessagesEndpoint.Replace("{batchId}", batchId.ToString());
            ResultModel<ObjectList<CommunicationMessageResponse>> result = await baseHttp.Get<ObjectList<CommunicationMessageResponse>>(endpoint, queries);

            Log.Info("CommunicationAPI.GetMessages end");
            return result;
        }

        private async Task generateToken(bool retry = true)
        {
            Log.Info("CommunicationAPI.generateToken start");
            if (publicKey.IsNullOrEmpty()) await generatePublicKey();

            if(!publicKey.IsNullOrEmpty())
            {
                AppLogin appLogin = new AppLogin();
                appLogin.Name = _appSettings.CommunicationAppName;
                appLogin.Password = _encryptionService.Encrypt(_appSettings.CommunicationAppPassword, publicKey);
                appLogin.PublicKey = publicKey;
                ResultModel<string> result = await baseHttp.Post<string>("authenticate", appLogin);
                if (!result.Error)
                {
                    token = result.Data;
                    baseHttp.SetToken(token);
                    Log.Info($"Generated AppToken: {token}");
                }
                else
                {
                    if (retry) await generateToken(retry: false);
                }
            }

            Log.Info("CommunicationAPI.generateToken end");
        }

        private async Task generatePublicKey(bool retry = true)
        {
            Log.Info("CommunicationAPI.generatePublicKey start:");
            ResultModel<string> result = await baseHttp.Get<string>("authenticate/publicKey");
            if (!result.Error)
            {
                publicKey = result.Data;
                Log.Info($"Generated Public Key: {publicKey}");
            }
            else
            {
                if (retry) await generatePublicKey(retry: false);
            }
            Log.Info("CommunicationAPI.generatePublicKey end");
        }

    }
}
