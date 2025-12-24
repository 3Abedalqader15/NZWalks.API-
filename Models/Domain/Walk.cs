using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace aspRestful.Models.Domain
{
    public class Walk
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public double lengthINKM {  get; set; }
        public string url { get; set; }
        [ForeignKey("difficulty")]
        public int  DifficltyID {  get; set; }
        [ForeignKey("region")]
        public int RegionId {  get; set; }

        // Navigation properties
        public Difficulty difficulty { get; set; }

        public Region region { get; set; }
    }
}
