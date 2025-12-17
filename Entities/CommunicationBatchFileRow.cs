namespace EquityToolsBackground.Entities
{
    public class CommunicationBatchFileRow
    {
        public int CommunicationBatchFileRowId { get; set; }
        public int CommunicationBatchId { get; set; }
        public CommunicationBatch CommunicationBatch { get; set; }

        //public string RowData { get; set; } // JSON string contenant les colonnes et valeurs
        public Dictionary<string, string> RowData { get; set; } = new();

        public string? RecipientValue { get; set; }
        public bool? IsValidRecipient { get; set; }
        public string? ValidationError { get; set; }

        public CommunicationBatchFileRowResponse ToResponse()
        {
            return new CommunicationBatchFileRowResponse()
            {
                CommunicationBatchId = CommunicationBatchId,
                Id = CommunicationBatchFileRowId,
                RowData = RowData,
            };
        }
    }

    public class CommunicationBatchFileRowResponse
    {
        public int Id { get; set; }
        public int CommunicationBatchId { get; set; }
        public Dictionary<string, string> RowData { get; set; } = new();
    }
}
