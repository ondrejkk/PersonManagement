using Model.DTOs;

namespace Business.Interfaces
{
    public interface IPersonManager
    {
        Task InsertPersonAsync(PersonDto personDto);

        Task<PersonDto?> GetPersonAsync(int id);

        Task DeletePersonAsync(int id);

        Task UpdatePersonAsync(PersonDto personDto);

        Task<PagedResult<PersonListItemDto>> GetPeopleAsync(
            PersonSearchCriteria criteria);
    }
}