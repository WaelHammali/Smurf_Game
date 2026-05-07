# SmurfGame - Implementation Examples

## Real-World Usage Patterns

These examples show how to build features using the clean architecture.

---

## Example 1: Implementing an Enemy System

### Step 1: Create EnemyService
```csharp
// Services/EnemyService.cs
public class EnemyService
{
    private readonly SmurfGameContext _context;

    public EnemyService(SmurfGameContext context)
    {
        _context = context;
    }

    public async Task<List<Enemy>> GetMissionEnemiesAsync(int missionId)
    {
        return await _context.Enemies
            .Where(e => e.MissionId == missionId)
            .ToListAsync();
    }

    public async Task<Enemy?> GetEnemyByIdAsync(int enemyId)
    {
        return await _context.Enemies.FindAsync(enemyId);
    }

    public async Task<int> UpdateEnemyHealthAsync(int enemyId, int newHealth)
    {
        var enemy = await _context.Enemies.FindAsync(enemyId);
        if (enemy == null) return 0;

        enemy.Health = Math.Max(0, newHealth);
        await _context.SaveChangesAsync();
        return enemy.Health;
    }
}
```

### Step 2: Create EnemyUC (UserControl for enemy)
```csharp
// Controls/EnemyUC.cs
public class EnemyUC : UserControl
{
    private int _enemyId;
    private int _health;
    private PictureBox pbEnemy;

    public EnemyUC(int enemyId, string enemyName, int health)
    {
        _enemyId = enemyId;
        _health = health;

        pbEnemy = new PictureBox
        {
            Location = new Point(0, 0),
            Size = new Size(32, 32),
            BackColor = Color.Purple,
            SizeMode = PictureBoxSizeMode.StretchImage
        };
        this.Controls.Add(pbEnemy);
        this.Size = new Size(32, 32);
    }

    public int Health => _health;
    public int EnemyId => _enemyId;

    public void TakeDamage(int damageAmount)
    {
        _health = Math.Max(0, _health - damageAmount);
    }
}
```

### Step 3: Extend GameController
```csharp
// In GameController
public class GameController
{
    private List<EnemyUC> _enemyControls = new();

    public event EventHandler<string>? OnEnemyDefeated;

    public void SpawnEnemy(EnemyUC enemy)
    {
        _enemyControls.Add(enemy);
    }

    public bool AttackEnemy(EnemyUC enemy, int damageAmount)
    {
        if (!_isGameRunning) return false;

        enemy.TakeDamage(damageAmount);
        
        if (enemy.Health <= 0)
        {
            _enemyControls.Remove(enemy);
            OnEnemyDefeated?.Invoke(this, $"Enemy defeated!");
            AddExperience(50); // Reward for defeating enemy
            return true;
        }
        return false;
    }

    public List<EnemyUC> GetNearbyEnemies(int range)
    {
        if (_smurfControl == null) return new();
        
        var smurfPos = _smurfControl.Location;
        return _enemyControls
            .Where(e => Distance(smurfPos, e.Location) < range)
            .ToList();
    }

    private int Distance(Point p1, Point p2)
    {
        return (int)Math.Sqrt(
            Math.Pow(p1.X - p2.X, 2) + 
            Math.Pow(p1.Y - p2.Y, 2)
        );
    }
}
```

### Step 4: Update MainForm to use enemies
```csharp
// In MainForm
private EnemyService _enemyService;

private void InitializeServices()
{
    var context = Program.ServiceProvider.GetRequiredService<SmurfGameContext>();
    _smurfService = new SmurfService(context);
    _enemyService = new EnemyService(context);
    _gameController = new GameController();
}

private async void BtnStartGame_Click(object sender, EventArgs e)
{
    if (_gameController.CurrentSmurf == null)
    {
        MessageBox.Show("Load a Smurf first!", "No Smurf");
        return;
    }

    _gameController.StartGame();

    // Load enemies for first mission
    var enemies = await _enemyService.GetMissionEnemiesAsync(1);
    foreach (var enemy in enemies)
    {
        var enemyControl = new EnemyUC(enemy.EnemyId, enemy.Name, enemy.Health);
        enemyControl.Location = new Point(Random.Shared.Next(300, 400), Random.Shared.Next(100, 300));
        pnlGameArea.Controls.Add(enemyControl);
        _gameController.SpawnEnemy(enemyControl);
    }

    _smurfControl.Focus();
}

private void BtnAttackEnemy_Click(object sender, EventArgs e)
{
    var nearby = _gameController.GetNearbyEnemies(50);
    if (nearby.Count == 0)
    {
        MessageBox.Show("No enemies nearby!", "Attack");
        return;
    }

    var enemy = nearby.First();
    if (_gameController.AttackEnemy(enemy, 15))
    {
        pnlGameArea.Controls.Remove(enemy);
    }
}
```

---

## Example 2: Inventory System

