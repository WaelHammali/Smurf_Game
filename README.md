# SmurfGame - Mission Mini-Game (WinForms + EF Core)

This project is a mission-driven mini-game built with **C# WinForms** and **EF Core Code First**.

It includes:
- Multiple Smurfs (selection + stats)
- Real missions with progression
- Enemies with simple AI (patrol/chase)
- Collectibles
- Mission-based obstacles and map zones
- HUD + event log + minimap
- Database seeding for playable default data

---

## 1) Tech Stack

- **UI:** WinForms (.NET 10)
- **Data access:** EF Core (SQL Server LocalDB)
- **Architecture style:** Simple layered architecture
  - Presentation (Form + UserControls)
  - Controllers (game/mission logic)
  - Services (database and fallback data)
  - Data + Models (EF entities)

---

## 2) Project Architecture

### Presentation Layer
- `MainForm.cs` (logic):
  - Gameplay orchestration
  - Game loop timer
  - Collision checks (enemies/collectibles/zones)
  - HUD updates + status + event log
  - Minimap rendering
- `MainForm.Designer.cs` (UI layout):
  - Top bar, game area, right-side panels, bottom status bar
  - Smurf selection panel
  - Mission panel
  - Testing buttons panel
  - Event log panel
  - Minimap panel
- `Controls/SmurfUC.cs`:
  - Player movement and direction sprites
  - 4-direction image switching
  - Movement bounds + obstacle collision
- `Controls/EnemyUC.cs`:
  - Enemy visual + simple AI behavior
  - Animated enemy frames with PNG fallback
- `Controls/CollectibleUC.cs`:
  - Collectible item visual object

### Controllers Layer
- `Controllers/GameController.cs`:
  - Current Smurf state
  - Start/Stop game
  - XP / level / health updates
  - Core game events
- `Controllers/MissionController.cs`:
  - Active mission state
  - Mission progress updates (enemy/item/zone)
  - Mission completion events

### Services Layer
- `Services/SmurfService.cs`:
  - Load Smurfs from DB
  - Provide playable Smurf stats (strength/speed/ability)
  - Fallback Smurf list if DB empty
- `Services/MissionService.cs`:
  - Load Smurf missions
  - Build runtime mission objectives
  - Mark mission complete in DB
- `Services/EnemyService.cs`:
  - Load enemies for selected mission
  - Fallback enemies if mission has none

### Data + Helpers
- `Data/SmurfGameContext.cs`: EF Core DbContext + relationships
- `Data/SmurfGameSeeder.cs`: seed initial playable data at startup
- `Helpers/MissionMapBuilder.cs`: mission-specific map generation
- `Utils/Direction.cs`: movement directions
- `Utils/MissionObjectiveType.cs`: mission objective enum
- `Utils/ZoneDefinition.cs`: map zone definition

---

## 3) Gameplay Flow

1. App starts
2. `Program.cs` creates DI container and DbContext
3. `SmurfGameSeeder` runs:
   - applies migrations
   - ensures villages/smurfs/missions/enemies/items/assignments exist
4. Player selects Smurf
5. Missions load for selected Smurf
6. Start mission:
   - map + obstacles + zones generated
   - enemies and collectibles spawned
7. During game loop:
   - enemies move (patrol/chase)
   - player collides with enemies => health drops
   - player picks collectibles => mission progress updates
   - entering target zone updates mission progress
8. Mission complete:
   - reward XP
   - update status/UI/log
   - persist completion in DB

---

## 4) EF Core Entities (Important for validation)

## Main Entities

### `Village`
Represents a village that contains Smurfs.
- Key fields: `VillageId`, `Name`, `Location`, `Capacity`
- Relation: `Village (1) -> (N) Smurf`

### `Smurf`
Playable character stored in DB.
- Key fields: `SmurfId`, `Name`, `Role`, `Level`, `Experience`, `Health`, `IsLeader`, `VillageId`
- Relations:
  - belongs to one `Village`
  - linked to many `Mission` via `SmurfMission`
  - linked to many `Item` via `InventoryItem`

### `Mission`
Mission definition.
- Key fields: `MissionId`, `Title`, `Description`, `Difficulty`, `RewardXp`, `IsCompleted`
- Relations:
  - has many `Enemy`
  - linked to many `Smurf` via `SmurfMission`

### `Enemy`
Enemy tied to a mission.
- Key fields: `EnemyId`, `Name`, `Strength`, `Health`, `Zone`, `MissionId`
- Relation: `Mission (1) -> (N) Enemy`

