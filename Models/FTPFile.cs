namespace EquityToolsBackground.Models
{
    public class FTPFile
    {
        public  string FileName { get; set; }
        public  long size { get; set; } //KiloByte
        public string Content { get; set; }
        public DateOnly? AFB120Date { get; set; }
        public  DateTime Date { get; set; }
    }
}
