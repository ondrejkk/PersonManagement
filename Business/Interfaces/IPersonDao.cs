using Model.DTOs;
using Model.Entities;
namespace Business.Interfaces
{
    public interface IPersonDao
    {
        Task InsertPerson(Person person);
        Task<Person?> FindPerson(int id);
        Task DeletePerson(int id);
        Task UpdatePerson(Person person);

        Task<PagedResult<Person>> GetPeopleAsync(
                PersonSearchCriteria criteria);
    }
}
