# SmurfGame - Clean Architecture Quick Reference

## ??? Architecture at a Glance

```
???????????????????????????????????????????????????????????????????
?                      PRESENTATION LAYER                         ?
?                         MainForm.cs                             ?
?              (UI display & user interaction only)               ?
???????????????????????????????????????????????????????????????????
                       ?
                       ? Uses
                       ?
???????????????????????????????????????????????????????????????????
?                    BUSINESS LOGIC LAYER                         ?
?                  GameController.cs                              ?
?         (Game state, logic, collision, missions)                ?
???????????????????????????????????????????????????????????????????
                       ?
                       ? Uses
                       ?
???????????????????????????????????????????????????????????????????
?                     SERVICE LAYER                               ?
?                 SmurfService.cs                                 ?
?            (Database operations via async/await)                ?
???????????????????????????????????????????????????????????????????
                       ?
                       ? Uses
                       ?
???????????????????????????????????????????????????????????????????
?                      DATA LAYER                                 ?
?           SmurfGameContext (EF Core)                            ?
?                   (Database)                                    ?
???????????????????????????????????????????????????????????????????
```

---

## ?? Component Responsibilities

| Component | File | Responsibility | Scope |
|-----------|------|---|---|
| **MainForm** | `MainForm.cs` | UI display & user interaction | Presentation |
| **GameController** | `Controllers/GameController.cs` | Game state & logic | Business Logic |
| **SmurfService** | `Services/SmurfService.cs` | Database operations | Data Access |
| **SmurfUC** | `Controls/SmurfUC.cs` | Drawing & movement input | UI Component |
| **SmurfViewModel** | `ViewModels/SmurfViewModel.cs` | Data transfer object | Data Model |

---

## ?? Data Flow Patterns

### Pattern 1: Load Smurf from Database
```
User clicks "Load Smurf"
    ?
MainForm.BtnLoadSmurf_Click()
    ?
SmurfService.LoadFirstSmurfAsync()
    ? (async)
EF Core queries Smurf table
    ?
SmurfService returns SmurfViewModel
    ?
GameController.InitializeGame()
    ?
Raise event: OnSmurfLoaded
    ?
MainForm.DisplaySmurfInfo() updates UI
```

### Pattern 2: Add Experience
```
Game logic adds XP
    ?
GameController.AddExperience(50)
    ?
Update _currentSmurf.Experience
    ?
Check if Experience >= 100
    ?? Yes: Level up & reduce Experience
    ?? No: Continue
    ?
Raise event: OnSmurfStatsChanged
    ?
MainForm.DisplaySmurfInfo() updates labels
    ?
(Optional) SmurfService.AddExperienceAsync() saves to DB
```

### Pattern 3: Detect Collision
```
Game loop detects collision
    ?
GameController.HandleCollision("enemy")
    ?
Raise event: OnCollisionDetected
    ?
Call GameController.DealDamage(10)
    ?
Update _currentSmurf.Health
    ?
Raise event: OnSmurfStatsChanged
    ?
MainForm.DisplaySmurfInfo() updates Health label
```

---

## ?? Key Design Decisions

### 1. Async/Await in SmurfService
```csharp
// All database operations are async
public async Task<SmurfViewModel?> LoadFirstSmurfAsync()
{
    var smurf = await _context.Smurfs.FirstOrDefaultAsync();
    return MapToViewModel(smurf);
}
```
**Why?** Non-blocking UI, better responsiveness

### 2. Events in GameController
```csharp
public event EventHandler<SmurfViewModel>? OnSmurfStatsChanged;

// Raise when stats change
OnSmurfStatsChanged?.Invoke(this, _currentSmurf);
```
**Why?** Loose coupling between GameController and MainForm

### 3. SmurfUC Only Handles Input
```csharp
// SmurfUC only responds to keyboard
public bool HandleKeyInput(Keys keyData)
{
    // Movement logic only
    // No game state, no database
}
```
**Why?** Reusability, easy to test

