using Model.DTOs;
using Web.Models;

namespace Web.Mapping
{
    public static class PersonMapper
    {
        public static PersonDto ToDto(PersonModel model)
        {
            return new PersonDto
            {
                Id = model.Id,
                Jmeno = model.Jmeno,
                Prijmeni = model.Prijmeni,
                Pohlavi = model.Pohlavi,
                DatumNarozeni = new DateOnly(
                    model.Rok.Value,
                    model.Mesic.Value,
                    model.Den.Value),
                CisloOP = model.CisloOP,

                Adresa = model.Adresa == null ? null : new AddressDto
                {
                    Ulice = model.Adresa.Ulice,
                    Mesto = model.Adresa.Mesto,
                    PSC = model.Adresa.PSC,
                    Zeme = model.Adresa.Zeme,
                    Latitude = model.Adresa.Latitude,
                    Longitude = model.Adresa.Longitude,
                    Nazev = model.Adresa.Nazev,
                    Adresa = model.Adresa.Adresa
                }
            };
        }


        public static PersonModel ToModel(PersonDto dto)
        {
            if (dto == null)
                return null;

            return new PersonModel
            {
                Id = dto.Id,
                Jmeno = dto.Jmeno,
                Prijmeni = dto.Prijmeni,
                Pohlavi = dto.Pohlavi,
                DatumNarozeni = dto.DatumNarozeni,
                Vek = dto.DatumNarozeni.HasValue
                    ? DateTime.Today.Year - dto.DatumNarozeni.Value.Year
                    : null,
                CisloOP = dto.CisloOP,

                Den = dto.DatumNarozeni?.Day,
                Mesic = dto.DatumNarozeni?.Month,
                Rok = dto.DatumNarozeni?.Year,

                Adresa = dto.Adresa == null ? null : new AddressModel
                {
                    Ulice = dto.Adresa.Ulice,
                    Mesto = dto.Adresa.Mesto,
                    PSC = dto.Adresa.PSC,
                    Zeme = dto.Adresa.Zeme,
                    Latitude = dto.Adresa.Latitude,
                    Longitude = dto.Adresa.Longitude,
                    Nazev = dto.Adresa.Nazev,
                    Adresa = dto.Adresa.Adresa
                }
            };
        }
    }

}