### `Item`
Inventory/collectible item model.
- Key fields: `ItemId`, `Name`, `Type`, `Value`, `Rarity`
- Relation: linked to Smurfs via `InventoryItem`

## Junction Entities (Many-to-Many)

### `SmurfMission`
Join table between `Smurf` and `Mission`.
- Composite key: `(SmurfId, MissionId)`
- Extra fields: `AssignedDate`, `Status`
- This is where mission assignment state per Smurf is stored.

### `InventoryItem`
Join table between `Smurf` and `Item`.
- Composite key: `(SmurfId, ItemId)`
- Extra field: `Quantity`

---

## 5) EF Core Relationship Configuration (`SmurfGameContext`)

Configured in `OnModelCreating`:
- Composite keys:
  - `InventoryItem`: `{ SmurfId, ItemId }`
  - `SmurfMission`: `{ SmurfId, MissionId }`
- `Smurf -> Village`: `DeleteBehavior.Restrict`
- Junctions typically cascade on delete for child links
- `Enemy -> Mission`: cascade delete

This ensures referential integrity and clear many-to-many modeling.

---

## 6) Database Seeding

`Data/SmurfGameSeeder.cs` ensures the game is always playable:
- Creates village if none exists
- Creates a starter Smurf (Papa Smurf) if needed
- Creates missions and enemies if missing
- Assigns missions to Smurf
- Creates starter items/inventory

This prevents “empty database” issues during demo/testing.

---

## 7) UI / HUD Overview

HUD shows real-time values:
- Smurf name, role, level, XP, health
- Strength, speed, special ability
- Current mission and mission progress
- Enemies remaining, collectibles remaining
- Current zone

Additional UI blocks:
- Top bar: current selected Smurf + mission
- Right panels: selection, missions, testing actions
- Event log: timeline of important game events
- Minimap: zones + player + enemies + mission target zone

---

## 8) Mission Progress Tracking (How to verify)

Mission progression updates via:
- `MissionController.RegisterEnemyDefeat()`
- `MissionController.RegisterCollectiblePickup()`
- `MissionController.RegisterZoneReached(zone)`

You can verify updates in:
- `lblHudMissionProgress`
- `lblHudEnemiesLeft`
- `lblHudCollectiblesLeft`
- event log (`txtEventLog`)
- mission status text in top bar

---

## 9) Controls and Test Actions

Gameplay controls:
- Arrow keys: move Smurf
- Space: attack nearest enemy

Testing panel buttons:
- Add XP
- Heal
- Take Damage
- Spawn Enemies
- Spawn Collectibles
- Complete/Reset Mission
- Reset Position

Useful for validation demo.

---

## 10) Sprite/Image Loading Strategy

### Smurf sprites
`SmurfUC` loads in this order:
1. Resources
2. Local files (`Images/...png`)
3. fallback placeholders

### Enemy sprites
`EnemyUC` attempts animated frames:
- `enemy_<zone>_1.png`, `enemy_<zone>_2.png`
- fallback generic names
- fallback generated placeholder if missing

This makes the app resilient even if some assets are absent.

---

## 11) Key Files (Quick Reference)

- `Program.cs` -> startup + DI + seeding
- `MainForm.cs` -> game logic runtime
- `MainForm.Designer.cs` -> UI structure + styling
- `Controls/SmurfUC.cs` -> player movement/sprites
- `Controls/EnemyUC.cs` -> enemy behavior/animation
- `Controllers/GameController.cs` -> game state + stats
- `Controllers/MissionController.cs` -> mission progression
- `Services/*.cs` -> data loading and persistence
- `Data/SmurfGameContext.cs` -> EF model config
- `Data/SmurfGameSeeder.cs` -> initial data

---

## 12) Run Instructions

1. Build solution
2. Run application
3. Select Smurf and click `Load Selected Smurf`
4. Click `Load` in Missions panel
5. Select mission and click `Start`
6. Move and complete objective

---

## 13) What to say in project validation

- “The project uses WinForms for UI and EF Core Code First for persistence.”
- “I separated responsibilities into UI, controllers, services, and data models.”
- “Mission progression is event-driven and updates HUD + log live.”
- “Map and obstacles are mission-dependent through a builder.”
- “Database seeding guarantees playable data even on first run.”
- “Entity relationships include two many-to-many junction tables with composite keys.”

---

## 14) Future Improvements (optional)

- Enemy health bars
- Better pathfinding (A*)
- Save/load full mission runtime state
- Inventory screen and item effects
- Sound FX and background music

---

If you want, I can also generate a **one-page oral defense sheet** (`VALIDATION_NOTES.md`) in French with likely jury questions + ready-to-say answers.
