namespace EquityToolsBackground.Models
{
    public class ObjectList<T>
    {
        public int Total { get; set; }

        public List<T> List { get; set; } = new List<T>();

    }

}
