using System.ComponentModel.DataAnnotations;

namespace aspRestful.Models.Domain
{
    public class Region
    {
        [Key]
        public int id { get; set; }

        public string Name { get; set; }

        public string code { set; get; }

        public string RegionImageUrl {  set; get; }
    }
}
