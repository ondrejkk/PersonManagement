using Model.DTOs;

namespace Business.Interfaces
{
    public interface IMapyCzService
    {
        Task<List<PlaceSuggestionDto>> AutocompleteAsync(string input);
    }
}
