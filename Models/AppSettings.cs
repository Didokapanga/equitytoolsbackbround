using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EquityToolsBackground.Models
{
    public class AppSettings
    {
        public string JwtSecret { get; set; }
        public List<string> Domains { get; set; }
        public string ExternalProviderURL { get; set; }
        public string ExternalProviderAppName { get; set; }
        public string ExternalProviderAppPassword { get; set; }
        public string OrangeBalanceEndPoint { get; set; }
        public string VodacomBalanceEndPoint { get; set; }
        public string AirtelBalanceEndPoint { get; set; }
        public string AfricellBalanceEndPoint { get; set; }
        public string AfricellTransactionsEndPoint { get; set; }
        public string BrokerIntegrationURL { get; set; }
        public string BrokerIntegrationAppName { get; set; }
        public string BrokerIntegrationAppPassword { get; set; }
        public string AirtimeEndPoint { get; set; }
        public string BankToWalletFromEndPoint { get; set; }
        public string BankToWalletToEndPoint { get; set; }
        public string WithdrawalByCodeEndPoint { get; set; }
        public string UserManagementAppName { get; set; }
        public string UserManagementAppPassword { get; set; }
        public string UserManagementURL { get; set; }
        public string GovernmentSalary { get; set; }
        public string CustomerOnboarding { get; set; }
        public string Card { get; set; }
        public string Branches { get; set; }
        public string Products { get; set; }
        public string CadStatuses { get; set; }
        public string GovSalPaymentStatuses { get; set; }
        public string GovSalCommissionCollected { get; set; }
        public string FTPURL { get; set; }
        public string FTPAppName { get; set; }
        public string FTPAppPassword { get; set; }
        public string GetAFB120List { get; set; }
        public string DomloadAFB120 { get; set; }
        public string AFB120FilesPath { get; set; }
        public string AFB120SplitEmailsChar { get; set; }
        public string GetEFTList { get; set; }
        public string CBSUrl { get; set; } 
        public string GetAccountBalace { get; set; } 
        public bool ATMBalanceJobRunning { get; set; } 
        public int ATMRunningJobIntervalMinute { get; set; }
        public int LoginValiditySec { get; set; }
        public int AppLoginValiditySec { get; set; }
        public string ReconciliattionWBCEndPoint { get; set; }
        public string GetATMCodeGeneration { get; set; }
        public string GetATMCodeValidationH2H { get; set; }
        public string GetATMCodeValidationEB { get; set; }
        public string GetVodacomBTW { get; set; }
        public string AfricellTransactionsNewEndPoint { get; set; }
        public int AFB120TimeoutInSecond { get; set; }
        public int AFB120DaysBlockSize { get; set; }
        public string CommunicationURL { get; set; }
        public string CommunicationAppName { get; set; }
        public string CommunicationAppPassword { get; set; }
        public string CommunicationCreateBatchEndpoint { get; set; }
        public string CommunicationAddColumnsEndpoint { get; set; }
        public string CommunicationAddRowsEndpoint { get; set; }
        public string CommunicationUpdateBatchDetailsEndpoint { get; set; }
        public string CommunicationGenerateMessagesEndpoint { get; set; }
        public string CommunicationGetEndpoint { get; set; }
        public string CommunicationGetRowsEndpoint { get; set; }
        public string CommunicationGetMessagesEndpoint { get; set; }
        public string ATSServerPath { get; set; }
        public string ATSServerPathUsername { get; set; }
        public string ATSServerPathPassword { get; set; }
        public string ATSServerPathDomain { get; set; }

    }

    public class EmailConfiguration
    {
        public string From { get; set; }
        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class Message
    {
        public List<MailboxAddress> To { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public Message(IEnumerable<string> to, string subject, string content)
        {
            To = new List<MailboxAddress>();
            To.AddRange(to.Select(x => new MailboxAddress(name: x, address: x)));
            Subject = subject;
            Content = content;
        }
    }
}
