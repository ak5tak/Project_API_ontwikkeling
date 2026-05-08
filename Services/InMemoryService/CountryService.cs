using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Services.InMemoryService
{
    public class CountryService : ICountryService
    {
        private static readonly List<Country> AllCountries = new()
        {
            new Country { Id = 1, Name = "United States", Region = "North America" },
            new Country { Id = 2, Name = "Germany", Region = "Europe" }
        };

        public Task CreateCountry(Country country)
        {
            country.Id = AllCountries.Max(c => c.Id) + 1;
            AllCountries.Add(country);
            return Task.CompletedTask;
        }

        public Task<List<Country>> GetAllCountries()
        {
            return Task.FromResult(AllCountries);
        }

        public Task<Country?> GetCountry(int id)
        {
            return Task.FromResult(AllCountries.FirstOrDefault(x => x.Id == id));
        }

        public Task<Country?> UpdateCountry(int id, Country country)
        {
            var existingCountry = AllCountries.FirstOrDefault(c => c.Id == id);

            if (existingCountry != null)
            {
                existingCountry.Name = country.Name;
                existingCountry.Region = country.Region;
            }

            return Task.FromResult(existingCountry);
        }

        public Task DeleteCountry(int id)
        {
            var country = AllCountries.FirstOrDefault(c => c.Id == id);

            if (country != null)
            {
                AllCountries.Remove(country);
            }

            return Task.CompletedTask;
        }
    }
}
