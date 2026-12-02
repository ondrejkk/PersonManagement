using Business.Interfaces;
using Business.Mappers;
using Model.DTOs;

namespace Business.Managers
{
    public class PersonManager : IPersonManager
    {
        private readonly IPersonDao _personDao;

        public PersonManager(IPersonDao personDao)
        {
            _personDao = personDao;
        }

        // INSERT PERSON
        public async Task InsertPersonAsync(PersonDto personDto)
        {
            var person = PersonMapper.MapToEntity(personDto);

            await _personDao.InsertPerson(person);
        }

        // GET PERSON BY ID
        public async Task<PersonDto?> GetPersonAsync(int id)
        {
            var person = await _personDao.FindPerson(id);

            if (person == null)
                return null;

            return PersonMapper.MapToDto(person);
        }

        // DELETE PERSON
        public async Task DeletePersonAsync(int id)
        {
            await _personDao.DeletePerson(id);
        }

        // UPDATE PERSON
        public async Task UpdatePersonAsync(PersonDto personDto)
        {
            var person = PersonMapper.MapToEntity(personDto);

            await _personDao.UpdatePerson(person);
        }


        public async Task<PagedResult<PersonListItemDto>> GetPeopleAsync(
            PersonSearchCriteria criteria)
        {
            var result = await _personDao.GetPeopleAsync(criteria);
            var items = PersonMapper.MapToListDto(result.Items);

            return new PagedResult<PersonListItemDto>
            {
                TotalCount = result.TotalCount,
                FilteredCount = result.FilteredCount,
                Items = items
            };
        }


    }
}

