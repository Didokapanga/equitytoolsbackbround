namespace EquityToolsBackground
{
    public enum Period
    {
        Day,
        Week,
        Month,
        Year,
        DayToNow,
        WeekToToday,
        MonthToToday,
        YearToThisMonth,
    }

    public enum NotificationUpdateType
    {
        Title,
        Text,
        To,
        Copy,
        Status,
        NotificationTempate
    }

    public enum NotificationDetailUpdateType
    {
        Status,
        Notification,
        NotificationTemplateContact
    }

    public enum NotificationStatus
    {
        Created,
        Completed,
        Ongoing,
        Error,
        Started,
        Sent,
        Delivered,
        ClickToAdd
    }

    public enum NotificationType
    {
        Email,
        Sms
    }

    public enum ContactUpdateType
    {
        Names,
        Email,
        PhoneNumber,
        User
    }

    public enum NotificationTempateUpdateType
    {
        Name,
        Code,
        EmailTemplate,
        EmailSubject,
        SMSTemplate,
        IsIndividual
    }

    public enum NotificationTemplateContactUpdateType
    {
        Contact,
        NotificationType,
        IsCopy,
        NotificationTempate
    }
    
    public enum DataSyncType
    {
        VodacomBTW
    }
    
    public enum CommunicationBatchStatus
    {
        Created,
        Uploading,
        Uploaded,
        Processed,
        Ongoing,
        Completed,
        Error
    }
    
    public enum CommunicationType
    {
        Email,
        SMS, 
        Both
    }

    public enum CommunicationMessageStatus
    {
        Created,
        Sent,
        Delivered,
        Failed
    }
    
    public enum EFTStatus
    {
        NotHandeled,
        Downloaded,
        SentToChecker,
        ProcessError,
        SentToATSServer,
        ATSSuccessfullConsumed,
        ATSProcessError,
        ManuallyProcessed,
    }

}
