using aspRestful.Models.Domain;

namespace aspRestful.Interfaces
{
    public interface IRegionRepository // Interface for Region Repository
    {
        Task<List<Region>> GetAllAsync(); // Get all regions
        Task <Region?> GetByIdAsync(int id);        //  Get region by id
        Task <Region?>DeleteAsync(int id); // Delete region by id
        Task<Region> CreateAsync(Region region); // Create a new region
        Task<Region?> UpdateAsync(int id , Region region); // Update an existing region







    }
}
