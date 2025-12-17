namespace EquityToolsBackground.Entities
{
    public class EFTResponse
    {
        public int? EFTFileId { get; set; }
        public string? FileName { get; set; }
        public DateTime EFTDate { get; set; }
        public EFTHeader Header { get; set; }
        public List<EFTTransaction> Transactions { get; set; }
    }
}
