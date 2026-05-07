using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Models
{
    public class Village
    {
        public int VillageId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(150)]
        public string Location { get; set; }

        [Range(1, 500)]
        public int Capacity { get; set; }

        public ICollection<Smurf> Smurfs { get; set; } = new List<Smurf>();
    }
}
