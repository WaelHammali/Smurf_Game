using SmurfGame.Utils;
using SmurfGame.ViewModels;

namespace SmurfGame.Helpers
{
    public class MapBuildResult
    {
        public List<Rectangle> Obstacles { get; set; } = new();
        public List<Point> EnemySpawnPoints { get; set; } = new();
        public List<Point> CollectibleSpawnPoints { get; set; } = new();
        public List<ZoneDefinition> Zones { get; set; } = new();
        public Point StartPoint { get; set; } = new Point(40, 40);
        public Point GoalPoint { get; set; } = new Point(700, 420);
    }

    public static class MissionMapBuilder
    {
        public static MapBuildResult BuildMap(MissionRuntimeViewModel mission)
        {
            var key = (mission.DestinationZone ?? string.Empty).ToLowerInvariant();
            if (mission.Title.Contains("forest", StringComparison.OrdinalIgnoreCase) || key.Contains("forest"))
            {
                return BuildForestMap();
            }

            if (mission.Title.Contains("cave", StringComparison.OrdinalIgnoreCase) || key.Contains("cave"))
            {
                return BuildCaveMap();
            }

            if (mission.Title.Contains("bridge", StringComparison.OrdinalIgnoreCase) || key.Contains("bridge"))
            {
                return BuildBridgeMap();
            }

            return BuildVillageMap();
        }

        private static MapBuildResult BuildForestMap()
        {
            return new MapBuildResult
            {
                Obstacles = new List<Rectangle>
                {
                    new Rectangle(140, 90, 90, 22),
                    new Rectangle(260, 210, 150, 24),
                    new Rectangle(80, 330, 110, 24),
                    new Rectangle(420, 120, 24, 120)
                },
                EnemySpawnPoints = new List<Point>
                {
                    new Point(460, 70),
                    new Point(470, 300),
                    new Point(290, 380)
                },
                CollectibleSpawnPoints = new List<Point>
                {
                    new Point(120, 150),
                    new Point(350, 80),
                    new Point(500, 360)
                },
                Zones = new List<ZoneDefinition>
                {
                    new ZoneDefinition { Name = "Village", Area = new Rectangle(20, 20, 140, 90) },
                    new ZoneDefinition { Name = "Forest", Area = new Rectangle(170, 20, 390, 430) },
                    new ZoneDefinition { Name = "Hidden Area", Area = new Rectangle(20, 370, 130, 90) }
                },
                StartPoint = new Point(40, 40),
                GoalPoint = new Point(700, 430)
            };
        }

        private static MapBuildResult BuildCaveMap()
        {
            return new MapBuildResult
            {
                Obstacles = new List<Rectangle>
                {
                    new Rectangle(120, 120, 300, 20),
                    new Rectangle(120, 120, 20, 250),
                    new Rectangle(400, 120, 20, 250),
                    new Rectangle(200, 260, 180, 20)
                },
                EnemySpawnPoints = new List<Point>
                {
                    new Point(330, 170),
                    new Point(250, 320)
                },
                CollectibleSpawnPoints = new List<Point>
                {
                    new Point(180, 180),
                    new Point(360, 340),
                    new Point(220, 220)
                },
                Zones = new List<ZoneDefinition>
                {
                    new ZoneDefinition { Name = "Village", Area = new Rectangle(20, 20, 150, 100) },
                    new ZoneDefinition { Name = "Cave", Area = new Rectangle(170, 90, 300, 300) },
                    new ZoneDefinition { Name = "Bridge", Area = new Rectangle(480, 20, 90, 420) }
                },
                StartPoint = new Point(40, 40),
                GoalPoint = new Point(520, 370)
            };
        }

        private static MapBuildResult BuildBridgeMap()
        {
            return new MapBuildResult
            {
                Obstacles = new List<Rectangle>
                {
                    new Rectangle(220, 130, 170, 18),
                    new Rectangle(220, 200, 170, 18),
                    new Rectangle(220, 270, 170, 18),
                    new Rectangle(150, 340, 80, 25),
                    new Rectangle(400, 340, 80, 25)
                },
                EnemySpawnPoints = new List<Point>
                {
                    new Point(280, 90),
                    new Point(320, 320)
                },
                CollectibleSpawnPoints = new List<Point>
                {
                    new Point(260, 160),
                    new Point(360, 240)
                },
                Zones = new List<ZoneDefinition>
                {
                    new ZoneDefinition { Name = "Village", Area = new Rectangle(20, 20, 150, 420) },
                    new ZoneDefinition { Name = "Bridge", Area = new Rectangle(170, 80, 280, 300) },
                    new ZoneDefinition { Name = "Hidden Area", Area = new Rectangle(460, 20, 100, 420) }
                },
                StartPoint = new Point(30, 420),
                GoalPoint = new Point(520, 40)
            };
        }

        private static MapBuildResult BuildVillageMap()
        {
            return new MapBuildResult
            {
                Obstacles = new List<Rectangle>
                {
                    new Rectangle(170, 170, 110, 20),
                    new Rectangle(330, 260, 90, 20),
                    new Rectangle(250, 360, 150, 20)
                },
                EnemySpawnPoints = new List<Point>
                {
                    new Point(430, 130),
                    new Point(470, 290)
                },
                CollectibleSpawnPoints = new List<Point>
                {
                    new Point(110, 250),
                    new Point(380, 90),
                    new Point(500, 350)
                },
                Zones = new List<ZoneDefinition>
                {
                    new ZoneDefinition { Name = "Village", Area = new Rectangle(20, 20, 260, 420) },
                    new ZoneDefinition { Name = "Forest", Area = new Rectangle(290, 20, 270, 420) }
                },
                StartPoint = new Point(40, 40),
                GoalPoint = new Point(700, 430)
            };
        }
    }
}
