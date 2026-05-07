namespace SmurfGame.ViewModels
{
    /// <summary>
    /// ViewModel/DTO for displaying Smurf information in the UI
    /// Bridges between database entities and UI display
    /// </summary>
    public class SmurfViewModel
    {
        public int SmurfId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
        public int Health { get; set; }
        public bool IsLeader { get; set; }

        public SmurfViewModel()
        {
            Name = "Unknown";
            Role = "Warrior";
            Level = 1;
            Experience = 0;
            Health = 100;
            IsLeader = false;
        }

        public SmurfViewModel(string name, string role, int level, int experience, int health, bool isLeader = false)
        {
            Name = name;
            Role = role;
            Level = level;
            Experience = experience;
            Health = health;
            IsLeader = isLeader;
        }

        public override string ToString()
        {
            return $"{Name} (Level {Level}) - {Role}";
        }
    }
}
