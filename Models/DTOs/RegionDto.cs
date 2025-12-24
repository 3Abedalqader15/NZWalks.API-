using System.ComponentModel.DataAnnotations;

namespace aspRestful.Models.DTOs
{
    public class RegionDto
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string code { set; get; }

        public string RegionImageUrl { set; get; }


    }
}
