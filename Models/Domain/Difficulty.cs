using System.ComponentModel.DataAnnotations;

namespace aspRestful.Models.Domain
{
    public class Difficulty
    {
        [Key]
        public int Id { set; get;}

        public string Name { set; get;}

        
    }
}
