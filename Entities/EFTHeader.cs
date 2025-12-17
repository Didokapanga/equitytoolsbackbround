using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace EquityToolsBackground.Entities
{
    public class EFTHeader
    {
        [Key]
        public int EFTHeaderId { get; set; }

        public string? MsgId { get; set; }

        public DateTime? CreDtTm { get; set; }

        public int? NbOfTxs { get; set; }

        public string? TtlIntrBkSttlmAmt_Ccy { get; set; }

        public double? TtlIntrBkSttlmAmt_Text { get; set; }

        public DateTime? IntrBkSttlmDt { get; set; }

        public string? SttlmInf_SttlmMtd { get; set; }

        public string? SttlmInf_ClrSys_Prtry { get; set; }

        public string? InstgAgt_FinInstnId_BIC { get; set; }

        [Required]
        public int EFTFileId { get; set; }

        public EFTFile? EFTFile { get; set; }

        public EFTHeader Clone()
        {
            return (EFTHeader)MemberwiseClone();
        }
    }

}
