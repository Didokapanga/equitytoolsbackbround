
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityToolsBackground.Entities
{
    public class CommunicationBatch
    {
        public int CommunicationBatchId { get; set; }
        public string? Description { get; set; }
        public string? SenderEmail { get; set; }
        public string? SenderPhoneNumber { get; set; }
        public string? Subject { get; set; }
        public string? MessageTemplate { get; set; }
        public string? RecipientFieldName { get; set; }
        public int? RowsCount { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public CommunicationType? CommunicationType { get; set; } // "SMS", "Email", "Both"

        [Column(TypeName = "nvarchar(50)")]
        public CommunicationBatchStatus Status { get; set; } // "Created", "Ongoing", "Completed", "Error"
        public decimal ExecutionPercentage { get; set; } = 0;
        public decimal DeliveryPercentage { get; set; } = 0;
        public string? ErrorMessage { get; set; }
        public bool AttachContentAsDocument { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Foreign key
        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; }

        // Navigation
        public ICollection<CommunicationBatchColumn> Columns { get; set; }
        public ICollection<CommunicationBatchFileRow> FileRows { get; set; }
        public ICollection<CommunicationMessage> Messages { get; set; }

        public CommunicationBatchResponse ToResponse()
        {
            return new CommunicationBatchResponse()
            {
                CommunicationBatchId = CommunicationBatchId, 
                Status = Status, 
                ExecutionPercentage = ExecutionPercentage, 
                DeliveryPercentage = DeliveryPercentage, 
                ErrorMessage = ErrorMessage, 
                AttachContentAsDocument = AttachContentAsDocument, 
                CreatedAt = CreatedAt, 
                StartedAt = StartedAt, 
                CompletedAt = CompletedAt, 
                Subject = Subject, 
                SenderPhoneNumber = SenderPhoneNumber, 
                Description = Description, 
                CommunicationType = CommunicationType, 
                MessageTemplate = MessageTemplate, 
                RecipientFieldName = RecipientFieldName, 
                SenderEmail = SenderEmail,
                RowsCount = RowsCount,
                CreatedByUser = CreatedByUser.ToMiniResponse()
            };
        }

    }

    public class CommunicationBatchRequest
    {
        public string? Description { get; set; }
        public string? SenderEmail { get; set; }
        public string? SenderPhoneNumber { get; set; }
        public string? Subject { get; set; }
        public string? MessageTemplate { get; set; }
        public string? RecipientFieldName { get; set; }
        public CommunicationType? CommunicationType { get; set; } 
        public CommunicationBatchStatus Status { get; set; } 
        public bool AttachContentAsDocument { get; set; } = false;
        public int? RowsCount { get; set; }

        public CommunicationBatch ToEntity()
        {
            return new CommunicationBatch() {
                Description = Description, 
                SenderEmail = SenderEmail, 
                SenderPhoneNumber = SenderPhoneNumber, 
                Subject = Subject, 
                MessageTemplate = MessageTemplate, 
                RecipientFieldName = RecipientFieldName, 
                CommunicationType = CommunicationType, 
                Status  = Status, 
                AttachContentAsDocument = AttachContentAsDocument,
                RowsCount = RowsCount, 
            };
        }
    }

    public class CommunicationBatchResponse
    {
        public int CommunicationBatchId { get; set; }
        public string? Description { get; set; }
        public string? SenderEmail { get; set; }
        public string? SenderPhoneNumber { get; set; }
        public string? Subject { get; set; }
        public string? MessageTemplate { get; set; }
        public string? RecipientFieldName { get; set; }
        public CommunicationType? CommunicationType { get; set; }
        public CommunicationBatchStatus Status { get; set; }
        public decimal ExecutionPercentage { get; set; }
        public decimal DeliveryPercentage { get; set; }
        public string? ErrorMessage { get; set; }
        public bool AttachContentAsDocument { get; set; }
        public int? RowsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public UserResponse CreatedByUser { get; set; }

    }

    public class CommunicationBatchUpdateDto
    {
        public CommunicationType? Type { get; set; }
        public string? Description { get; set; }
        public string? Subject { get; set; }
        public string? SenderEmail { get; set; }
        public string? SenderPhoneNumber { get; set; }
        public string? MessageTemplate { get; set; }
        public string? RecipientFieldName { get; set; }
        public bool AttachContentAsDocument { get; set; } = false;
        public int? RowsCount { get; set; }
    }

}
