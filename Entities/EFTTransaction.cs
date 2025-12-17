using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class EFTTransaction
    {
        [Key]
        public int EFTTransactionId { get; set; }
        public string? PmtId_InstrId { get; set; }
        public string? PmtId_EndToEndId { get; set; }
        public string? PmtId_TxId { get; set; }
        public string? PmtTpInf_SvcLvl_Cd { get; set; }
        public string? PmtTpInf_LclInstrm_Prtry { get; set; }
        public string? PmtTpInf_CtgyPurp_Cd { get; set; }
        public string? IntrBkSttlmAmt_Ccy { get; set; }
        public double? IntrBkSttlmAmt_Text { get; set; }
        public string? ChrgBr { get; set; }
        public string? Dbtr_Nm { get; set; }
        public string? Dbtr_Id_OrgId_BICOrBEI { get; set; }
        public string? Dbtr_Id_IBAN { get; set; }
        public string? DbtrAcct_Id_OrgId_BICOrBEI { get; set; }
        public string? DbtrAcct_Id_IBAN { get; set; }
        public string? DbtrAgt_FinInstnId_BIC { get; set; }
        public string? CdtrAgt_FinInstnId_BIC { get; set; }
        public string? Cdtr_Nm { get; set; }
        public string? Cdtr_Id_OrgId_BICOrBEI { get; set; }
        public string? Cdtr_Id_IBAN { get; set; }
        public string? CdtrAcct_Id_OrgId_BICOrBEI { get; set; }
        public string? CdtrAcct_Id_IBAN { get; set; }
        public string? Purp_Cd { get; set; }
        public string? RmtInf_Ustrd { get; set; }

        [Required]
        public int EFTFileId { get; set; }

        public EFTFile? EFTFile { get; set; }

        public EFTTransaction Clone()
        {
            return (EFTTransaction)MemberwiseClone();
        }
    }
}
