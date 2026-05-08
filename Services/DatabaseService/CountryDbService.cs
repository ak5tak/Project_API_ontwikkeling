using Microsoft.EntityFrameworkCore;
using Project_API_ontwikkeling.Data;
using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Services.DatabaseService
{
    public class CountryDbService : ICountryService
    {
        private readonly AppDbContext _context;

        public CountryDbService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Country>> GetAllCountries()
        {
            return await _context.Countries.ToListAsync();
        }

        public async Task<Country?> GetCountry(int id)
        {
            return await _context.Countries.FindAsync(id);
        }

        public async Task CreateCountry(Country country)
        {
            _context.Countries.Add(country);
            await _context.SaveChangesAsync();
        }

        public async Task<Country?> UpdateCountry(int id, Country country)
        {
            var existingCountry = await _context.Countries.FindAsync(id);

            if (existingCountry != null)
            {
                existingCountry.Name = country.Name;
                existingCountry.Region = country.Region;
                await _context.SaveChangesAsync();
            }

            return existingCountry;
        }

        public async Task DeleteCountry(int id)
        {
            var country = await _context.Countries.FindAsync(id);

            if (country != null)
            {
                _context.Countries.Remove(country);
                await _context.SaveChangesAsync();
            }
        }
    }
}
