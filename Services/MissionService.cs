using Microsoft.EntityFrameworkCore;
using SmurfGame.Data;
using SmurfGame.Utils;
using SmurfGame.ViewModels;

namespace SmurfGame.Services
{
    public class MissionService
    {
        private readonly SmurfGameContext _context;

        public MissionService(SmurfGameContext context)
        {
            _context = context;
        }

        public async Task<List<MissionRuntimeViewModel>> GetMissionsForSmurfAsync(int smurfId)
        {
            var missions = await _context.SmurfMissions
                .Where(sm => sm.SmurfId == smurfId)
                .Include(sm => sm.Mission)
                .OrderBy(sm => sm.Mission.Difficulty)
                .ToListAsync();

            if (missions.Count == 0)
            {
                return GetFallbackMissions();
            }

            return missions.Select(MapToRuntime).ToList();
        }

        public async Task CompleteMissionAsync(int smurfId, int missionId)
        {
            var smurfMission = await _context.SmurfMissions
                .FirstOrDefaultAsync(sm => sm.SmurfId == smurfId && sm.MissionId == missionId);

            if (smurfMission == null)
            {
                return;
            }

            smurfMission.Status = "Completed";

            var mission = await _context.Missions.FirstOrDefaultAsync(m => m.MissionId == missionId);
            if (mission != null)
            {
                mission.IsCompleted = true;
            }

            await _context.SaveChangesAsync();
        }

        private MissionRuntimeViewModel MapToRuntime(Models.SmurfMission smurfMission)
        {
            var mission = smurfMission.Mission;
            var objectiveType = InferObjectiveType(mission.Title, mission.Description);

            return new MissionRuntimeViewModel
            {
                MissionId = mission.MissionId,
                Title = mission.Title,
                Description = mission.Description,
                Difficulty = mission.Difficulty,
                RewardXp = mission.RewardXp,
                RequiredLevel = Math.Max(1, mission.Difficulty * 2),
                ObjectiveType = objectiveType,
                Status = smurfMission.Status,
                TargetEnemyCount = objectiveType == MissionObjectiveType.DefeatEnemies ? Math.Max(1, mission.Difficulty / 2 + 1) : 0,
                TargetItemCount = objectiveType == MissionObjectiveType.CollectItems ? 3 : 0,
                DestinationZone = InferDestinationZone(mission.Title, mission.Description)
            };
        }

        private static MissionObjectiveType InferObjectiveType(string title, string description)
        {
            var text = $"{title} {description}".ToLowerInvariant();

            if (text.Contains("collect")) return MissionObjectiveType.CollectItems;
            if (text.Contains("defeat") || text.Contains("enemy") || text.Contains("defend")) return MissionObjectiveType.DefeatEnemies;
            if (text.Contains("reach") || text.Contains("go to") || text.Contains("bridge") || text.Contains("cave")) return MissionObjectiveType.ReachZone;
            if (text.Contains("escort")) return MissionObjectiveType.Escort;

            return MissionObjectiveType.DefeatEnemies;
        }

        private static string InferDestinationZone(string title, string description)
        {
            var text = $"{title} {description}".ToLowerInvariant();

            if (text.Contains("bridge")) return "Bridge";
            if (text.Contains("cave")) return "Cave";
            if (text.Contains("forest")) return "Forest";
            if (text.Contains("hidden")) return "Hidden Area";

            return "Village";
        }

        private static List<MissionRuntimeViewModel> GetFallbackMissions()
        {
            return new List<MissionRuntimeViewModel>
            {
                new MissionRuntimeViewModel
                {
                    MissionId = 1001,
                    Title = "Collect 3 Magic Mushrooms",
                    Description = "Collect three mushrooms in the forest.",
                    Difficulty = 2,
                    RewardXp = 60,
                    RequiredLevel = 1,
                    ObjectiveType = MissionObjectiveType.CollectItems,
                    Status = "Not Started",
                    TargetItemCount = 3,
                    DestinationZone = "Forest"
                },
                new MissionRuntimeViewModel
                {
                    MissionId = 1002,
                    Title = "Defeat 2 Forest Enemies",
                    Description = "Defeat enemies that patrol near the bridge.",
                    Difficulty = 3,
                    RewardXp = 90,
                    RequiredLevel = 2,
                    ObjectiveType = MissionObjectiveType.DefeatEnemies,
                    Status = "Not Started",
                    TargetEnemyCount = 2,
                    DestinationZone = "Bridge"
                },
                new MissionRuntimeViewModel
                {
                    MissionId = 1003,
                    Title = "Reach the Hidden Cave",
                    Description = "Avoid traps and reach the cave zone.",
                    Difficulty = 4,
                    RewardXp = 120,
                    RequiredLevel = 3,
                    ObjectiveType = MissionObjectiveType.ReachZone,
                    Status = "Not Started",
                    DestinationZone = "Cave"
                },
                new MissionRuntimeViewModel
                {
                    MissionId = 1004,
                    Title = "Bridge Supply Run",
                    Description = "Collect bonus items and reach the bridge goal point safely.",
                    Difficulty = 4,
                    RewardXp = 140,
                    RequiredLevel = 4,
                    ObjectiveType = MissionObjectiveType.CollectItems,
                    Status = "Not Started",
                    TargetItemCount = 4,
                    DestinationZone = "Bridge"
                },
                new MissionRuntimeViewModel
                {
                    MissionId = 1005,
                    Title = "Forest Frontline",
                    Description = "Defeat enemies in forest and reach extraction goal.",
                    Difficulty = 5,
                    RewardXp = 170,
                    RequiredLevel = 5,
                    ObjectiveType = MissionObjectiveType.DefeatEnemies,
                    Status = "Not Started",
                    TargetEnemyCount = 3,
                    DestinationZone = "Forest"
                }
            };
        }
    }
}
