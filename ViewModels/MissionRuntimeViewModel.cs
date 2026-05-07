using SmurfGame.Utils;

namespace SmurfGame.ViewModels
{
    public class MissionRuntimeViewModel
    {
        public int MissionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public int RewardXp { get; set; }
        public int RequiredLevel { get; set; }
        public MissionObjectiveType ObjectiveType { get; set; }
        public string Status { get; set; } = "Not Started";
        public int TargetEnemyCount { get; set; }
        public int TargetItemCount { get; set; }
        public string DestinationZone { get; set; } = string.Empty;

        public int EnemiesDefeated { get; set; }
        public int ItemsCollected { get; set; }
        public string CurrentZone { get; set; } = string.Empty;
        public bool GoalReached { get; set; }

        public string ProgressText
        {
            get
            {
                var goalText = GoalReached ? "Goal reached" : "Reach goal point";

                return ObjectiveType switch
                {
                    MissionObjectiveType.DefeatEnemies => $"Enemies defeated: {EnemiesDefeated}/{TargetEnemyCount} | {goalText}",
                    MissionObjectiveType.CollectItems => $"Items collected: {ItemsCollected}/{TargetItemCount} | {goalText}",
                    MissionObjectiveType.ReachZone => $"Reach zone: {DestinationZone} (Current: {CurrentZone}) | {goalText}",
                    MissionObjectiveType.Escort => $"Escort objective in progress | {goalText}",
                    MissionObjectiveType.Survive => $"Survive and avoid taking critical damage | {goalText}",
                    _ => $"Mission in progress | {goalText}"
                };
            }
        }

        public bool IsCompleted()
        {
            // Requested gameplay rule: reaching the goal point completes the mission.
            return GoalReached;
        }

        public override string ToString() => $"{Title} (Lvl {RequiredLevel}) - {Status}";
    }
}
