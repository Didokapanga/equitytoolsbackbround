using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class VodacomBTW
    {
        [Key]
        public int VodacomBTWId { get; set; }
        public int? BrokerRef { get; set; }
        public string? BeneficiaryPhoneNumber { get; set; }
        public double? Amount { get; set; }
        public string? Currency { get; set; }
        public string? OmniChannelRef { get; set; }
        public string? MPesaRef { get; set; }
        public int? CallbackLogId { get; set; }
        public int? MPesaLogId { get; set; }
        public int? OmniChannelLogId { get; set; }
        public string? TransactionStatus { get; set; }
        public string? FailureReason { get; set; }
        public DateTime? OmniRequestCreatedAt { get; set; }
        public DateTime? BrokerTransactionCreatedAt { get; set; }
        public DateTime? RequestToMPesaCreatedAt { get; set; }
        public DateTime? CallbackCreatedAt { get; set; }
    }
}
