
    using AutoMapper;
using aspRestful.Models.Domain;
using aspRestful.Models.DTOs;
namespace aspRestful.Mapping
{
    public class AutoMapperProfile : Profile
    {

        public AutoMapperProfile()
        {

            CreateMap<Region, RegionDto>().ReverseMap(); // Region Mapping ,,, .ReversMap() => للتحويل العكسي من Dto -> Entity ,,,  CreateMap<Region, RegionDto>() => Entity to Dto 


            CreateMap<AddRegionRequestDto, Region>(); // Request DTOs to Entity 

            CreateMap<UpdateRegionReqDto, Region>(); // Request DTOs 
            // كل  Entity 
            // بعملة Mapping 
            // CreateMap<EntityName ,DTOModelName>().ReverseMap();
            //وبعمل لكل DTO 
            // Request DTO 
            //   CreateMap<DtoName , Entity Name >();
            






        }

    }
}
