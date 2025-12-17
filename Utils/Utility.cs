using EquityToolsBackground.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using EquityToolsBackground.Logger;
using MimeKit;
using MailKit.Net.Smtp;
using System.Net.Mime;
using EquityToolsBackground.Entities;

namespace EquityToolsBackground.Utils
{
    public class Utility
    { 
        public static async Task<bool> SendEmail(List<string> emails, string subject, string textMessage, EmailConfiguration emailConfig, List<string>? copies = null, Dictionary<string, byte[]>? attachements = null)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(name: emailConfig.From, address: emailConfig.From));
            List<MailboxAddress> addresses = new List<MailboxAddress>();
            foreach (string email in emails)
            {
                addresses.Add(new MailboxAddress(name: email, address: email));
            }
            emailMessage.To.AddRange(addresses);
            if(copies!=null)
            {
                List<MailboxAddress> copiesAddresses = new List<MailboxAddress>();
                foreach (string email in copies)
                {
                    copiesAddresses.Add(new MailboxAddress(name: email, address: email));
                }
                emailMessage.Cc.AddRange(copiesAddresses);
            }
            emailMessage.Subject = subject;
            var builder = new BodyBuilder();
            builder.HtmlBody = textMessage;

            if(attachements != null)
            {
                foreach (KeyValuePair<string, byte[]> fileByte in attachements)
                {
                    builder.Attachments.Add(fileByte.Key, fileByte.Value, MimeKit.ContentType.Parse(MediaTypeNames.Text.Plain));
                }
            }

            emailMessage.Body = builder.ToMessageBody();

            Log.Info($"SmtpServer: {emailConfig.SmtpServer}, Port: {emailConfig.Port}, UserName: {emailConfig.UserName}, Password: {emailConfig.Password}, From: {emailConfig.From}");
            Log.Info($"Send Email To: {string.Join(", ", emails)}");
            Log.Info($"Send Email Copy: {string.Join(", ", copies ?? new List<string>())}");
            Log.Info($"Send Email subject: {subject}");
            Log.Info($"Send Email message: {textMessage}");
            Log.Info($"Send Email Attachments: {string.Join(", ", attachements?.Keys?.Select(x => x.ToString()) ?? new List<string>())}");

            bool sent = false;
            using (var client = new SmtpClient())
            {
                try
                {
                    client.Timeout = 60;
                    client.Connect(emailConfig.SmtpServer, emailConfig.Port, false);
                    //client.AuthenticationMechanisms.Remove("XOAUTH2");
                    //client.Authenticate(emailConfig.UserName, emailConfig.Password);

                    string rep = client.Send(emailMessage);
                    sent = true;
                    Log.Info($"Send Email response: {rep}");
                }
                catch (Exception ex)
                {
                    Log.Error($"Email send error: {ex.Message}");
                }
                finally
                {
                    client.Disconnect(true);
                    client.Dispose();
                }
            }
            return sent;
        }

        public static async Task<bool> SendStatementToCustomer(AFB120Statement statement, string defaultEmailSubject, string defaultEmailContent, string splitChar, EmailConfiguration emailConfig)
        {
            try
            {
                string subject = !(statement.Customer?.EmailSubject.IsNullOrEmpty() ?? true)
                            ? $"{statement.Customer.EmailSubject} {statement.StatementDate.ToString("dd/MM/yyyy")}"
                            : defaultEmailSubject.Replace("{{date}}", statement.StatementDate.ToString("dd/MM/yyyy"));
                string body = defaultEmailContent.Replace("{{date}}", statement.StatementDate.ToString("dd/MM/yyyy"));
                Dictionary<string, byte[]> attachements = new Dictionary<string, byte[]>();
                attachements[statement.FileName] = Encoding.ASCII.GetBytes(statement.Content);

                List<string> emails = statement.Customer.Email.Split(splitChar).ToList();
                List<string>? copies = null;
                if (!statement.Customer.EmailCopy.IsNullOrEmpty())
                {
                    copies = statement.Customer.EmailCopy?.Split(splitChar).ToList();
                }

                bool emailSent = await EquityToolsBackground.Utils.Utility.SendEmail(emails,
                    subject, body, emailConfig, copies, attachements);

                return emailSent;
            }
            catch(Exception ex)
            {
                Log.Error($"Sending statement to customer error: {ex.Message}");
                return false;
            }
        }

        public static string GetPrefixName(string fileName)
        {
            try
            {
                string prefixName = fileName.Substring(0, fileName.Length - 12);
                //Log.Info($"GetPrefixName: prefixName found- from '{fileName}' : {prefixName}");
                return prefixName;
            }
            catch(Exception ex)
            {
                Log.Error($"GetPrefixName: Enable to get prefix name from file name '{fileName}': error: {ex.Message}");
                return "";
            }
        }

        public static List<DateOnly> GetDatesBetween(DateOnly startDate, DateOnly endDate)
        {
            List<DateOnly> dates = new List<DateOnly>();
            for (DateOnly date = startDate; date <= endDate; date = date.AddDays(1))
            {
                dates.Add(date);
            }
            return dates;

        }
        
        public static bool IsCurrentTimeBetween(TimeOnly startTime, TimeOnly endTime)
        {
            TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);

            if (startTime <= endTime)
            {
                // Intervalle normal, par exemple de 08:00 à 17:00
                return now >= startTime && now <= endTime;
            }
            else
            {
                // Intervalle qui passe par minuit, par exemple de 22:00 à 06:00
                return now >= startTime || now <= endTime;
            }
        }

    }
}
