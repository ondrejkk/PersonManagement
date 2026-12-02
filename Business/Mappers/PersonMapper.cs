using Model.DTOs;
using Model.Entities;
using Model.Helpers;

namespace Business.Mappers
{
    public static class PersonMapper
    {
        // MAPPING DTO TO ENTITY
        public static Person MapToEntity(PersonDto model)
        {
            return new Person
            {
                Id = model.Id,
                FirstName = model.Jmeno,
                LastName = model.Prijmeni,
                Gender = model.Pohlavi,
                DateOfBirth = model.DatumNarozeni,
                DocumentId = model.CisloOP,

                Address = model.Adresa == null ? null : new Address
                {
                    Street = model.Adresa.Ulice,
                    City = model.Adresa.Mesto,
                    PostalCode = model.Adresa.PSC,
                    Country = model.Adresa.Zeme,
                    Latitude = model.Adresa.Latitude,
                    Longitude = model.Adresa.Longitude,
                    RawAddress = model.Adresa.Adresa,
                    LocationName = model.Adresa.Nazev
                }
            };
        }

        // MAPPING ENTITY TO DTO
        public static PersonDto MapToDto(Person person)
        {
            return new PersonDto
            {
                Id = person.Id,
                Jmeno = person.FirstName,
                Prijmeni = person.LastName,
                Pohlavi = person.Gender,
                DatumNarozeni = person.DateOfBirth,
                CisloOP = person.DocumentId,

                Adresa = person.Address == null ? null : new AddressDto
                {
                    Ulice = person.Address.Street,
                    Mesto = person.Address.City,
                    PSC = person.Address.PostalCode,
                    Zeme = person.Address.Country,
                    Latitude = person.Address.Latitude,
                    Longitude = person.Address.Longitude,
                    Nazev = person.Address.LocationName,
                    Adresa = person.Address.RawAddress
                }
            };
        }


        public static List<PersonListItemDto> MapToListDto(
            IEnumerable<Person> persons)
        {
            return persons.Select(p => new PersonListItemDto
            {
                id = p.Id,
                firstName = p.FirstName,
                lastName = p.LastName,
                age = p.Age,
                gender = p.Gender.GetDisplayName(),
                dateOfBirth = p.DateOfBirth?.ToString("dd.MM.yyyy"),

                address = !string.IsNullOrWhiteSpace(p.Address?.Country)
                    ? string.Join(", ", new[]
                    {
                p.Address?.LocationName,
                p.Address?.Street,
                p.Address?.City
                    }.Where(x => !string.IsNullOrWhiteSpace(x)))
                    : p.Address?.RawAddress,

                documentId = p.DocumentId,
                editId = p.Id,
                detailId = p.Id

            }).ToList();
        }
    }
}
