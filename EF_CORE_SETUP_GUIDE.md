# SmurfGame EF Core - Migration & Setup Instructions

## Project Structure Created

? Models/
   - Village.cs
   - Smurf.cs
   - Mission.cs
   - Item.cs
   - Enemy.cs
   - InventoryItem.cs (junction table: Smurf ? Item)
   - SmurfMission.cs (junction table: Smurf ? Mission)

? Data/
   - SmurfGameContext.cs (with complete Fluent API configuration)

---

## Step 1: Configure Connection String in Program.cs

Replace your current Program.cs with this Windows Forms configuration:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmurfGame.Data;

namespace SmurfGame
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configure dependency injection and DbContext
            var services = new ServiceCollection();
            
            services.AddDbContext<SmurfGameContext>(options =>
                options.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=SmurfGameDb;Trusted_Connection=True;MultipleActiveResultSets=true"
                ));

            ServiceProvider = services.BuildServiceProvider();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
```

**Note:** This configuration sets up a static `ServiceProvider` that you can access throughout your Windows Forms application using `Program.ServiceProvider`.

---

## Step 2: Ensure EF Core NuGet Packages are Installed

Run in Package Manager Console:

```powershell
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.Extensions.DependencyInjection
```

---

## Step 2.5: Using DbContext in Your Forms

Once DbContext is configured in Program.cs, you can access it from any form:

```csharp
// In your Form1 or any other form
using SmurfGame.Data;

public partial class Form1 : Form
{
    private SmurfGameContext _context;

    public Form1()
    {
        InitializeComponent();
        
        // Get DbContext from ServiceProvider
        _context = Program.ServiceProvider.GetRequiredService<SmurfGameContext>();
    }

    // Now use _context to query or save data
    private void LoadSmurfs()
    {
        var smurfs = _context.Smurfs.ToList();
        // Use smurfs...
    }
}
```

---

## Step 3: Create Initial Migration

In Package Manager Console, run:

```powershell
Add-Migration InitialCreate
```

This will:
- Create a Migrations folder
- Generate InitialCreate migration file
- Reflect all your entities and relationships

---

## Step 4: Apply Migration to Database

In Package Manager Console, run:

```powershell
Update-Database
```

This will:
- Create the SmurfGameDb database
- Create all tables
- Set up all foreign keys
- Apply all constraints and validations

---

## Relationships Configured in Fluent API

? **Village (1) ? Smurf (many)**
   - FK: Smurf.VillageId
   - Delete Behavior: Restrict (deleting a Village won't delete Smurfs)

? **Smurf (many) ? Item (many) via InventoryItem**
   - Junction table: InventoryItem
   - Composite PK: (SmurfId, ItemId)
   - Delete Behavior: Cascade on both sides

? **Smurf (many) ? Mission (many) via SmurfMission**
   - Junction table: SmurfMission
   - Composite PK: (SmurfId, MissionId)
   - Delete Behavior: Cascade on both sides

? **Mission (1) ? Enemy (many)**
   - FK: Enemy.MissionId
   - Delete Behavior: Cascade

---

## Data Annotations Used

| Annotation | Purpose | Example |
|-----------|---------|---------|
| [Required] | Makes field mandatory | Village.Name |
| [StringLength(n)] | Sets max character length | Name max 100 |
| [Range(min, max)] | Validates numeric range | Level 1-100 |

---

## Database Schema Summary

**Villages**
- VillageId (PK, int)
- Name (nvarchar(100), NOT NULL)
- Location (nvarchar(150), NOT NULL)
- Capacity (int, 1-500)

**Smurfs**
- SmurfId (PK, int)
- Name (nvarchar(50), NOT NULL)
- Role (nvarchar(50), NOT NULL)
- Level (int, 1-100)
- Experience (int, 0-999999)
- Health (int, 0-100)
- IsLeader (bit)
- VillageId (FK, int)

**Missions**
- MissionId (PK, int)
- Title (nvarchar(100), NOT NULL)
- Description (nvarchar(300))
- Difficulty (int, 1-10)
- RewardXp (int, 0-10000)
- IsCompleted (bit)

**Items**
- ItemId (PK, int)
- Name (nvarchar(80), NOT NULL)
- Type (nvarchar(40), NOT NULL)
- Value (int, 0-10000)
- Rarity (nvarchar(30), NOT NULL)

**Enemies**
- EnemyId (PK, int)
- Name (nvarchar(80), NOT NULL)
- Strength (int, 1-100)
- Health (int, 1-500)
- Zone (nvarchar(100), NOT NULL)
- MissionId (FK, int)

**InventoryItems** (Junction)
- SmurfId (PK/FK, int)
- ItemId (PK/FK, int)
- Quantity (int, 1-999)

**SmurfMissions** (Junction)
- SmurfId (PK/FK, int)
- MissionId (PK/FK, int)
- AssignedDate (datetime2)
- Status (nvarchar(30), NOT NULL)

---

## Sample Connection Strings

**SQL Server LocalDB:**
```
Server=(localdb)\mssqllocaldb;Database=SmurfGameDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

**SQL Server Express (if installed):**
```
Server=.\SQLEXPRESS;Database=SmurfGameDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

**Production SQL Server:**
```
Server=your_server;Database=SmurfGameDb;User Id=sa;Password=your_password;
```

---

## Verification

After running Update-Database:

1. Open **SQL Server Object Explorer** in Visual Studio
2. Expand **(localdb)\mssqllocaldb**
3. You should see the **SmurfGameDb** database with:
   - 7 tables (Villages, Smurfs, Missions, Items, Enemies, InventoryItems, SmurfMissions)
   - All foreign keys configured
   - All constraints applied

---

## Next Steps

? Database layer complete and migration-ready
? Run `Add-Migration InitialCreate`
? Run `Update-Database`
? Proceed to UserControl development

---

## Code Status

? All POCO classes created
? All Data Annotations applied
? DbContext fully configured with Fluent API
? All relationships properly defined
? All delete behaviors configured
? Code compiles without errors
? Ready for migration

---
