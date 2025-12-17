namespace EquityToolsBackground.Models
{
    public class BalanceInqueryResponse
    {
        public string? RequestCode { get; set; }
        public string? CustomerID { get; set; }
        public string? CustomerName { get; set; }
        public string? AccountID { get; set; }
        public string? Acid { get; set; }
        public string? BranchCode { get; set; }
        public string? SchemeType { get; set; }
        public string? AccountName { get; set; }
        public string? Currency { get; set; }
        public string? AccountStatus { get; set; }
        public double? ClearBalance { get; set; }
        public double? UnclearBalance { get; set; }
    }
}
