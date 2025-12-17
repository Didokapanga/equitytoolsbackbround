namespace EquityToolsBackground.Entities
{
    public class CommunicationBatchColumn
    {
        public int CommunicationBatchColumnId { get; set; }
        public int CommunicationBatchId { get; set; }
        public CommunicationBatch CommunicationBatch { get; set; }

        public string ColumnName { get; set; }
        public bool? IsRecipientField { get; set; }
    }
}
