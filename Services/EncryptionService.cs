using EquityToolsBackground.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace EquityToolsBackground.Services
{
    public interface IEncryptionService
    {
        string InitializeEncryption();
        RSAParameters GetPrivateKey(string PublicKey);
        string Encrypt(string text, string PublicKey);
        string Decrypt(string text, string PublicKey);
        bool Exist(string PublicKey);
        void DeleteEncryptionKey(string key);
    }

    public class EncryptionService : IEncryptionService
    {
        private readonly Dictionary<string, RSAParameters> _encryptionInfos;
        private readonly IOptions<AppSettings> _appSettings;
        public RSAParameters GetPrivateKey(string PublicKey) => _encryptionInfos[PublicKey];

        public EncryptionService(IOptions<AppSettings> appSettings)
        {
            _encryptionInfos = new Dictionary<string, RSAParameters>();
            _appSettings = appSettings;
        }

        public string InitializeEncryption()
        {
            try
            {
                //lets take a new CSP with a new 2048 bit rsa key pair
                var csp = new RSACryptoServiceProvider(1024);
                //how to get the private key
                var privKey = csp.ExportParameters(true);

                //and the public key ...
                var pubKey = csp.ExportParameters(true);
                string pub = Convert.ToBase64String(csp.ExportSubjectPublicKeyInfo());
                _encryptionInfos.Add(pub, privKey);
                return pub;
            }
            catch (Exception ex)
            {
                Logger.Log.Error($"Decrypt error: {ex.Message}");
                return null;
            }
        }

        public string Encrypt(string text, string publicKey)
        {
            try
            {
                var csp = new RSACryptoServiceProvider(1024);

                UTF8Encoding ByteConverter = new UTF8Encoding();

                var bytesCypherText = ByteConverter.GetBytes(text);


                // This probably contains typos somewhere
                var byteArray = Convert.FromBase64String(publicKey);

                // This is valid syntax for C#8+
                using var rsa = RSA.Create();

                // The method you use from the rsa object will vary depending on the encoding of the key
                rsa.ImportSubjectPublicKeyInfo(byteArray, out _);

                var rsaParameters = rsa.ExportParameters(false);


                //we want to decrypt, therefore we need a csp and load our private key
                csp = new RSACryptoServiceProvider(1024);
                csp.ImportParameters(rsaParameters);

                //decrypt and strip pkcs#1.5 padding
                var bytesPlainTextData = csp.Encrypt(bytesCypherText, false);

                //get our original plainText back...
                var plainTextData = Convert.ToBase64String(bytesPlainTextData);
                return plainTextData;
            }
            catch (Exception ex)
            {
                Logger.Log.Error($"Decrypt error: {ex.Message}");
                return null;
            }
        }
        
        public string Decrypt(string text, string PublicKey)
        {
            try
            {
                var csp = new RSACryptoServiceProvider(1024);
                var bytesCypherText = Convert.FromBase64String(text);

                //we want to decrypt, therefore we need a csp and load our private key
                csp = new RSACryptoServiceProvider(1024);
                csp.ImportParameters(_encryptionInfos[PublicKey]);

                //decrypt and strip pkcs#1.5 padding
                var bytesPlainTextData = csp.Decrypt(bytesCypherText, false);

                //get our original plainText back...
                var plainTextData = System.Text.Encoding.UTF8.GetString(bytesPlainTextData);
                return plainTextData;
            }
            catch (Exception ex)
            {
                Logger.Log.Error($"Decrypt error: {ex.Message}");
                return null;
            }
        }
        
        public bool Exist(string PublicKey)
        {
            try
            {
                return _encryptionInfos.TryGetValue(PublicKey, out _);
            }
            catch (Exception ex)
            {
                
            }
            return false;
        }

        public void DeleteEncryptionKey(string PublicKey)
        {
            _encryptionInfos.Remove(PublicKey);
        }
    }


}