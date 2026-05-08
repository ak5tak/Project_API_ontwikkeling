using Microsoft.EntityFrameworkCore;
using Project_API_ontwikkeling.Data;
using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Services.DatabaseService
{
    public class CityDbService : ICityService
    {
        private readonly AppDbContext _context;

        public CityDbService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<City>> GetAllCities()
        {
            return await _context.Cities.ToListAsync();
        }

        public async Task<City?> GetCity(int id)
        {
            return await _context.Cities.FindAsync(id);
        }

        public async Task CreateCity(City city)
        {
            _context.Cities.Add(city);
            await _context.SaveChangesAsync();
        }

        public async Task<City?> UpdateCity(int id, City updatedCity)
        {
            var existingCity = await _context.Cities.FindAsync(id);

            if (existingCity != null)
            {
                existingCity.Name = updatedCity.Name;
                existingCity.CountryId = updatedCity.CountryId;
                await _context.SaveChangesAsync();
            }

            return existingCity;
        }

        public async Task DeleteCity(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city != null)
            {
                _context.Cities.Remove(city);
                await _context.SaveChangesAsync();
            }
        }
    }
}
