using Microsoft.EntityFrameworkCore;
using Model.DTOs;
using Model.Entities;
using Model.Enums;
using Model.Helpers;
using System.Linq.Expressions;
using Business.Interfaces;

namespace Data
{
    public class PersonDao : IPersonDao
    {
        private readonly MyDbContext _context;

        public PersonDao(MyDbContext context)
        {
            _context = context;
        }

        public async Task<Person?> FindPerson(int id)
        {
            return await _context.Person
                .Include(p => p.Address)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task DeletePerson(int id)
        {
            var person = await _context.Person.FindAsync(id);

            if (person != null)
            {
                _context.Person.Remove(person);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdatePerson(Person person)
        {
            var personDb = await _context.Person
                .Include(p => p.Address)
                .FirstOrDefaultAsync(p => p.Id == person.Id);

            if (personDb == null)
                return;

            personDb.FirstName = person.FirstName;
            personDb.LastName = person.LastName;
            personDb.Gender = person.Gender;
            personDb.DateOfBirth = person.DateOfBirth;
            personDb.DocumentId = person.DocumentId;

            if (person.Address != null)
            {
                if (personDb.Address == null)
                {
                    personDb.Address = new Address();
                }

                personDb.Address.RawAddress = person.Address.RawAddress;
                personDb.Address.LocationName = person.Address.LocationName;
                personDb.Address.Street = person.Address.Street;
                personDb.Address.City = person.Address.City;
                personDb.Address.PostalCode = person.Address.PostalCode;
                personDb.Address.Country = person.Address.Country;
                personDb.Address.Latitude = person.Address.Latitude;
                personDb.Address.Longitude = person.Address.Longitude;
            }
            else
            {
                personDb.Address = null;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<Address?> FindAddress(Address model)
        {
            return await _context.Address
                .FirstOrDefaultAsync(a =>
                    a.Street == model.Street &&
                    a.City == model.City &&
                    a.PostalCode == model.PostalCode &&
                    a.Country == model.Country);
        }

        public async Task InsertPerson(Person person)
        {
            _context.Person.Add(person);
            await _context.SaveChangesAsync();
        }



        public async Task<PagedResult<Person>> GetPeopleAsync(
        PersonSearchCriteria criteria)
        {
            IQueryable<Person> query = _context.Person
                    .Include(x => x.Address)
                    .AsNoTracking();

            // CELKOVÝ POČET ZÁZNAMŮ
            int totalCount = await query.CountAsync();

            // FILTERING
            if (criteria.Filters != null)
            {
                foreach (var filter in criteria.Filters)
                {
                    var value = filter.Value;

                    if (string.IsNullOrWhiteSpace(value))
                        continue;

                    switch (filter.Key)
                    {
                        case "id":
                            if (int.TryParse(value, out var id))
                                query = query.Where(x => x.Id == id);
                            break;

                        case "firstName":
                            query = query.Where(x =>
                                x.FirstName.Contains(value));
                            break;

                        case "lastName":
                            query = query.Where(x =>
                                x.LastName.Contains(value));
                            break;

                        case "age":
                            if (int.TryParse(value, out var age) && age >= 0)
                            {
                                var today = DateOnly.FromDateTime(DateTime.Today);

                                var minDob = today.AddYears(-(age + 1)).AddDays(1);
                                var maxDob = today.AddYears(-age);

                                query = query.Where(x =>
                                                            x.DateOfBirth.HasValue &&
                                                            x.DateOfBirth.Value >= minDob &&
                                                            x.DateOfBirth.Value <= maxDob);
                            }
                            break;

                        case "gender":
                            var genders = value.Split(',')
                                .Select(v => v.Trim())
                                .Where(v => v == "Muž" || v == "Žena")
                                .Select(v => v == "Muž"
                                    ? GenderEnum.Male
                                    : GenderEnum.Female)
                                .ToList();

                            if (genders.Count > 0)
                            {
                                query = query.Where(x =>
                                    genders.Contains(x.Gender));
                            }
                            break;

                        case "dateOfBirth":
                            if (DateOnly.TryParse(value, out var date))
                            {
                                query = query.Where(x =>
                                    x.DateOfBirth.HasValue &&
                                    x.DateOfBirth.Value == date);
                            }
                            break;

                        case "address":
                            query = query.Where(x =>
                                x.Address != null &&
                                (
                                    (x.Address.City != null &&
                                     x.Address.City.Contains(value)) ||
                                    (x.Address.Street != null &&
                                     x.Address.Street.Contains(value)) ||
                                    (x.Address.LocationName != null &&
                                     x.Address.LocationName.Contains(value))
                                ));
                            break;

                        case "documentId":
                            query = query.Where(x =>
                                x.DocumentId != null &&
                                x.DocumentId.Contains(value));
                            break;
                    }
                }
            }

            // POČET FILTROVANÝCH ZÁZNAMŮ
            int filteredCount = await query.CountAsync();

            // SORTING
            var sortColumnMap = new Dictionary<string, Expression<Func<Person, object>>>
            {
                { "id", x => x.Id },
                { "firstName", x => x.FirstName },
                { "lastName", x => x.LastName },
                { "age", x => x.DateOfBirth },
                { "gender", x => x.Gender },
                { "dateOfBirth", x => x.DateOfBirth },
                { "documentId", x => x.DocumentId }
            };

            bool descending = criteria.SortDescending;

            if (criteria.SortBy == "address")
            {
                query = descending
                    ? query.OrderByDescending(x => x.Address!.City)
                    : query.OrderBy(x => x.Address!.City);
            }
            else if (criteria.SortBy != null &&
                     sortColumnMap.TryGetValue(criteria.SortBy, out var sortExpression))
            {
                query = descending
                    ? query.OrderByDescending(sortExpression)
                    : query.OrderBy(sortExpression);
            }
            else
            {
                query = query.OrderBy(x => x.Id);
            }

            // PAGING
            int start = Math.Max(0, criteria.Start);
            int pageSize = Math.Clamp(criteria.PageSize, 1, 100);

            var personsPage = await query
                .Skip(start)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Person>
            {
                TotalCount = totalCount,
                FilteredCount = filteredCount,
                Items = personsPage
            };
        }
    }

}


