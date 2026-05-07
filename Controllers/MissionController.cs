using SmurfGame.ViewModels;

namespace SmurfGame.Controllers
{
    public class MissionController
    {
        public MissionRuntimeViewModel? ActiveMission { get; private set; }

        public event EventHandler<MissionRuntimeViewModel>? MissionUpdated;
        public event EventHandler<MissionRuntimeViewModel>? MissionCompleted;

        public void StartMission(MissionRuntimeViewModel mission)
        {
            mission.Status = "Active";
            mission.EnemiesDefeated = 0;
            mission.ItemsCollected = 0;
            mission.CurrentZone = string.Empty;
            mission.GoalReached = false;

            ActiveMission = mission;
            MissionUpdated?.Invoke(this, mission);
        }

        public void RegisterEnemyDefeat()
        {
            if (ActiveMission == null) return;

            ActiveMission.EnemiesDefeated++;
            CheckMissionProgress();
        }

        public void RegisterCollectiblePickup()
        {
            if (ActiveMission == null) return;

            ActiveMission.ItemsCollected++;
            CheckMissionProgress();
        }

        public void RegisterZoneReached(string zone)
        {
            if (ActiveMission == null) return;

            ActiveMission.CurrentZone = zone;
            CheckMissionProgress();
        }

        public void RegisterGoalReached()
        {
            if (ActiveMission == null) return;
            if (ActiveMission.GoalReached) return;

            ActiveMission.GoalReached = true;
            CheckMissionProgress();
        }

        public void CompleteMissionForTesting()
        {
            if (ActiveMission == null) return;

            ActiveMission.Status = "Completed";
            MissionUpdated?.Invoke(this, ActiveMission);
            MissionCompleted?.Invoke(this, ActiveMission);
        }

        public void ResetMission()
        {
            if (ActiveMission == null) return;

            ActiveMission.Status = "Not Started";
            ActiveMission.EnemiesDefeated = 0;
            ActiveMission.ItemsCollected = 0;
            ActiveMission.CurrentZone = string.Empty;
            ActiveMission.GoalReached = false;

            MissionUpdated?.Invoke(this, ActiveMission);
        }

        private void CheckMissionProgress()
        {
            if (ActiveMission == null) return;

            if (ActiveMission.IsCompleted())
            {
                ActiveMission.Status = "Completed";
                MissionUpdated?.Invoke(this, ActiveMission);
                MissionCompleted?.Invoke(this, ActiveMission);
                return;
            }

            MissionUpdated?.Invoke(this, ActiveMission);
        }
    }
}
