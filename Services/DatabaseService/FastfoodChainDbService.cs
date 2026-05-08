using Microsoft.EntityFrameworkCore;
using Project_API_ontwikkeling.Data;
using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Services.DatabaseService
{
    public class FastfoodChainDbService : IFastfoodChainService
    {
        private readonly AppDbContext _context;

        public FastfoodChainDbService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FastfoodChain>> GetAllFastfoodChains()
        {
            return await _context.FastfoodChains.ToListAsync();
        }

        public async Task<FastfoodChain?> GetFastfoodChain(int id)
        {
            return await _context.FastfoodChains.FindAsync(id);
        }

        public async Task CreateFastfoodChain(FastfoodChain fastfoodChain)
        {
            _context.FastfoodChains.Add(fastfoodChain);
            await _context.SaveChangesAsync();
        }

        public async Task<FastfoodChain?> UpdateFastfoodChain(int id, FastfoodChain updatedChain)
        {
            var existingChain = await _context.FastfoodChains.FindAsync(id);

            if (existingChain != null)
            {
                existingChain.Name = updatedChain.Name;
                existingChain.CityId = updatedChain.CityId;
                await _context.SaveChangesAsync();
            }

            return existingChain;
        }

        public async Task DeleteFastfoodChain(int id)
        {
            var chain = await _context.FastfoodChains.FindAsync(id);
            if (chain != null)
            {
                _context.FastfoodChains.Remove(chain);
                await _context.SaveChangesAsync();
            }
        }
    }
}
