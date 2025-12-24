using aspRestful.AppContext.Data;
using aspRestful.Models.Domain;
using aspRestful.Models.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using aspRestful.Interfaces;
namespace aspRestful.Controllers
{
    // api/Regions 
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {

        private readonly AppDBContext dbcontext; // dependency injection -> to use the database context
        private readonly IMapper mapper;
        private readonly IRegionRepository regionRepository;
        public RegionsController(AppDBContext dbcontext , IMapper mapper , IRegionRepository regionRepository) 
        {
            this.regionRepository = regionRepository;

            this.dbcontext = dbcontext;
            this.mapper = mapper;

        }
        // GET: api/Regions
        // Get all regions
        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var regionsDomain = await regionRepository.GetAllAsync(); 

            var regionsDto = mapper.Map <List<RegionDto>>(regionsDomain);


            //foreach (var regionDomin in regionsDomain)
            //{
            //    regionsDto.Add(new RegionDto()
            //    {

            //        id = regionDomin.id,
            //        Name = regionDomin.Name,
            //        code = regionDomin.code,



            //    });

            //}

            return Ok(regionsDto);
        }
        // GET: api/Regions/{id}
        // get single region by id

        [HttpGet]

        [Microsoft.AspNetCore.Mvc.Route("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {

            var regionDomin = await regionRepository.GetByIdAsync(id);
            if (regionDomin == null)
            {
                return NotFound();
            }
            else
            {
                var regionDto = mapper.Map<RegionDto>(regionDomin);

                //{

                //    id = regionDomin.id,
                //    Name = regionDomin.Name,
                //    code = regionDomin.code
                //};
                return Ok(regionDto);
            }
        }

        // create Rrgion
        [HttpPost]

        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto AddRegionDto) // create region from the body of the request
        {
            var regionDomainModel = mapper.Map<Region>(AddRegionDto); // map dto to domain model using AutoMapper

            //{
            //    code = AddRegionDto.code, // assign values from dto to domain model
            //    Name = AddRegionDto.Name, // assign values from dto to domain model
            //    RegionImageUrl = AddRegionDto.RegionImageUrl // assign values from dto to domain model



            //};
            regionDomainModel = await regionRepository.CreateAsync(regionDomainModel); // Create and Save in  database 

      
            var regionDto = mapper.Map<RegionDto>(regionDomainModel);  // map domain model to dto  using AutoMapper 

            //{
            //    id = regionDomainModel.id, // assign values from domain model to dto
            //    code = regionDomainModel.code, // assign values from domain model to dto
            //    Name = regionDomainModel.Name // assign values from domain model to dto
            //};
        

                return CreatedAtAction(nameof(GetById), new { id = regionDto.id }, regionDto);// return created response with location header

            }


        


        // Update Region By ID  
        [HttpPut]
        [Microsoft.AspNetCore.Mvc.Route("{id:int}")]

        public async  Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateRegionReqDto updateRegionReqDto)
        {
            var regionDomainModel = mapper.Map<Region>(updateRegionReqDto);


            regionDomainModel=  await regionRepository.UpdateAsync(id, regionDomainModel); 

            if (regionDomainModel == null)
            {
                return NotFound();
            }

            mapper.Map(updateRegionReqDto, regionDomainModel);

            //regionDomainModel.code = updateRegionReqDto.code;
            //regionDomainModel.RegionImageUrl = updateRegionReqDto.RegionImageUrl;

          

            var regionDto = mapper.Map<RegionDto>(regionDomainModel); 
            //{
            //    Name = regionDomainModel.Name,
            //    code = regionDomainModel.code,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //};

            return Ok(regionDto);


        }

        // Delete Region By ID 
        [HttpDelete]
        [Microsoft.AspNetCore.Mvc.Route("{id:int}")]
        public async Task< IActionResult> Delete([FromRoute] int id) // delete region by id
        {

            var regionDomainModel = await regionRepository.DeleteAsync(id);         // delete region from database 

            if (regionDomainModel == null) 
            {
                return NotFound();

            }



            var regionDto = mapper.Map<RegionDto>(regionDomainModel);
            //{
            //    Name = regionDomainModel.Name,
            //    code = regionDomainModel.code,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //}; 

            // return the deleted region details
            return Ok(regionDto);


        }



    }
}

