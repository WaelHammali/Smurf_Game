# SmurfGame - Getting Started Guide

## ?? Quick Start (5 minutes)

### Step 1: Setup Database (2 minutes)

Open **Package Manager Console** (Tools ? NuGet Package Manager ? Package Manager Console)

```powershell
Add-Migration InitialCreate
Update-Database
```

? Database is ready!

---

### Step 2: Run the Game (1 minute)

Press **F5** or click **Start**

? MainForm opens!

---

### Step 3: Play (2 minutes)

1. Click **"Load Smurf"** button
2. Click **"Start Game"** button
3. Press **Arrow Keys** to move
4. Click **"Show Missions"** to see missions

? You're playing!

---

## ?? Project Overview

```
Your SmurfGame has these layers:

???????????????????????????????????????
? PRESENTATION (MainForm, SmurfUC)   ?
?          UI & Drawing               ?
???????????????????????????????????????
? BUSINESS LOGIC (GameController)    ?
?       Game State & Events           ?
???????????????????????????????????????
? SERVICES (SmurfService)             ?
?     Database Operations             ?
???????????????????????????????????????
? DATA (DbContext, Models)            ?
?        SQL Server LocalDB           ?
???????????????????????????????????????
```

---

## ?? Current Features

? Load Smurf from database
? Display stats (Name, Level, Experience, Health)
? Move with arrow keys (4 directions)
? Boundary collision prevention
? Game state management
? Mission count display
? Event system for UI updates

---

## ?? Documentation Map

| Document | Read When | Purpose |
|----------|-----------|---------|
| **ARCHITECTURE.md** | Want to understand design | How layers work together |
| **FRONTEND_GUIDE.md** | Want to understand UI | MainForm, SmurfUC details |
| **IMPLEMENTATION_EXAMPLES.md** | Want to add features | Real code examples |
| **VISUAL_GUIDE.md** | Want visual diagrams | ASCII art explanations |
| **EF_CORE_SETUP_GUIDE.md** | Database issues | Database configuration |
| **PROJECT_SUMMARY.md** | Need overview | Complete summary |

---

## ??? Common Tasks

### Task 1: Change Smurf Movement Speed
```csharp
// In MainForm, after LoadSmurfFromDatabase()
_smurfControl.MovementSpeed = 15; // Default is 10
```

### Task 2: Change Game Window Size
```csharp
// In MainForm.InitializeForm()
this.Size = new Size(1000, 700); // Default is 800x600
```

### Task 3: Add a Test Smurf to Database
```csharp
// In a method in MainForm
var context = Program.ServiceProvider.GetRequiredService<SmurfGameContext>();
var newSmurf = new Smurf
{
    Name = "Brainy Smurf",
    Role = "Scholar",
    Level = 5,
    Experience = 250,
    Health = 100,
    IsLeader = false,
    VillageId = 1 // Adjust based on villages in DB
};
context.Smurfs.Add(newSmurf);
await context.SaveChangesAsync();
```

### Task 4: Listen to Smurf Stats Changes
```csharp
// In MainForm.SubscribeToGameEvents()
_gameController.OnSmurfStatsChanged += (s, smurf) =>
{
    MessageBox.Show($"Health: {smurf.Health}", "Stats Changed");
};
```

### Task 5: Trigger Game Over When Health Reaches 0
```csharp
// Already implemented in GameController!
// DealDamage() method checks if health <= 0
// If yes: calls StopGame()
```

---

## ?? Testing the Game

### Manual Testing Checklist

- [ ] Load a Smurf - Stats display correctly?
- [ ] Start game - Focus moves to game area?
- [ ] Move up - Smurf moves up and shows blue sprite?
- [ ] Move down - Smurf moves down and shows red sprite?
- [ ] Move left - Smurf moves left and shows green sprite?
- [ ] Move right - Smurf moves right and shows yellow sprite?
- [ ] Move to edge - Can't move beyond boundary?
- [ ] Click Show Missions - Shows mission count?
- [ ] Load different Smurf - Stats update?

---

## ?? Troubleshooting

### Problem: "Unable to create DbContext" error
**Solution:** Run migrations:
```powershell
Add-Migration InitialCreate
Update-Database
```

### Problem: Arrow keys don't work
**Solution:** Ensure:
1. MainForm.KeyPreview = true ?
2. Click "Start Game" first ?
3. SmurfUC has focus ?

### Problem: Database connection fails
**Solution:** Check:
1. LocalDB is installed (Part of Visual Studio)
2. Connection string in Program.cs is correct
3. Run as Administrator if needed

### Problem: No Smurfs in database
**Solution:** 
1. Check that Update-Database ran successfully
2. Add test data via SQL Server Object Explorer
3. Or use demo Smurf (auto-fallback)

---

## ?? Architecture Quick Reference

### When to modify each layer:

**MainForm (UI)**
- Add/remove buttons
- Change layout
- Display new information
- Handle user clicks

**GameController (Logic)**
- Add game rules
- Change collision behavior
- Add new events
- Modify experience system

**SmurfService (Database)**
- Add new queries
- Modify how data is saved
- Change data mapping
- Add batch operations

**DbContext (Models)**
- Add new entities
- Change relationships
- Add new properties
- Modify migrations

---

## ?? Next Feature Ideas

### Easy (Start here)
- [ ] Change sprite colors
- [ ] Adjust movement speed
- [ ] Add sound effects
- [ ] Display Smurf position coordinates

### Medium
- [ ] Add enemy characters
- [ ] Implement collision detection
- [ ] Create inventory UI
- [ ] Add level progression display

### Hard
- [ ] Implement A* pathfinding for enemies
- [ ] Create animated sprite movement
- [ ] Build mission system UI
- [ ] Add multiplayer support

