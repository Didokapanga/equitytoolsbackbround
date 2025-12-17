using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.Net.Mail;

namespace EquityToolsBackground.Services
{
    public interface IProcessNotification
    {
        Task<Entities.Notification> Send(string templateName, NotificationType notificationType = NotificationType.Email, 
            bool isIndividual = false, 
            Dictionary<string, string>? map = null, Dictionary<string, byte[]>? attachements = null);
    }

    public class ProcessNotification : IProcessNotification
    {
        private readonly INotificationService _notificationService;
        private readonly INotificationDetailService _notificationDetailService;
        private readonly INotificationTempateService _notificationTempateService;
        private readonly INotificationTemplateContactService _notificationTemplateContactService;
        private readonly AppSettings _appSettings;
        private readonly EmailConfiguration _emailConfig;

        public ProcessNotification(INotificationTempateService notificationTempateService, INotificationDetailService notificationDetailService, INotificationService notificationService, INotificationTemplateContactService notificationTemplateContactService, IOptions<EmailConfiguration> emailConfig, IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
            _notificationTempateService = notificationTempateService;
            _notificationService = notificationService;
            _notificationDetailService = notificationDetailService;
            _notificationTemplateContactService = notificationTemplateContactService;
            _emailConfig = emailConfig.Value;
        }

        public async Task<Entities.Notification?> Send(string templateName, 
            NotificationType notificationType = NotificationType.Email, bool isIndividual = false, 
            Dictionary<string, string>? map = null, Dictionary<string, byte[]>? attachements = null)
        {
            NotificationTempate? template = await _notificationTempateService.GetByCode(templateName);
            if(template == null) return null;

            string body = notificationType == NotificationType.Email
                ? (template.EmailTemplate ?? "")
                : (template.SMSTemplate ?? "");
            string? subject = template.EmailSubject;

            if (map != null)
            {
                foreach (KeyValuePair<string, string> m in map)
                {
                    subject = subject?.Replace(m.Key, m.Value);
                    body = body.Replace(m.Key, m.Value);
                }
            }

            List<NotificationTemplateContact> contacts = await _notificationTemplateContactService.GetByTemplate(template.NotificationTempateId);
            if(contacts.IsNullOrEmpty()) return null;

            List<string> to = new List<string>();
            List<string> copy = new List<string>();
            foreach (var contact in contacts)
            {
                if (contact.IsCopy)
                {
                    if (!contact.Contact.Email.IsNullOrEmpty()) copy.Add(contact.Contact.Email ?? "");
                }
                else
                {
                    if (notificationType == NotificationType.Email && !contact.Contact.Email.IsNullOrEmpty())
                        to.Add(contact.Contact.Email ?? "");
                    else if (notificationType == NotificationType.Sms && !contact.Contact.Email.IsNullOrEmpty())
                        to.Add(contact.Contact.PhoneNumber ?? "");
                }
            }

            Entities.Notification notification = new Entities.Notification();
            notification.Status = NotificationStatus.Created;
            notification.Text = body;
            notification.NotificationDetails = new List<NotificationDetail>();
            notification.NotificationTemplateId = template.NotificationTempateId;
            notification.Title = subject;
            notification.To = string.Join(",", to);
            notification.Copy = string.Join(",", copy ?? new List<string>());

            Entities.Notification saveNotification = await _notificationService.Create(notification);
            if (saveNotification == null) return null;

            await Process(to, body, notificationType, notification, contacts, copy, subject, 
                attachements, isIndividual);

            return notification;
        }

        private async Task Process(List<string> to, string body, NotificationType type, Entities.Notification notification,
            List<NotificationTemplateContact>? contacts, List<string>? copy = null, string? subject = null, 
            Dictionary<string, byte[]>? attachements = null, bool isIndividual = false)
        {
            if (type == NotificationType.Sms) isIndividual = true;

            if (isIndividual)
            {
                foreach (var item in to)
                {
                    bool sent = await SendText(new List<string> { item }, body, type, subject ?? "",
                        copy, attachements);
                    NotificationDetail detail = new NotificationDetail();
                    detail.Status = NotificationStatus.Created;
                    detail.NotificationTemplateContactId = contacts.Where(x => !x.IsCopy && x.Contact.Email == item).FirstOrDefault()?.ContactId ?? -1;
                    if (sent) detail.Status = NotificationStatus.Sent;
                    else detail.Status = NotificationStatus.Error;
                    detail.NotificationId = notification.NotificationId;

                    await _notificationDetailService.Create(detail);
                }
                notification.Status = NotificationStatus.Completed;
            }
            else
            {
                bool sent = await SendText(to, body, type, subject ?? "", copy, attachements);
                notification.Status = sent ? NotificationStatus.Sent : NotificationStatus.Error;
            }

            await _notificationService.Update(notification);
        }

        private async Task<bool> SendText(List<string> to, string body, NotificationType type, string? subject = null, 
            List<string>? copy = null, Dictionary<string, byte[]>? attachements = null, bool resend = true)
        {
            bool sent = false;
            if (type == NotificationType.Email)
            {
                sent = await Utils.Utility.SendEmail(to, subject ?? "", body, _emailConfig, copy, attachements);
            }
            else
            {
                //todo send sms here
            }
            if (!sent && resend) return await SendText(to, body, type, subject, copy, attachements, false);
            return sent;
        }
    }
}
