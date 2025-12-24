using aspRestful.AppContext.Data;
using aspRestful.Interfaces;
using aspRestful.Models.Domain;
using aspRestful.Models.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace aspRestful.Repositories
{
    public class RegionRepository : IRegionRepository // Region Repository implementing IRegionRepository interface
    {
        private readonly AppDBContext dBContext;  // dependency injection -> to use the database context
        private readonly IMapper mapper;         // dependency injection -> to use AutoMapper

        public RegionRepository(AppDBContext dBContext , IMapper mapper ) 
        {
            this.dBContext = dBContext; // dependency injection -> to use the database context
            this.mapper = mapper;         // dependency injection -> to use AutoMapper
        }


        public async Task<List<Region>> GetAllAsync() // get all regions from the database
        {
            return await dBContext.regions.ToListAsync();

        }

        public async Task<Region?> GetByIdAsync(int Id) // get region by id from the database
        {
            return await dBContext.regions.FirstOrDefaultAsync(x => x.id == Id);

        }

        public async Task<Region> CreateAsync(Region region) // create a new region in the database
        {
            await dBContext.regions.AddAsync(region);

            await dBContext.SaveChangesAsync();

            return region;


        }
        public async Task<Region?> UpdateAsync(int id , Region region) // update an existing region in the database
        {
            var exstingUpdate = await dBContext.regions.FirstOrDefaultAsync( x => x.id==id );
            if (exstingUpdate == null)
            {
                return null;
            }

            var regionUpdate = mapper.Map<Region>(exstingUpdate); // map the existing region to a new region object

            await dBContext.SaveChangesAsync();

            return region;


        }

        public async Task<Region?> DeleteAsync(int id) // delete a region from the database
        {
            var existing = await dBContext.regions.FirstOrDefaultAsync(x => x.id == id);
            if (existing == null)
            {
                return null;
            }

            dBContext.regions.Remove(existing); // remove the region from the database
            await dBContext.SaveChangesAsync();
            return existing;
        }
    }
} 


