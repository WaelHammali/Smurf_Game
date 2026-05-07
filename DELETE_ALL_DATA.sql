USE SmurfGameDb;
GO

SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    PRINT 'Disabling FK constraints...';
    ALTER TABLE dbo.InventoryItems NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.SmurfMissions NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Enemies NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Smurfs NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Missions NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Items NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Villages NOCHECK CONSTRAINT ALL;

    PRINT 'Deleting rows...';
    DELETE FROM dbo.InventoryItems;
    DELETE FROM dbo.SmurfMissions;
    DELETE FROM dbo.Enemies;
    DELETE FROM dbo.Items;
    DELETE FROM dbo.Missions;
    DELETE FROM dbo.Smurfs;
    DELETE FROM dbo.Villages;

    PRINT 'Reseeding identity columns...';
    DBCC CHECKIDENT ('dbo.Enemies', RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('dbo.Items', RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('dbo.Missions', RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('dbo.Smurfs', RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('dbo.Villages', RESEED, 0) WITH NO_INFOMSGS;

    PRINT 'Re-enabling FK constraints...';
    ALTER TABLE dbo.Villages WITH CHECK CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Smurfs WITH CHECK CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Missions WITH CHECK CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Items WITH CHECK CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Enemies WITH CHECK CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.SmurfMissions WITH CHECK CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.InventoryItems WITH CHECK CHECK CONSTRAINT ALL;

    COMMIT TRANSACTION;

    PRINT 'All data deleted successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT 'Error while deleting data.';
    PRINT ERROR_MESSAGE();
    THROW;
END CATCH;

PRINT 'Current row counts:';
SELECT 'Villages' AS [Table], COUNT(*) AS [Rows] FROM dbo.Villages
UNION ALL SELECT 'Smurfs', COUNT(*) FROM dbo.Smurfs
UNION ALL SELECT 'Missions', COUNT(*) FROM dbo.Missions
UNION ALL SELECT 'Enemies', COUNT(*) FROM dbo.Enemies
UNION ALL SELECT 'Items', COUNT(*) FROM dbo.Items
UNION ALL SELECT 'SmurfMissions', COUNT(*) FROM dbo.SmurfMissions
UNION ALL SELECT 'InventoryItems', COUNT(*) FROM dbo.InventoryItems;
