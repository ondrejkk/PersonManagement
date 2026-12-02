namespace Model.DTOs
{
    public class PersonSearchCriteria
    {
        public int Start { get; set; }
        public int PageSize { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
        public Dictionary<string, string>? Filters { get; set; }
    }
}