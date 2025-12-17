using EquityToolsBackground.Entities;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using EquityToolsBackground.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EquityToolsBackground.API
{
    public interface ICBSAPI
    {
        Task<ResultModel<BalanceInqueryResponse>> GetAccountBalance(string accountNumber);

    }

    public class CBSAPI : ICBSAPI
    {
        private readonly IEncryptionService _encryptionService;
        private readonly AppSettings _appSettings;
        string token = "";
        string publicKey = "";
        BaseHttp baseHttp;

        public CBSAPI(IEncryptionService encryptionService, IOptions<AppSettings> appSettings) {
            _encryptionService = encryptionService;
            _appSettings = appSettings.Value;
            baseHttp = new BaseHttp(_appSettings.ExternalProviderURL, token);
        }

        public async Task<ResultModel<BalanceInqueryResponse>> GetAccountBalance(string accountNumber)
        {
            Log.Info("CBSAPI.GetAccountBalance start");
            if (token.IsNullOrEmpty()) await generateToken();

            string endpoint = _appSettings.GetAccountBalace.Replace("{{accountId}}", accountNumber);
            ResultModel<BalanceInqueryResponse> result = await baseHttp.GetWithoutResult<BalanceInqueryResponse>(endpoint);

            Log.Info("CBSAPI.GetAccountBalance end");
            return result;
        }
        
        private async Task generateToken(bool retry = true)
        {
            Log.Info("CBSAPI.generateToken start");
            if (publicKey.IsNullOrEmpty()) await generatePublicKey();

            if(!publicKey.IsNullOrEmpty())
            {
                AppLogin appLogin = new AppLogin();
                appLogin.Name = _appSettings.ExternalProviderAppName;
                appLogin.Password = _encryptionService.Encrypt(_appSettings.ExternalProviderAppPassword, publicKey);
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

            Log.Info("CBSAPI.generateToken end");
        }

        private async Task generatePublicKey(bool retry = true)
        {
            Log.Info("CBSAPI.generatePublicKey start:");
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
            Log.Info("CBSAPI.generatePublicKey end");
        }
    }
}
