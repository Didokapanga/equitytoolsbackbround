using EquityToolsBackground.Entities;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using EquityToolsBackground.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EquityToolsBackground.API
{
    public interface IBrokerIntegrationAPI
    {
        Task<ResultModel<List<VodacomBTW>>> GetVodacomBTW(DateTime? fromDate, DateTime? toDate, int? lastId = null);

    }

    public class BrokerIntegrationAPI : IBrokerIntegrationAPI
    {
        private readonly IEncryptionService _encryptionService;
        private readonly AppSettings _appSettings;
        //string baseUrl = "https://localhost:7162/api";
        string token = "";
        string publicKey = "";
        BaseHttp baseHttp;


        public BrokerIntegrationAPI(IEncryptionService encryptionService, IOptions<AppSettings> appSettings) {
            _encryptionService = encryptionService;
            _appSettings = appSettings.Value;
            baseHttp = new BaseHttp(_appSettings.BrokerIntegrationURL, token);
        }
        
        public async Task<ResultModel<List<VodacomBTW>>> GetVodacomBTW(DateTime? fromDate, DateTime? toDate, int? lastId = null)
        {
            Log.Info("BrokerIntegrationAPI.GetVodacomBTW start");
            if (token.IsNullOrEmpty()) await generateToken();

            string endpoint = _appSettings.GetVodacomBTW;
            string queries = "";
            if (lastId != null) queries = $"{queries}lastId={lastId}&";
            queries = $"{queries}fromDate={fromDate?.ToString("yyyy-MM-dd")}&";
            queries = $"{queries}toDate={toDate?.ToString("yyyy-MM-dd")}";

            if (!queries!.IsNullOrEmpty()) endpoint = endpoint + "?" + queries;
            Log.Info($"BrokerIntegrationAPI.GetVodacomBTW : endpoint: {endpoint}");

            TimeSpan timeout = new TimeSpan(0, 30, 0);
            ResultModel<List<VodacomBTW>> result = await baseHttp.Get<List<VodacomBTW>>(endpoint);

            Log.Info("BrokerIntegrationAPI.GetVodacomBTW end");
            return result;
        }

        private async Task generateToken(bool retry = true)
        {
            Log.Info("BrokerIntegrationAPI.generateToken start");
            if (publicKey.IsNullOrEmpty()) await generatePublicKey();

            AppLogin appLogin = new AppLogin();
            appLogin.Name = _appSettings.BrokerIntegrationAppName;
            appLogin.Password = _encryptionService.Encrypt(_appSettings.BrokerIntegrationAppPassword, publicKey);
            appLogin.PublicKey = publicKey;
            ResultModel<string> result = await baseHttp.Post<string>("authenticate", appLogin);
            if(!result.Error)
            {
                token = result.Data;
                baseHttp.SetToken(token);
                Log.Info($"Generated AppToken: {token}");
            } 
            else
            {
                if(retry) await generateToken(false);
            }
            Log.Info("BrokerIntegrationAPI.generateToken end");
        }

        private async Task generatePublicKey(bool retry = true)
        {
            Log.Info("BrokerIntegrationAPI.generatePublicKey start");
            ResultModel<string> result = await baseHttp.Get<string>("authenticate/publicKey");
            if (!result.Error)
            {
                publicKey = result.Data;
                Log.Info($"Generated Public Key: {publicKey}");
            }
            else
            {
                if (retry) await generatePublicKey(false);
            }
            Log.Info("BrokerIntegrationAPI.generatePublicKey end");
        }
    }
}
