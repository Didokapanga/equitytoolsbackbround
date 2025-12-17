using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using EquityToolsBackground.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text.Encodings.Web;
using System.Web;

namespace EquityToolsBackground.API
{
    public interface IFTPAPI
    {
        Task<ResultModel<List<FTPFile>>> GetAFB120List(List<DateOnly> dates);

        Task<ResultModel<List<FTPFile>>> GetEFTList(List<DateOnly> dates);
    }

    public class FTPAPI : IFTPAPI
    {
        private readonly IEncryptionService _encryptionService;
        private readonly AppSettings _appSettings;

        string token = "";
        string publicKey = "";
        BaseHttp baseHttp;


        public FTPAPI(IEncryptionService encryptionService, IOptions<AppSettings> appSettings) {
            _encryptionService = encryptionService;
            _appSettings = appSettings.Value;
            baseHttp = new BaseHttp(_appSettings.FTPURL, token);
        }

        public async Task<ResultModel<List<FTPFile>>> GetAFB120List(List<DateOnly> dates)
        {
            Log.Info("FTPAPI.GetAFB120List start");
            if (token.IsNullOrEmpty()) await generateToken();
            
            string endpoint = _appSettings.GetAFB120List;
            string datesString = string.Join(";", dates.Select(x => x.ToString("yyyy-MM-dd")));
            string queries = $"dates={HttpUtility.UrlEncode(datesString)}";

            if (!queries!.IsNullOrEmpty()) endpoint = endpoint + "?" + queries;
            //Log.Info($"FTPAPI.GetAFB120List : endpoint: {endpoint}");

            TimeSpan timeout = new TimeSpan(0, 0, _appSettings.AFB120TimeoutInSecond);
            ResultModel<List<FTPFile>> result = await baseHttp.Get<List<FTPFile>>(endpoint, timeout: timeout);

            Log.Info("FTPAPI.GetAFB120List end");
            return result;
        }

        public async Task<ResultModel<List<FTPFile>>> GetEFTList(List<DateOnly> dates)
        {
            Log.Info("FTPAPI.GetEFTList start");
            if (token.IsNullOrEmpty()) await generateToken();

            string endpoint = _appSettings.GetEFTList;
            string datesString = string.Join(";", dates.Select(x => x.ToString("yyyy-MM-dd")));
            string queries = $"dates={HttpUtility.UrlEncode(datesString)}";

            if (!queries!.IsNullOrEmpty()) endpoint = endpoint + "?" + queries;
            //Log.Info($"FTPAPI.GetEFTList : endpoint: {endpoint}");

            ResultModel<List<FTPFile>> result = await baseHttp.Get<List<FTPFile>>(endpoint);

            Log.Info("FTPAPI.GetEFTList end");
            return result;
        }

        private async Task generateToken(bool retry = true)
        {
            Log.Info("FTPAPI.generateToken start");
            if (publicKey.IsNullOrEmpty()) await generatePublicKey();

            AppLogin appLogin = new AppLogin();
            appLogin.Name = _appSettings.FTPAppName;
            appLogin.Password = _encryptionService.Encrypt(_appSettings.FTPAppPassword, publicKey);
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
            Log.Info("FTPAPI.generateToken end");
        }

        private async Task generatePublicKey(bool retry = true)
        {
            Log.Info("FTPAPI.generatePublicKey start");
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
            Log.Info("FTPAPI.generatePublicKey end");
        }
    }
}
