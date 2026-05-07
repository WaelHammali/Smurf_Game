namespace SmurfGame.ViewModels
{
    public class PlayableSmurfViewModel : SmurfViewModel
    {
        public int Strength { get; set; }
        public int Speed { get; set; }
        public string SpecialAbility { get; set; } = string.Empty;

        public string DisplayName => $"{Name} ({Role})";
    }
}
