using Project_API_ontwikkeling.Models;

namespace Project_API_ontwikkeling.Services.Interfaces
{
    public interface IFastfoodChainService
    {
        Task<List<FastfoodChain>> GetAllFastfoodChains();
        Task<FastfoodChain?> GetFastfoodChain(int id);
        Task CreateFastfoodChain(FastfoodChain fastfoodChain);
        Task<FastfoodChain?> UpdateFastfoodChain(int id, FastfoodChain fastfoodChain);
        Task DeleteFastfoodChain(int id);
    }
}