See **IMPLEMENTATION_EXAMPLES.md** for detailed code!

---

## ?? Code Style Guide

The project follows these conventions:

### Naming
```csharp
// Classes: PascalCase
public class SmurfService { }

// Methods: PascalCase
public async Task<Smurf> LoadSmurfAsync() { }

// Properties: PascalCase
public int Health { get; set; }

// Local variables: camelCase
private int _health = 100;
public int Health { get => _health; }

// Constants: UPPER_SNAKE_CASE
private const int MAX_HEALTH = 100;
```

### Async/Await
```csharp
// Always use async for database
public async Task<SmurfViewModel> LoadAsync() { }

// Await all async calls
var smurf = await _service.LoadAsync();

// Don't use .Result (blocks UI)
// ? var smurf = _service.LoadAsync().Result; // BAD
// ? var smurf = await _service.LoadAsync(); // GOOD
```

### Comments
```csharp
// Use XML docs for public methods
/// <summary>
/// Load Smurf from database
/// </summary>
/// <returns>SmurfViewModel or null if not found</returns>
public async Task<SmurfViewModel> LoadAsync() { }

// Use // for inline comments
int health = 100; // Current health points
```

---

## ?? File Organization

```
SmurfGame/
??? Models/          ? Database entities
??? Data/            ? DbContext
??? Services/        ? Database operations
??? Controllers/     ? Game logic
??? Controls/        ? UI components
??? ViewModels/      ? Data for UI
??? Utils/           ? Helper classes
??? MainForm.cs      ? Main window
??? Program.cs       ? Entry point
??? Documentation/   ? Guides (this folder)
    ??? ARCHITECTURE.md
    ??? FRONTEND_GUIDE.md
    ??? IMPLEMENTATION_EXAMPLES.md
    ??? PROJECT_SUMMARY.md
    ??? VISUAL_GUIDE.md
    ??? EF_CORE_SETUP_GUIDE.md
    ??? GETTING_STARTED.md (this file)
```

---

## ?? Learning Paths

### Path 1: Understand the Architecture (30 min)
1. Read: ARCHITECTURE.md
2. Read: VISUAL_GUIDE.md
3. Skim: Code comments in controllers

### Path 2: Add a Feature (1 hour)
1. Pick a feature from IMPLEMENTATION_EXAMPLES.md
2. Copy the code
3. Integrate into your game
4. Test it works

### Path 3: Deep Dive Database (45 min)
1. Read: EF_CORE_SETUP_GUIDE.md
2. View: Models in Models/ folder
3. Explore: SmurfGameContext.cs
4. Try: Add new migration

---

## ?? Key Classes to Know

### MainForm.cs (The Window)
```csharp
- InitializeServices()      // Create services
- InitializeForm()          // Create UI
- SubscribeToGameEvents()   // Listen for events
- BtnLoadSmurf_Click()      // Load button
- BtnStartGame_Click()      // Start button
```

### GameController.cs (The Brain)
```csharp
- StartGame()               // Begin playing
- AddExperience(xp)         // Gain XP
- DealDamage(dmg)           // Take damage
- HandleCollision(type)     // Hit something
- Events (OnSmurfLoaded, etc)
```

### SmurfService.cs (The Database)
```csharp
- LoadFirstSmurfAsync()     // Get a Smurf
- SaveSmurfAsync()          // Save changes
- AddExperienceAsync()      // Add XP
- GetSmurfInventoryAsync()  // Get items
```

### SmurfUC.cs (The Graphics)
```csharp
- MoveUp/Down/Left/Right()  // Movement
- HandleKeyInput()          // Keyboard
- ResetPosition()           // Go home
```

---

## ?? Tips & Tricks

### Tip 1: Use async/await
```csharp
// Load without blocking
var smurf = await _service.LoadFirstSmurfAsync();
DisplaySmurfInfo(smurf);
```

### Tip 2: Listen to events
```csharp
_gameController.OnSmurfStatsChanged += (s, smurf) =>
{
    // Update UI automatically
    lblHealth.Text = smurf.Health.ToString();
};
```

### Tip 3: Use the fallback demo
```csharp
// If no Smurf in DB, uses demo Smurf
// Perfect for testing without data
```

### Tip 4: Check IsGameRunning
```csharp
if (_gameController.IsGameRunning)
{
    // Only allow certain actions during game
}
```

### Tip 5: Unplug database for testing
```csharp
// Comment out database calls to test UI only
// var smurf = new SmurfViewModel("Test", "Warrior", 1, 0, 100);
// _gameController.InitializeGame(smurf, _smurfControl);
```

---

## ?? Success Checklist

- [ ] Database migrations work
- [ ] Game loads without errors
- [ ] Load button loads a Smurf
- [ ] Start button initializes game
- [ ] Arrow keys move Smurf
- [ ] Stats update correctly
- [ ] Read ARCHITECTURE.md
- [ ] Understand 4 layers
- [ ] Know where to modify for new features

---

## ?? Get Help

### Step 1: Check the documentation
- ARCHITECTURE.md - How it's structured
- IMPLEMENTATION_EXAMPLES.md - Example code

### Step 2: Check the code comments
- Read the XML doc comments
- Read the inline comments
- Understand the flow

### Step 3: Debug
- Add MessageBox for testing
- Use Debug.WriteLine()
- Check Event Viewer for database errors

### Step 4: Search
- Search for similar code in project
- Look at how existing features work
- Copy and modify

---

## ?? You're Ready!

You now have:
- ? Professional architecture
- ? Working game foundation
- ? Database integration
- ? Event system
- ? Extensible design
- ? Clean code
- ? Great documentation

**Time to build something awesome!** ??

Happy coding! ??
