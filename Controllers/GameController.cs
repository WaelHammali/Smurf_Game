using SmurfGame.Controls;
using SmurfGame.Utils;
using SmurfGame.ViewModels;

namespace SmurfGame.Controllers
{
    /// <summary>
    /// GameController - Manages overall game state, logic, and events
    /// Handles game lifecycle, collisions, missions, and level progression
    /// </summary>
    public class GameController
    {
        // Game state
        private bool _isGameRunning = false;
        private bool _isGamePaused = false;
        private SmurfViewModel _currentSmurf;
        private SmurfUC _smurfControl;

        // Game events for UI updates
        public event EventHandler<SmurfViewModel>? OnSmurfLoaded;
        public event EventHandler<string>? OnGameStatusChanged;
        public event EventHandler<SmurfViewModel>? OnSmurfStatsChanged;
        public event EventHandler<string>? OnCollisionDetected;
        public event EventHandler<string>? OnMissionUpdate;

        public GameController()
        {
            _currentSmurf = null;
            _smurfControl = null;
        }

        // ==================== Game State Management ====================

        /// <summary>
        /// Initialize game with a Smurf and control
        /// </summary>
        public void InitializeGame(SmurfViewModel smurf, SmurfUC smurfControl)
        {
            if (smurf == null || smurfControl == null)
                throw new ArgumentNullException("Smurf and SmurfControl cannot be null");

            _currentSmurf = smurf;
            _smurfControl = smurfControl;
            _isGameRunning = false;
            _isGamePaused = false;

            OnSmurfLoaded?.Invoke(this, smurf);
            OnGameStatusChanged?.Invoke(this, "Game initialized");
        }

        /// <summary>
        /// Start the game
        /// </summary>
        public void StartGame()
        {
            if (_currentSmurf == null)
            {
                OnGameStatusChanged?.Invoke(this, "Cannot start game: No Smurf loaded");
                return;
            }

            _isGameRunning = true;
            _isGamePaused = false;
            _smurfControl.ResetPosition();
            OnGameStatusChanged?.Invoke(this, $"Game started with {_currentSmurf.Name}");
        }

        /// <summary>
        /// Pause the game
        /// </summary>
        public void PauseGame()
        {
            if (!_isGameRunning) return;
            
            _isGamePaused = true;
            OnGameStatusChanged?.Invoke(this, "Game paused");
        }

        /// <summary>
        /// Resume the game
        /// </summary>
        public void ResumeGame()
        {
            if (!_isGameRunning || !_isGamePaused) return;
            
            _isGamePaused = false;
            OnGameStatusChanged?.Invoke(this, "Game resumed");
        }

        /// <summary>
        /// Stop the game
        /// </summary>
        public void StopGame()
        {
            _isGameRunning = false;
            _isGamePaused = false;
            OnGameStatusChanged?.Invoke(this, "Game stopped");
        }

        // ==================== Game State Properties ====================

        /// <summary>
        /// Get current game running status
        /// </summary>
        public bool IsGameRunning => _isGameRunning;

        /// <summary>
        /// Get current game paused status
        /// </summary>
        public bool IsGamePaused => _isGamePaused;

        /// <summary>
        /// Get current Smurf
        /// </summary>
        public SmurfViewModel CurrentSmurf => _currentSmurf;

        // ==================== Smurf Stats Management ====================

        /// <summary>
        /// Update Smurf experience and trigger level up if needed
        /// </summary>
        public void AddExperience(int xpAmount)
        {
            if (_currentSmurf == null) return;

            _currentSmurf.Experience += xpAmount;

            // Level up logic: 100 XP per level
            while (_currentSmurf.Experience >= 100 && _currentSmurf.Level < 100)
            {
                _currentSmurf.Experience -= 100;
                _currentSmurf.Level++;
                OnGameStatusChanged?.Invoke(this, $"Level up! Now level {_currentSmurf.Level}");
            }

            OnSmurfStatsChanged?.Invoke(this, _currentSmurf);
        }

