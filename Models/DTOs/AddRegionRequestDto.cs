using System.ComponentModel.DataAnnotations;

namespace aspRestful.Models.DTOs
{
    public class AddRegionRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string code { set; get; }

        [MaxLength(255)]
        public string RegionImageUrl { set; get; }




    }
}
