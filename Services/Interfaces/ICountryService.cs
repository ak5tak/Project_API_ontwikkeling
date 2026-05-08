using Project_API_ontwikkeling.Models;

namespace Project_API_ontwikkeling.Services.Interfaces
{
    public interface ICountryService
    {
        Task<List<Country>> GetAllCountries();
        Task<Country?> GetCountry(int id);
        Task CreateCountry(Country country);
        Task<Country?> UpdateCountry(int id, Country updatedCountry);
        Task DeleteCountry(int id);
    }
}
