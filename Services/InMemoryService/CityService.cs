using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Services.InMemoryService
{
    public class CityService : ICityService
    {
        private static readonly List<City> AllCities = new()
        {
            new City { Id = 1, Name = "New York", CountryId = 1 },
            new City { Id = 2, Name = "Berlin", CountryId = 2 }
        };

        public Task CreateCity(City city)
        {
            city.Id = AllCities.Max(c => c.Id) + 1;
            AllCities.Add(city);
            return Task.CompletedTask;
        }

        public Task<List<City>> GetAllCities()
        {
            return Task.FromResult(AllCities);
        }

        public Task<City?> GetCity(int id)
        {
            return Task.FromResult(AllCities.FirstOrDefault(x => x.Id == id));
        }

        public Task<City?> UpdateCity(int id, City city)
        {
            var existingCity = AllCities.FirstOrDefault(c => c.Id == id);

            if (existingCity != null)
            {
                existingCity.Name = city.Name;
                existingCity.CountryId = city.CountryId;
            }

            return Task.FromResult(existingCity);
        }

        public Task DeleteCity(int id)
        {
            var city = AllCities.FirstOrDefault(c => c.Id == id);

            if (city != null)
            {
                AllCities.Remove(city);
            }
            return Task.CompletedTask;
        }
    }
}
