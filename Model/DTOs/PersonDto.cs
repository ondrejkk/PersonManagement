using Model.Enums;

namespace Model.DTOs
{
    public class PersonDto
    {
        public int Id { get; set; }
        public string Jmeno { get; set; }
        public string Prijmeni { get; set; }
        public GenderEnum Pohlavi { get; set; }
        public DateOnly? DatumNarozeni { get; set; }
        public string CisloOP { get; set; }
        public AddressDto Adresa { get; set; }
    }
}