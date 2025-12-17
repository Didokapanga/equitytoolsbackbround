using System.ComponentModel.DataAnnotations.Schema;

namespace EquityToolsBackground.Entities
{
    public class CommunicationMessage
    {
        public int CommunicationMessageId { get; set; }
        public int CommunicationBatchId { get; set; }
        public CommunicationBatch CommunicationBatch { get; set; }

        public int CommunicationBatchFileRowId { get; set; }
        public CommunicationBatchFileRow CommunicationBatchFileRow { get; set; }

        public string? Subject { get; set; }

        public string MessageContent { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public CommunicationType Type { get; set; } // "SMS" ou "Email"

        public string? RecipientValue { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public CommunicationMessageStatus Status { get; set; } // "Created", "Sent", "Delivered", "Failed"
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public CommunicationMessageResponse ToResponse()
        {
            return new CommunicationMessageResponse()
            {
                Id = CommunicationMessageId,
                CommunicationBatchFileRowId = CommunicationBatchFileRowId,
                MessageContent = MessageContent,
                CommunicationBatchId = CommunicationBatchId,
                Subject = Subject,
                Type = Type,
                RecipientValue = RecipientValue,
                Status = Status,
                ErrorMessage = ErrorMessage,
                CreatedAt = CreatedAt,
                SentAt = SentAt,
                DeliveredAt = DeliveredAt,
            };
        }
    }
    
    public class CommunicationMessageResponse
    {
        public int Id { get; set; }
        public int CommunicationBatchId { get; set; }

        public int CommunicationBatchFileRowId { get; set; }
        public string? Subject { get; set; }
        public string MessageContent { get; set; }
        public CommunicationType Type { get; set; }
        public string? RecipientValue { get; set; }
        public CommunicationMessageStatus Status { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }

}
