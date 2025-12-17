using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityToolsBackground.Entities
{
    public class AFB120Statement
    {
        [Key]
        public int StatementId { get; set; }

        public int? CustomerId { get; set; }
        
        public AFB120Customer? Customer { get; set; }
        
        [Required]
        public int BatchId { get; set; }
        
        public AFB120Batch Batch { get; set; }

        public string? Comment { get; set; }

        [Required]
        public string Content { get; set; }
        
        [Required]
        public string FileName { get; set; }
        
        [Required]
        public DateTime LastModifiedDate { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(24)")]
        public EmailSentStatus EmailSentStatus { get; set; }

        [Required]
        public DateTime StatementDate { get; set; }

        public DateTime? SentWhen { get; set; }

        [Required]
        public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;

        public IEnumerable<AFB120StatementDetail> Details { get; set; }

        public AFB120StatementResponse ToResponse()
        {
            AFB120StatementResponse response = new AFB120StatementResponse();
            response.StatementId = StatementId;
            response.Comment = Comment;
            response.LastModifiedDate = LastModifiedDate;
            response.EmailSentStatus = EmailSentStatus;
            response.StatementDate = DateOnly.FromDateTime(StatementDate);
            response.SentWhen = SentWhen;
            response.CreatedWhen = CreatedWhen;
            response.FileName = FileName;
            response.CustomerId = CustomerId;
            //response.Scopes = Statements?.Select(x => x.Scope.ToResponse())?.ToList() ?? new List<ScopeResponse>();
            return response;
        }

        public AFB120Statement Clone()
        {
            var serialized = JsonConvert.SerializeObject(this);
            return JsonConvert.DeserializeObject<AFB120Statement>(serialized);
        }
    }

    public class AFB120StatementResponse
    {
        public int StatementId { get; set; }
        
        public int? CustomerId { get; set; }

        public string? Comment { get; set; }

        public string FileName { get; set; }

        public DateTime? LastModifiedDate { get; set; }

        public EmailSentStatus? EmailSentStatus { get; set; }

        public DateOnly? StatementDate { get; set; }

        public DateTime? SentWhen { get; set; }

        public DateTime CreatedWhen { get; set; }
    }

    public enum EmailSentStatus
    {
        Created,
        NoCustomer,
        Sent,
        Delivered,
        Sending,
        Error,
        Resent,
        CustomerUpdated,
        EmptyContent
    }
}
