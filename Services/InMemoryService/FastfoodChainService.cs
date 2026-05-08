using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Services.InMemoryService
{
    public class FastfoodChainService : IFastfoodChainService
    {
        private static readonly List<FastfoodChain> AllFastfoodChains = new()
        {
            new FastfoodChain { Id = 1, Name = "McDonald's", CityId = 1 },
            new FastfoodChain { Id = 2, Name = "Burger King", CityId = 2 }
        };

        public Task CreateFastfoodChain(FastfoodChain fastfoodChain)
        {
            fastfoodChain.Id = AllFastfoodChains.Max(f => f.Id) + 1;
            AllFastfoodChains.Add(fastfoodChain);
            return Task.CompletedTask;
        }

        public Task<List<FastfoodChain>> GetAllFastfoodChains()
        {
            return Task.FromResult(AllFastfoodChains);
        }

        public Task<FastfoodChain?> GetFastfoodChain(int id)
        {
            return Task.FromResult(AllFastfoodChains.FirstOrDefault(x => x.Id == id));
        }
        public Task<FastfoodChain?> UpdateFastfoodChain(int id, FastfoodChain fastfoodChain)
        {
            var existingChain = AllFastfoodChains.FirstOrDefault(f => f.Id == id);

            if (existingChain != null)
            {
                existingChain.Name = fastfoodChain.Name;
                existingChain.CityId = fastfoodChain.CityId;
            }

            return Task.FromResult(existingChain);
        }

        public Task DeleteFastfoodChain(int id)
        {
            var chain = AllFastfoodChains.FirstOrDefault(f => f.Id == id);

            if (chain != null)
            {
                AllFastfoodChains.Remove(chain);
            }
            return Task.CompletedTask;
        }
    }
}
