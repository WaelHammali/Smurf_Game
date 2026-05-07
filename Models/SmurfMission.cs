using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Models
{
    public class SmurfMission
    {
        public int SmurfId { get; set; }

        public int MissionId { get; set; }

        public DateTime AssignedDate { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; }

        public Smurf Smurf { get; set; }

        public Mission Mission { get; set; }
    }
}
