namespace SmurfGame.ViewModels
{
    public class EnemyViewModel
    {
        public int EnemyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Health { get; set; }
        public int Damage { get; set; }
        public int Speed { get; set; }
        public string Zone { get; set; } = string.Empty;
    }
}
