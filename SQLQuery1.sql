SELECT sm.SmurfId, sm.MissionId, sm.Status, sm.AssignedDate, m.Title, m.RewardXp
FROM SmurfMissions sm
JOIN Missions m ON m.MissionId = sm.MissionId
ORDER BY sm.SmurfId, sm.MissionId;