        /// <summary>
        /// Deal damage to Smurf
        /// </summary>
        public void DealDamage(int damageAmount)
        {
            if (_currentSmurf == null) return;

            _currentSmurf.Health = Math.Max(0, _currentSmurf.Health - damageAmount);
            OnSmurfStatsChanged?.Invoke(this, _currentSmurf);

            if (_currentSmurf.Health <= 0)
            {
                OnGameStatusChanged?.Invoke(this, $"{_currentSmurf.Name} has been defeated!");
                StopGame();
            }
        }

        /// <summary>
        /// Heal Smurf
        /// </summary>
        public void Heal(int healAmount)
        {
            if (_currentSmurf == null) return;

            _currentSmurf.Health = Math.Min(100, _currentSmurf.Health + healAmount);
            OnSmurfStatsChanged?.Invoke(this, _currentSmurf);
        }

        /// <summary>
        /// Reset Smurf health to maximum
        /// </summary>
        public void FullHeal()
        {
            if (_currentSmurf == null) return;

            _currentSmurf.Health = 100;
            OnSmurfStatsChanged?.Invoke(this, _currentSmurf);
        }

        // ==================== Collision Detection ====================

        /// <summary>
        /// Check collision between Smurf and a point/area
        /// </summary>
        public bool CheckCollision(Rectangle area)
        {
            if (_smurfControl == null) return false;
            return _smurfControl.Bounds.IntersectsWith(area);
        }

        /// <summary>
        /// Check if Smurf is within game bounds
        /// </summary>
        public bool IsWithinBounds(int x, int y, int width, int height, Rectangle gameBounds)
        {
            Rectangle smurfRect = new Rectangle(x, y, width, height);
            return gameBounds.Contains(smurfRect);
        }

        /// <summary>
        /// Handle collision event (for enemies, obstacles, etc.)
        /// </summary>
        public void HandleCollision(string collisionType)
        {
            OnCollisionDetected?.Invoke(this, collisionType);

            switch (collisionType.ToLower())
            {
                case "enemy":
                    DealDamage(10);
                    break;
                case "trap":
                    DealDamage(5);
                    break;
                case "potion":
                    Heal(20);
                    break;
            }
        }

        // ==================== Mission Management ====================

        /// <summary>
        /// Complete a mission and award experience
        /// </summary>
        public void CompleteMission(string missionName, int rewardXp)
        {
            if (!_isGameRunning) return;

            AddExperience(rewardXp);
            OnMissionUpdate?.Invoke(this, $"Mission completed: {missionName} (+{rewardXp} XP)");
        }

        /// <summary>
        /// Fail a mission
        /// </summary>
        public void FailMission(string missionName)
        {
            OnMissionUpdate?.Invoke(this, $"Mission failed: {missionName}");
        }

        /// <summary>
        /// Start a new mission
        /// </summary>
        public void StartMission(string missionName, int difficulty)
        {
            OnMissionUpdate?.Invoke(this, $"Mission started: {missionName} (Difficulty: {difficulty})");
        }

        // ==================== Utility Methods ====================

        /// <summary>
        /// Get Smurf direction as string
        /// </summary>
        public string GetSmurfDirection()
        {
            if (_smurfControl == null) return "Unknown";
            return _smurfControl.CurrentDirection.ToString();
        }

        /// <summary>
        /// Get Smurf position
        /// </summary>
        public Point GetSmurfPosition()
        {
            if (_smurfControl == null) return Point.Empty;
            return _smurfControl.Location;
        }

        /// <summary>
        /// Reset game state
        /// </summary>
        public void ResetGame()
        {
            StopGame();
            if (_smurfControl != null)
                _smurfControl.ResetPosition();
            if (_currentSmurf != null)
                _currentSmurf.Health = 100;
        }
    }
}
