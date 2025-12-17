using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityToolsBackground.Entities
{
    public class VodacomBTWBatch
    {
        [Key]
        public int BatchId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(24)")]
        public VodacomBTWBatchStatus BatchStatus { get; set; } = VodacomBTWBatchStatus.Created;

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string? NotificationEmails { get; set; }

        public string? NotificationEmailCopies { get; set; }

        public bool IsManual { get; set; } = false;

        public DateTime? EndWhen { get; set; }

        [Required]
        public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;

        [Required]
        public int UserId { get; set; }

        public User? User { get; set; }

        public VodacomBTWBatchResponse ToResponse()
        {
            VodacomBTWBatchResponse response = new VodacomBTWBatchResponse();
            response.BatchId = BatchId;
            response.BatchStatus = BatchStatus;
            response.FromDate = FromDate;
            response.ToDate = ToDate;
            response.NotificationEmails = NotificationEmails;
            response.NotificationEmailCopies = NotificationEmailCopies;
            response.CreatedWhen = CreatedWhen;
            return response;
        }

    }
    
    public class VodacomBTWBatchRequest
    {
        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string? NotificationEmailCopies { get; set; }
        
        public string? NotificationEmails { get; set; }

        public VodacomBTWBatch ToEntity()
        {
            VodacomBTWBatch response = new VodacomBTWBatch();
            response.FromDate = FromDate;
            response.ToDate = ToDate;
            response.NotificationEmails = NotificationEmails;
            response.NotificationEmailCopies = NotificationEmailCopies;
            return response;
        }

    }

    public class VodacomBTWBatchResponse
    {
        public int BatchId { get; set; }

        public VodacomBTWBatchStatus BatchStatus { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string? NotificationEmails { get; set; }

        public string? NotificationEmailCopies { get; set; }

        public bool IsManual { get; set; }
        
        public double PercentageRecovered { get; set; }

        public DateTime? EndWhen { get; set; }

        public DateTime CreatedWhen { get; set; }

    }

    public enum VodacomBTWBatchStatus
    {
        Created,
        Ongoing,
        Completed,
        Failed
    }

}
