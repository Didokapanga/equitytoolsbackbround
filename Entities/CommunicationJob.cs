using System.ComponentModel.DataAnnotations.Schema;

namespace EquityToolsBackground.Entities
{
    public class CommunicationJob
    {
        public int CommunicationJobId { get; set; }
        public int CommunicationBatchId { get; set; }
        public CommunicationBatch CommunicationBatch { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public CommunicationBatchStatus Status { get; set; } // "Running", "Completed", "Failed"
        public int ProcessedCount { get; set; }
        public DateTime ExecutionDate { get; set; }
        public string ErrorMessage { get; set; }
    }
}
