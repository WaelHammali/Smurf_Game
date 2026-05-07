USE SmurfGameDb;
GO

SET NOCOUNT ON;

PRINT '=== TABLE COUNTS ===';
SELECT 'Villages' AS [Table], COUNT(*) AS [Rows] FROM dbo.Villages
UNION ALL SELECT 'Smurfs', COUNT(*) FROM dbo.Smurfs
UNION ALL SELECT 'Missions', COUNT(*) FROM dbo.Missions
UNION ALL SELECT 'Enemies', COUNT(*) FROM dbo.Enemies
UNION ALL SELECT 'Items', COUNT(*) FROM dbo.Items
UNION ALL SELECT 'SmurfMissions', COUNT(*) FROM dbo.SmurfMissions
UNION ALL SELECT 'InventoryItems', COUNT(*) FROM dbo.InventoryItems;

PRINT '=== SMURFS STATE ===';
SELECT
    s.SmurfId,
    s.Name,
    s.Role,
    s.Level,
    s.Experience,
    s.Health,
    s.IsLeader,
    s.VillageId
FROM dbo.Smurfs s
ORDER BY s.SmurfId;

PRINT '=== MISSIONS + ASSIGNMENT STATUS ===';
SELECT
    sm.SmurfId,
    s.Name AS SmurfName,
    sm.MissionId,
    m.Title,
    m.Difficulty,
    m.RewardXp,
    m.IsCompleted AS MissionIsCompleted,
    sm.Status AS SmurfMissionStatus,
    sm.AssignedDate
FROM dbo.SmurfMissions sm
JOIN dbo.Missions m ON m.MissionId = sm.MissionId
JOIN dbo.Smurfs s ON s.SmurfId = sm.SmurfId
ORDER BY sm.SmurfId, sm.MissionId;

PRINT '=== ENEMIES BY MISSION ===';
SELECT
    e.EnemyId,
    e.Name,
    e.Zone,
    e.Strength,
    e.Health,
    e.MissionId,
    m.Title AS MissionTitle
FROM dbo.Enemies e
JOIN dbo.Missions m ON m.MissionId = e.MissionId
ORDER BY e.MissionId, e.EnemyId;

PRINT '=== INVENTORY ===';
SELECT
    ii.SmurfId,
    s.Name AS SmurfName,
    ii.ItemId,
    i.Name AS ItemName,
    i.Type,
    ii.Quantity
FROM dbo.InventoryItems ii
JOIN dbo.Smurfs s ON s.SmurfId = ii.SmurfId
JOIN dbo.Items i ON i.ItemId = ii.ItemId
ORDER BY ii.SmurfId, ii.ItemId;

PRINT '=== QUICK VALIDATION FLAGS ===';
SELECT
    CASE WHEN EXISTS (SELECT 1 FROM dbo.Smurfs) THEN 'OK' ELSE 'MISSING' END AS Smurfs,
    CASE WHEN EXISTS (SELECT 1 FROM dbo.Missions) THEN 'OK' ELSE 'MISSING' END AS Missions,
    CASE WHEN EXISTS (SELECT 1 FROM dbo.Enemies) THEN 'OK' ELSE 'MISSING' END AS Enemies,
    CASE WHEN EXISTS (SELECT 1 FROM dbo.SmurfMissions) THEN 'OK' ELSE 'MISSING' END AS SmurfMissions;

