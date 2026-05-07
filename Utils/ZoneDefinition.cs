namespace SmurfGame.Utils
{
    public class ZoneDefinition
    {
        public required string Name { get; set; }
        public required Rectangle Area { get; set; }
        public Color DisplayColor { get; set; } = Color.Transparent;
    }
}
