using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityToolsBackground.Entities
{
    public class AFB120Batch
    {
        [Key]
        public int BatchId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(24)")]
        public AFBBatchStatus BatchStatus { get; set; }

        public string? Comment { get; set; }

        public int? Count { get; set; }

        public int? CountNoCustomerExist { get; set; }

        public int? CountSendingFailed { get; set; }

        public int? CountSentEmail { get; set; }

        public string? AdditionalInfo { get; set; }
        
        public string? Dates { get; set; }

        public bool IsManual { get; set; } = false;

        public DateTime? EndWhen { get; set; }

        [Required]
        public DateTime CreatedWhen { get; set; }

        public IEnumerable<AFB120Statement> Statements { get; set; }

        public AFB120BatchResponse ToResponse()
        {
            AFB120BatchResponse response = new AFB120BatchResponse();
            response.BatchId = BatchId;
            response.BatchStatus = BatchStatus;
            response.Comment = Comment;
            response.Count = Count;
            response.CountNoBatchExist = CountNoCustomerExist;
            response.CountSendingFailed = CountSendingFailed;
            response.CountSentEmail = CountSentEmail;
            response.AdditionalInfo = AdditionalInfo;
            response.Dates = Dates;
            response.EndWhen = EndWhen;
            response.CreatedWhen = CreatedWhen;
            //response.Scopes = Statements?.Select(x => x.Scope.ToResponse())?.ToList() ?? new List<ScopeResponse>();
            return response;
        }

    }

    public class AFB120BatchResponse
    {
        public int BatchId { get; set; }

        public AFBBatchStatus BatchStatus { get; set; }

        public string? Comment { get; set; }

        public int? Count { get; set; }
        public int? CountNoBatchExist { get; set; }
        public int? CountSendingFailed { get; set; }
        public int? CountSentEmail { get; set; }

        public string? AdditionalInfo { get; set; }
        public string? Dates { get; set; }

        public DateTime? EndWhen { get; set; }

        public DateTime CreatedWhen { get; set; }
    }

    public enum AFBBatchStatus
    {
        Running,
        Success,
        NoStatementFound,
        NoMoreDate,
        Failed,
        Error
    }

}
