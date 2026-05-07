using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Models
{
    public class Mission
    {
        public int MissionId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(300)]
        public string Description { get; set; }

        [Range(1, 10)]
        public int Difficulty { get; set; }

        [Range(0, 10000)]
        public int RewardXp { get; set; }

        public bool IsCompleted { get; set; }

        public ICollection<SmurfMission> SmurfMissions { get; set; } = new List<SmurfMission>();

        public ICollection<Enemy> Enemies { get; set; } = new List<Enemy>();
    }
}
