using EquityToolsBackground.Models;
using Microsoft.Extensions.Options;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace EquityToolsBackground.Services
{
    public interface IATSServerService
    {
        public Task<string?> CreateFile(string fileName, string content);

        public List<string> GetFiles();

        public void DeleteFile(string fileName);

        public bool ExistFile();

    }

    public class ATSServerService : IATSServerService
    {
        private readonly AppSettings _appSettings;
        private readonly string _sharedFolderPath;
        private readonly string _domain;
        private readonly string _username;
        private readonly string _password;

        public ATSServerService(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
            _sharedFolderPath = _appSettings.ATSServerPath;
            _domain = _appSettings.ATSServerPathDomain;
            _username = _appSettings.ATSServerPathUsername;
            _password = _appSettings.ATSServerPathPassword;
        }

        public async Task<string?> CreateFile(string fileName, string content)
        {
            try
            {
                // Exemple : \\192.168.1.50\SharedFolder\folder\myfile.txt
                var remoteFilePath = Path.Combine(_sharedFolderPath, fileName);

                // Crée le fichier à distance
                using (var streamWriter = new StreamWriter(remoteFilePath, append: false))
                {
                    await streamWriter.WriteAsync(content);
                }

                return null;
            }
            catch (IOException ioEx)
            {
                return $"IO Error: {ioEx.Message}";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public List<string> GetFiles()
        {
            List<string> files = new List<string>();

            using (new ATSServerServiceNetworkConnection(_sharedFolderPath, new System.Net.NetworkCredential(_username, _password, _domain)))
            {
                if (Directory.Exists(_sharedFolderPath))
                {
                    string[] fileEntries = Directory.GetFiles(_sharedFolderPath);
                    files.AddRange(fileEntries);
                }
                else
                {
                    throw new DirectoryNotFoundException($"Le dossier '{_sharedFolderPath}' n'existe pas.");
                }
            }

            return files;
        }

        public void DeleteFile(string fileName)
        {
            string filePath = _sharedFolderPath;
            using (new ATSServerServiceNetworkConnection(Path.GetDirectoryName(filePath), new System.Net.NetworkCredential(_username, _password, _domain)))
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                else
                {
                    throw new FileNotFoundException($"Le fichier '{filePath}' n'existe pas.");
                }
            }
        }
        
        public bool ExistFile()
        {
            string filePath = _sharedFolderPath;
            using (new ATSServerServiceNetworkConnection(Path.GetDirectoryName(filePath), new System.Net.NetworkCredential(_username, _password, _domain)))
            {
                return File.Exists(filePath);
            }
        }

    }

    internal class ATSServerServiceNetworkConnection : IDisposable
    {
        string _networkName;

        public ATSServerServiceNetworkConnection(string networkName, System.Net.NetworkCredential credentials)
        {
            _networkName = networkName;

            var netResource = new NetResource
            {
                Scope = ResourceScope.GlobalNetwork,
                ResourceType = ResourceType.Disk,
                DisplayType = ResourceDisplaytype.Share,
                RemoteName = networkName
            };

            var result = WNetAddConnection2(
                netResource,
                credentials.Password,
                $"{credentials.Domain}\\{credentials.UserName}",
                0);

            if (result != 0)
            {
                throw new Win32Exception(result, "Erreur lors de la connexion au chemin réseau");
            }
        }

        ~ATSServerServiceNetworkConnection()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            WNetCancelConnection2(_networkName, 0, true);
        }

        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(NetResource netResource,
            string password, string username, int flags);

        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(string name, int flags, bool force);

        [StructLayout(LayoutKind.Sequential)]
        public class NetResource
        {
            public ResourceScope Scope;
            public ResourceType ResourceType;
            public ResourceDisplaytype DisplayType;
            public int Usage;
            public string LocalName;
            public string RemoteName;
            public string Comment;
            public string Provider;
        }

        public enum ResourceScope : int
        {
            Connected = 1,
            GlobalNetwork,
            Remembered,
            Recent,
            Context
        };

        public enum ResourceType : int
        {
            Any = 0,
            Disk = 1,
            Print = 2,
        }

        public enum ResourceDisplaytype : int
        {
            Generic = 0x0,
            Domain = 0x01,
            Server = 0x02,
            Share = 0x03,
            File = 0x04,
            Group = 0x05,
            Network = 0x06,
            Root = 0x07,
            Shareadmin = 0x08,
            Directory = 0x09,
            Tree = 0x0a,
            Ndscontainer = 0x0b
        }
    }

}
