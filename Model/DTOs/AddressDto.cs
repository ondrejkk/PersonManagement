namespace Model.DTOs
{
    public class AddressDto
    {
        public string Ulice { get; set; }
        public string Mesto { get; set; }
        public string PSC { get; set; }
        public string Zeme { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Nazev { get; set; }
        public string Adresa { get; set; }
    }
}