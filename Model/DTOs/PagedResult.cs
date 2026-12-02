namespace Model.DTOs
{
    public class PagedResult<T>
    {
        public int TotalCount { get; set; }
        public int FilteredCount { get; set; }
        public List<T> Items { get; set; } = new();
    }
}