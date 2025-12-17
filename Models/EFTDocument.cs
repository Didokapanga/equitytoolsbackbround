using System.Xml.Serialization;

namespace EquityToolsBackground.Models
{
    [XmlRoot("Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.02")]
    public class Document
    {
        [XmlElement("FIToFICstmrCdtTrf")]
        public FIToFICstmrCdtTrf FIToFICstmrCdtTrf { get; set; }
    }

    public class FIToFICstmrCdtTrf
    {
        [XmlElement("GrpHdr")]
        public GrpHdr GrpHdr { get; set; }

        [XmlElement("CdtTrfTxInf")]
        public List<CdtTrfTxInf> CdtTrfTxInf { get; set; }
    }

    public class GrpHdr
    {
        [XmlElement("MsgId")]
        public string MsgId { get; set; }

        [XmlElement("CreDtTm")]
        public DateTime CreDtTm { get; set; }

        [XmlElement("NbOfTxs")]
        public string NbOfTxs { get; set; }

        [XmlElement("CtrlSum")]
        public decimal CtrlSum { get; set; }

        [XmlElement("IntrBkSttlmDt")]
        public string IntrBkSttlmDt { get; set; }

        [XmlElement("TtlIntrBkSttlmAmt")]
        public TtlIntrBkSttlmAmt TtlIntrBkSttlmAmt { get; set; }

        [XmlElement("SttlmInf")]
        public SttlmInf SttlmInf { get; set; }

        [XmlElement("InstgAgt")]
        public InstgAgt InstgAgt { get; set; }

        [XmlElement("InstdAgt")]
        public InstdAgt InstdAgt { get; set; }
    }

    public class TtlIntrBkSttlmAmt
    {
        [XmlAttribute("Ccy")]
        public string Ccy { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    public class SttlmInf
    {
        [XmlElement("SttlmMtd")]
        public string SttlmMtd { get; set; }

        [XmlElement("ClrSys")]
        public ClrSys ClrSys { get; set; }
    }

    public class ClrSys
    {
        [XmlElement("Prtry")]
        public string Prtry { get; set; }
    }

    public class InstgAgt
    {
        [XmlElement("FinInstnId")]
        public FinInstnId FinInstnId { get; set; }
    }

    public class InstdAgt
    {
        [XmlElement("FinInstnId")]
        public FinInstnId FinInstnId { get; set; }
    }

    public class FinInstnId
    {
        [XmlElement("BICFI")]
        public string BICFI { get; set; }

        [XmlElement("BIC")]
        public string BIC { get; set; } // ✅ Ajouté pour FIToFICstmrCdtTrf.GrpHdr.InstgAgt et CdtrAgt

        [XmlElement("Nm")]
        public string Nm { get; set; }
    }

    public class CdtTrfTxInf
    {
        [XmlElement("PmtId")]
        public PmtId PmtId { get; set; }

        [XmlElement("PmtTpInf")]
        public PmtTpInf PmtTpInf { get; set; }

        [XmlElement("IntrBkSttlmAmt")]
        public IntrBkSttlmAmt IntrBkSttlmAmt { get; set; }

        [XmlElement("ChrgBr")]
        public string ChrgBr { get; set; }

        [XmlElement("Dbtr")]
        public Dbtr Dbtr { get; set; }

        [XmlElement("DbtrAcct")]
        public DbtrAcct DbtrAcct { get; set; }

        [XmlElement("DbtrAgt")]
        public DbtrAgt DbtrAgt { get; set; } // ✅ Correction de l'erreur

        [XmlElement("CdtrAgt")]
        public CdtrAgt CdtrAgt { get; set; } // ✅ Correction de l'erreur

        [XmlElement("Cdtr")]
        public Cdtr Cdtr { get; set; }

        [XmlElement("CdtrAcct")]
        public CdtrAcct CdtrAcct { get; set; }

        [XmlElement("Purp")]
        public Purp Purp { get; set; }

        [XmlElement("RmtInf")]
        public RmtInf RmtInf { get; set; }
    }

    public class PmtId
    {
        [XmlElement("InstrId")]
        public string InstrId { get; set; }

        [XmlElement("EndToEndId")]
        public string EndToEndId { get; set; }

        [XmlElement("TxId")]
        public string TxId { get; set; }
    }

    public class PmtTpInf
    {
        [XmlElement("SvcLvl")]
        public SvcLvl SvcLvl { get; set; }

        [XmlElement("LclInstrm")]
        public LclInstrm LclInstrm { get; set; }

        [XmlElement("CtgyPurp")]
        public CtgyPurp CtgyPurp { get; set; }
    }

    public class SvcLvl
    {
        [XmlElement("Cd")]
        public string Cd { get; set; }
    }

    public class LclInstrm
    {
        [XmlElement("Prtry")]
        public string Prtry { get; set; }
    }

    public class CtgyPurp
    {
        [XmlElement("Cd")]
        public string Cd { get; set; }
    }

    public class IntrBkSttlmAmt
    {
        [XmlAttribute("Ccy")]
        public string Ccy { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    public class Dbtr
    {
        [XmlElement("Nm")]
        public string Nm { get; set; }

        [XmlElement("Id")]
        public Id Id { get; set; }
    }

    public class DbtrAcct
    {
        [XmlElement("Id")]
        public Id Id { get; set; }
    }

    public class DbtrAgt
    {
        [XmlElement("FinInstnId")]
        public FinInstnId FinInstnId { get; set; } // ✅ Correction de l'erreur
    }

    public class CdtrAgt
    {
        [XmlElement("FinInstnId")]
        public FinInstnId FinInstnId { get; set; } // ✅ Ajouté le BIC
    }

    public class Cdtr
    {
        [XmlElement("Nm")]
        public string Nm { get; set; }

        [XmlElement("Id")]
        public Id Id { get; set; }
    }

    public class CdtrAcct
    {
        [XmlElement("Id")]
        public Id Id { get; set; }
    }

    public class Id
    {
        [XmlElement("IBAN")]
        public string IBAN { get; set; }

        [XmlElement("OrgId")]
        public OrgId OrgId { get; set; }
    }

    public class OrgId
    {
        [XmlElement("BICOrBEI")]
        public string BICOrBEI { get; set; }
    }

    public class Purp
    {
        [XmlElement("Cd")]
        public string Cd { get; set; }
    }

    public class RmtInf
    {
        [XmlElement("Ustrd")]
        public List<string> Ustrd { get; set; }
    }
}
