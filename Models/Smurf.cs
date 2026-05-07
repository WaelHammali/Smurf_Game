using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Models
{
    public class Smurf
    {
        public int SmurfId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Role { get; set; }

        [Range(1, 100)]
        public int Level { get; set; }

        [Range(0, 999999)]
        public int Experience { get; set; }

        [Range(0, 100)]
        public int Health { get; set; }

        public bool IsLeader { get; set; }

        public int VillageId { get; set; }

        public Village Village { get; set; }

        public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

        public ICollection<SmurfMission> SmurfMissions { get; set; } = new List<SmurfMission>();
    }
}