### 4. Service Layer Abstracts Database
```csharp
// MainForm never touches DbContext directly
var smurf = await _smurfService.LoadFirstSmurfAsync();
```
**Why?** Easy to swap database implementation

---

## ??? Common Tasks

### Task: Add a damage method to GameController
```csharp
// 1. Add method to GameController
public void DealDamage(int amount)
{
    if (_currentSmurf == null) return;
    _currentSmurf.Health = Math.Max(0, _currentSmurf.Health - amount);
    OnSmurfStatsChanged?.Invoke(this, _currentSmurf);
}

// 2. Call from game logic
_gameController.DealDamage(10);

// 3. MainForm automatically updates via event
```

### Task: Save Smurf to database
```csharp
// In MainForm or elsewhere
await _smurfService.SaveSmurfAsync(_gameController.CurrentSmurf);
```

### Task: Get Smurf's missions
```csharp
// Get from service
var missions = await _smurfService.GetSmurfMissionsAsync(smurfId);
```

### Task: Complete a mission
```csharp
// GameController handles the logic
_gameController.CompleteMission("Defeat Boss", 500);
// This adds XP, triggers level up if needed, and raises events
```

---

## ?? Important Rules

### ? Don't:
- Call database from MainForm directly
- Put database logic in GameController
- Put game logic in SmurfUC
- Make synchronous database calls (use async/await)

### ? Do:
- Use SmurfService for all database operations
- Use GameController for all game logic
- Use events to update UI from GameController
- Use async/await for database operations
- Keep SmurfUC focused on movement/display

---

## ?? Testing Example

```csharp
// Easy to test GameController without UI
[TestClass]
public class GameControllerTests
{
    [TestMethod]
    public void TestDamage()
    {
        var controller = new GameController();
        var smurf = new SmurfViewModel("Test", "Warrior", 1, 0, 100);
        var control = new SmurfUC();
        
        controller.InitializeGame(smurf, control);
        controller.DealDamage(25);
        
        Assert.AreEqual(75, controller.CurrentSmurf.Health);
    }
}
```

---

## ?? Scaling Example

### Adding Inventory Feature
```
1. Create InventoryService (like SmurfService)
   ?? LoadInventoryAsync()
   ?? AddItemAsync()
   ?? RemoveItemAsync()

2. Add methods to GameController
   ?? CollectItem(itemId)
   ?? UseItem(itemId)
   ?? Event: OnItemCollected

3. Update MainForm
   ?? Add InventoryPanel
   ?? Subscribe to OnItemCollected
   ?? Display inventory
```

---

## ?? File References

```
Services/SmurfService.cs
?? LoadSmurfByIdAsync()
?? LoadFirstSmurfAsync()
?? LoadAllSmurfsAsync()
?? SaveSmurfAsync()
?? AddExperienceAsync()
?? UpdateHealthAsync()
?? GetSmurfInventoryAsync()
?? GetSmurfMissionsAsync()

Controllers/GameController.cs
?? InitializeGame()
?? StartGame()
?? StopGame()
?? AddExperience()
?? DealDamage()
?? HandleCollision()
?? CompleteMission()
?? Events: OnSmurfLoaded, OnGameStatusChanged, etc.

Controls/SmurfUC.cs
?? MoveUp()
?? MoveDown()
?? MoveLeft()
?? MoveRight()
?? ResetPosition()
?? HandleKeyInput()
?? Properties: MovementSpeed, CurrentDirection

MainForm.cs
?? InitializeServices()
?? SubscribeToGameEvents()
?? BtnLoadSmurf_Click()
?? BtnStartGame_Click()
?? BtnShowMissions_Click()
?? DisplaySmurfInfo()
```

---

## ?? You're Ready!

Your SmurfGame now has:
? Clean architecture
? Separated concerns
? Testable components
? Event-driven updates
? Async database operations
? Scalable design

Start building! ??
