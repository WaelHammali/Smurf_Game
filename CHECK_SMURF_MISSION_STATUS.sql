USE SmurfGameDb;
GO

SET NOCOUNT ON;

DECLARE @SmurfId INT = 1; -- Change this value to the SmurfId you want to inspect

SELECT
    sm.SmurfId,
    s.Name AS SmurfName,
    sm.MissionId,
    m.Title,
    sm.Status AS SmurfMissionStatus,
    m.IsCompleted
FROM dbo.SmurfMissions sm
JOIN dbo.Missions m ON m.MissionId = sm.MissionId
JOIN dbo.Smurfs s ON s.SmurfId = sm.SmurfId
WHERE sm.SmurfId = @SmurfId
ORDER BY sm.MissionId;
