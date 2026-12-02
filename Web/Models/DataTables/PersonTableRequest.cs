namespace Web.Models.DataTables
{
    public class PersonTableRequest
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }

        public string SortColumnName { get; set; }
        public string SortDir { get; set; }

        public string? ColumnFilters { get; set; }
    }
}