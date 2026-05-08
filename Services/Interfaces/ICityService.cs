using Project_API_ontwikkeling.Models;

namespace Project_API_ontwikkeling.Services.Interfaces
{
    public interface ICityService
    {
        Task<List<City>> GetAllCities();
        Task<City?> GetCity(int id);
        Task CreateCity(City city);
        Task<City?> UpdateCity(int id, City updatedCity);
        Task DeleteCity(int id);
    }
}
