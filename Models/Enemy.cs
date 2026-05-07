using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Models
{
    public class Enemy
    {
        public int EnemyId { get; set; }

        [Required]
        [StringLength(80)]
        public string Name { get; set; }

        [Range(1, 100)]
        public int Strength { get; set; }

        [Range(1, 500)]
        public int Health { get; set; }

        [Required]
        [StringLength(100)]
        public string Zone { get; set; }

        public int MissionId { get; set; }

        public Mission Mission { get; set; }
    }
}