### Step 1: Create InventoryService
```csharp
// Services/InventoryService.cs
public class InventoryService
{
    private readonly SmurfGameContext _context;

    public InventoryService(SmurfGameContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryItem>> GetInventoryAsync(int smurfId)
    {
        return await _context.InventoryItems
            .Where(ii => ii.SmurfId == smurfId)
            .Include(ii => ii.Item)
            .ToListAsync();
    }

    public async Task<bool> AddItemAsync(int smurfId, int itemId, int quantity)
    {
        var existing = await _context.InventoryItems
            .FirstOrDefaultAsync(ii => ii.SmurfId == smurfId && ii.ItemId == itemId);

        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            _context.InventoryItems.Add(new InventoryItem
            {
                SmurfId = smurfId,
                ItemId = itemId,
                Quantity = quantity
            });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveItemAsync(int smurfId, int itemId, int quantity)
    {
        var item = await _context.InventoryItems
            .FirstOrDefaultAsync(ii => ii.SmurfId == smurfId && ii.ItemId == itemId);

        if (item == null) return false;

        item.Quantity -= quantity;
        if (item.Quantity <= 0)
        {
            _context.InventoryItems.Remove(item);
        }

        await _context.SaveChangesAsync();
        return true;
    }
}
```

### Step 2: Extend GameController
```csharp
// In GameController
public event EventHandler<string>? OnItemUsed;

public void UsePotion()
{
    Heal(30);
    OnItemUsed?.Invoke(this, "Used Health Potion!");
}

public void UsePowerUp()
{
    _smurfControl.MovementSpeed = 20; // Faster for 5 seconds
    OnItemUsed?.Invoke(this, "Speed Boost!");
}
```

---

## Example 3: Mission System

### Step 1: Create MissionService
```csharp
// Services/MissionService.cs
public class MissionService
{
    private readonly SmurfGameContext _context;

    public MissionService(SmurfGameContext context)
    {
        _context = context;
    }

    public async Task<List<SmurfMission>> GetActiveMissionsAsync(int smurfId)
    {
        return await _context.SmurfMissions
            .Where(sm => sm.SmurfId == smurfId && sm.Status != "Completed")
            .Include(sm => sm.Mission)
            .ToListAsync();
    }

    public async Task<bool> CompleteMissionAsync(int smurfId, int missionId)
    {
        var mission = await _context.SmurfMissions
            .FirstOrDefaultAsync(sm => sm.SmurfId == smurfId && sm.MissionId == missionId);

        if (mission == null) return false;

        mission.Status = "Completed";
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> FailMissionAsync(int smurfId, int missionId)
    {
        var mission = await _context.SmurfMissions
            .FirstOrDefaultAsync(sm => sm.SmurfId == smurfId && sm.MissionId == missionId);

        if (mission == null) return false;

        mission.Status = "Failed";
        await _context.SaveChangesAsync();
        return true;
    }
}
```

### Step 2: Extend GameController
```csharp
// In GameController
private MissionService _missionService;

public async Task<int> CompleteMissionAsync(int missionId, int rewardXp)
{
    AddExperience(rewardXp);
    await _missionService.CompleteMissionAsync(_currentSmurf.SmurfId, missionId);
    OnMissionUpdate?.Invoke(this, $"Mission completed! +{rewardXp} XP");
    return _currentSmurf.Level;
}
```

---

## Example 4: Level Up Rewards

### Step 1: Add to GameController
```csharp
public class GameController
{
    public event EventHandler<int>? OnLevelUp;

    public void AddExperience(int xpAmount)
    {
        if (_currentSmurf == null) return;

        int oldLevel = _currentSmurf.Level;
        _currentSmurf.Experience += xpAmount;

        while (_currentSmurf.Experience >= 100 && _currentSmurf.Level < 100)
        {
            _currentSmurf.Experience -= 100;
            _currentSmurf.Level++;
        }

        // Fire level up event if level changed
        if (_currentSmurf.Level > oldLevel)
        {
            OnLevelUp?.Invoke(this, _currentSmurf.Level);
        }

        OnSmurfStatsChanged?.Invoke(this, _currentSmurf);
    }
}
```

### Step 2: Handle level up in MainForm
```csharp
// In MainForm
private void SubscribeToGameEvents()
{
    _gameController.OnLevelUp += (s, level) =>
    {
        MessageBox.Show($"Level Up! You are now level {level}", "Congratulations!");
        // Could spawn new enemies, unlock new abilities, etc.
    };
}
```

---

## Example 5: Persistence (Saving Game)

### Step 1: Add save method to GameController
```csharp
public class GameController
{
    private SmurfService _smurfService;

    public async Task<bool> SaveGameAsync()
    {
        if (_currentSmurf == null) return false;
        return await _smurfService.SaveSmurfAsync(_currentSmurf);
    }
}
```

### Step 2: Save on exit
```csharp
// In MainForm
protected override void OnFormClosing(FormClosingEventArgs e)
{
    // Save game before closing
    _ = _gameController.SaveGameAsync();
    base.OnFormClosing(e);
}
```

---

## Key Takeaways

? **Keep layers separated** - Services don't know about UI, Controllers don't know about database
? **Use events** - GameController raises events that MainForm listens to
? **Use async/await** - Database operations are async
? **Inject dependencies** - Services receive DbContext via constructor
? **Single responsibility** - Each class does one thing well

This clean architecture makes it easy to add features like enemies, inventory, missions, and saving without refactoring existing code!
