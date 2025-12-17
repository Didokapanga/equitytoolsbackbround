
using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class EFTFile
    {
        [Key]
        public int EFTFileId { get; set; }

        public string? FileName { get; set; }

        public long? Size { get; set; }

        public string? Content { get; set; }

        [Required]
        public EFTStatus Status { get; set; } = EFTStatus.NotHandeled;

        [Required]
        public DateTime EFTDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public IEnumerable<EFTHeader> Headers { get; set; }

        public IEnumerable<EFTTransaction> Transactions { get; set; }
        
        public IEnumerable<EFTStatusChange> StatusChanges { get; set; }

        public EFTFileResponse ToResponse()
        {
            return new EFTFileResponse() { 
                EFTFileId = EFTFileId, 
                EFTDate = EFTDate, 
                FileName = FileName, 
                CreatedDate = CreatedDate, 
                Status = Status,
                Headers = Headers,
                Transactions = Transactions
            };
        }
    }

    public class EFTFileResponse
    {
        [Key]
        public int EFTFileId { get; set; }

        public string? FileName { get; set; }

        [Required]
        public EFTStatus Status { get; set; }

        [Required]
        public DateTime EFTDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public IEnumerable<EFTHeader> Headers { get; set; }

        public IEnumerable<EFTTransaction> Transactions { get; set; }

    }

}
