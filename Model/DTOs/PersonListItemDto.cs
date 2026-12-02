namespace Model.DTOs
{
    public class PersonListItemDto
    {
        public int id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int? age { get; set; }
        public string gender { get; set; }
        public string dateOfBirth { get; set; }
        public string address { get; set; }
        public string? documentId { get; set; }
        public int editId { get; set; }
        public int detailId { get; set; }
    }
}
