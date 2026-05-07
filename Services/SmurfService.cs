using SmurfGame.Data;
using SmurfGame.Models;
using SmurfGame.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace SmurfGame.Services
{
    /// <summary>
    /// SmurfService - Service layer for all Smurf-related database operations
    /// Handles loading, saving, and querying Smurf data
    /// </summary>
    public class SmurfService
    {
        private readonly SmurfGameContext _context;

        public SmurfService(SmurfGameContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Load a Smurf by ID from database
        /// </summary>
        public async Task<SmurfViewModel?> LoadSmurfByIdAsync(int smurfId)
        {
            try
            {
                var smurf = await _context.Smurfs
                    .Include(s => s.Village)
                    .Include(s => s.InventoryItems)
                    .Include(s => s.SmurfMissions)
                    .FirstOrDefaultAsync(s => s.SmurfId == smurfId);

                return smurf != null ? MapToViewModel(smurf) : null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading Smurf by ID: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Load the first Smurf from database (for demo purposes)
        /// </summary>
        public async Task<SmurfViewModel?> LoadFirstSmurfAsync()
        {
            try
            {
                var smurf = await _context.Smurfs
                    .Include(s => s.Village)
                    .Include(s => s.InventoryItems)
                    .Include(s => s.SmurfMissions)
                    .FirstOrDefaultAsync();

                return smurf != null ? MapToViewModel(smurf) : null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading first Smurf: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Load all Smurfs from database
        /// </summary>
        public async Task<List<SmurfViewModel>> LoadAllSmurfsAsync()
        {
            try
            {
                var smurfs = await _context.Smurfs
                    .Include(s => s.Village)
                    .Include(s => s.InventoryItems)
                    .ToListAsync();

                return smurfs.Select(MapToViewModel).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading all Smurfs: {ex.Message}");
                return new List<SmurfViewModel>();
            }
        }

        public async Task<List<PlayableSmurfViewModel>> GetPlayableSmurfsAsync()
        {
            var smurfs = await LoadAllSmurfsAsync();

            if (smurfs.Count == 0)
            {
                return GetFallbackSmurfs();
            }

            return smurfs.Select(MapToPlayable).ToList();
        }

        public async Task<PlayableSmurfViewModel?> GetPlayableSmurfByIdAsync(int smurfId)
        {
            var smurf = await LoadSmurfByIdAsync(smurfId);
            if (smurf == null)
            {
                return null;
            }

            return MapToPlayable(smurf);
        }

        /// <summary>
        /// Load all Smurfs for a specific Village
        /// </summary>
        public async Task<List<SmurfViewModel>> LoadSmurfsByVillageAsync(int villageId)
        {
            try
            {
                var smurfs = await _context.Smurfs
                    .Where(s => s.VillageId == villageId)
                    .Include(s => s.Village)
                    .ToListAsync();

                return smurfs.Select(MapToViewModel).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading Smurfs by village: {ex.Message}");
                return new List<SmurfViewModel>();
            }
        }

        /// <summary>
        /// Save Smurf changes back to database
        /// </summary>
        public async Task<bool> SaveSmurfAsync(SmurfViewModel viewModel)
        {
            try
            {
                var smurf = await _context.Smurfs.FindAsync(viewModel.SmurfId);
                if (smurf == null) return false;

                smurf.Name = viewModel.Name;
                smurf.Level = viewModel.Level;
                smurf.Experience = viewModel.Experience;
                smurf.Health = viewModel.Health;
                smurf.IsLeader = viewModel.IsLeader;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving Smurf: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Add experience to a Smurf and handle level ups
        /// </summary>
        public async Task<bool> AddExperienceAsync(int smurfId, int xpAmount)
        {
            try
            {
                var smurf = await _context.Smurfs.FindAsync(smurfId);
                if (smurf == null) return false;

                smurf.Experience += xpAmount;

                // Check for level up (100 XP per level)
                while (smurf.Experience >= 100 && smurf.Level < 100)
                {
                    smurf.Experience -= 100;
                    smurf.Level++;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding experience: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Update Smurf health
        /// </summary>
        public async Task<bool> UpdateHealthAsync(int smurfId, int newHealth)
        {
            try
            {
                var smurf = await _context.Smurfs.FindAsync(smurfId);
                if (smurf == null) return false;

                smurf.Health = Math.Clamp(newHealth, 0, 100);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating health: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get Smurf inventory items
        /// </summary>
        public async Task<List<InventoryItem>> GetSmurfInventoryAsync(int smurfId)
        {
            try
            {
                return await _context.InventoryItems
                    .Where(ii => ii.SmurfId == smurfId)
                    .Include(ii => ii.Item)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading inventory: {ex.Message}");
                return new List<InventoryItem>();
            }
        }

        /// <summary>
        /// Get Smurf missions
        /// </summary>
        public async Task<List<SmurfMission>> GetSmurfMissionsAsync(int smurfId)
        {
            try
            {
                return await _context.SmurfMissions
                    .Where(sm => sm.SmurfId == smurfId)
                    .Include(sm => sm.Mission)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading missions: {ex.Message}");
                return new List<SmurfMission>();
            }
        }

        /// <summary>
        /// Get Smurf missions including related enemies.
        /// </summary>
        public async Task<List<SmurfMission>> GetSmurfMissionsWithEnemiesAsync(int smurfId)
        {
            try
            {
                return await _context.SmurfMissions
                    .Where(sm => sm.SmurfId == smurfId)
                    .Include(sm => sm.Mission)
                        .ThenInclude(m => m.Enemies)
                    .OrderBy(sm => sm.Mission.Difficulty)
                    .ThenBy(sm => sm.Mission.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading missions with enemies: {ex.Message}");
                return new List<SmurfMission>();
            }
        }

        /// <summary>
        /// Ensure a Smurf has playable missions and enemies.
        /// Creates demo data if no missions are assigned yet.
        /// </summary>
        public async Task EnsureMissionsForSmurfAsync(int smurfId)
        {
            try
            {
                var hasAssignedMissions = await _context.SmurfMissions
                    .AnyAsync(sm => sm.SmurfId == smurfId);

                if (hasAssignedMissions)
                {
                    return;
                }

                var missionA = new Mission
                {
                    Title = "Bridge Defense",
                    Description = "Protect the village bridge from incoming attackers.",
                    Difficulty = 3,
                    RewardXp = 80,
                    IsCompleted = false,
                    Enemies = new List<Enemy>
                    {
                        new Enemy { Name = "Gargamel Scout", Strength = 12, Health = 35, Zone = "Bridge" },
                        new Enemy { Name = "Azrael", Strength = 10, Health = 30, Zone = "Bridge" }
                    }
                };

                var missionB = new Mission
                {
                    Title = "Forest Rescue",
                    Description = "Rescue a lost Smurf in the dark forest.",
                    Difficulty = 5,
                    RewardXp = 140,
                    IsCompleted = false,
                    Enemies = new List<Enemy>
                    {
                        new Enemy { Name = "Forest Troll", Strength = 20, Health = 60, Zone = "Forest" },
                        new Enemy { Name = "Shadow Bat", Strength = 16, Health = 40, Zone = "Forest" }
                    }
                };

                _context.Missions.AddRange(missionA, missionB);
                await _context.SaveChangesAsync();

                _context.SmurfMissions.AddRange(
                    new SmurfMission
                    {
                        SmurfId = smurfId,
                        MissionId = missionA.MissionId,
                        AssignedDate = DateTime.UtcNow,
                        Status = "Assigned"
                    },
                    new SmurfMission
                    {
                        SmurfId = smurfId,
                        MissionId = missionB.MissionId,
                        AssignedDate = DateTime.UtcNow,
                        Status = "Assigned"
                    }
                );

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error ensuring missions for Smurf: {ex.Message}");
            }
        }

        /// <summary>
        /// Map Smurf entity to ViewModel
        /// </summary>
        private SmurfViewModel MapToViewModel(Smurf smurf)
        {
            return new SmurfViewModel
            {
                SmurfId = smurf.SmurfId,
                Name = smurf.Name,
                Role = smurf.Role,
                Level = smurf.Level,
                Experience = smurf.Experience,
                Health = smurf.Health,
                IsLeader = smurf.IsLeader
            };
        }

        private static PlayableSmurfViewModel MapToPlayable(SmurfViewModel smurf)
        {
            var (strength, speed, ability) = GetRoleStats(smurf.Role);

            return new PlayableSmurfViewModel
            {
                SmurfId = smurf.SmurfId,
                Name = smurf.Name,
                Role = smurf.Role,
                Level = smurf.Level,
                Experience = smurf.Experience,
                Health = smurf.Health,
                IsLeader = smurf.IsLeader,
                Strength = strength,
                Speed = speed,
                SpecialAbility = ability
            };
        }

        private static (int Strength, int Speed, string Ability) GetRoleStats(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                return (12, 5, "Balanced movement");
            }

            return role.ToLowerInvariant() switch
            {
                "leader" => (16, 5, "Tactical Boost: +XP gain"),
                "brainy" => (10, 6, "Smart Route: detects mission zones faster"),
                "hefty" => (20, 4, "Heavy Strike: extra damage to enemies"),
                "scout" => (12, 7, "Swift Step: faster movement in mission zones"),
                "clumsy" => (8, 7, "Lucky Escape: speed burst chance"),
                _ => (12, 5, "Balanced movement")
            };
        }

        private static List<PlayableSmurfViewModel> GetFallbackSmurfs()
        {
            return new List<PlayableSmurfViewModel>
            {
                new PlayableSmurfViewModel
                {
                    SmurfId = 1,
                    Name = "Papa Smurf",
                    Role = "Leader",
                    Level = 10,
                    Experience = 20,
                    Health = 100,
                    IsLeader = true,
                    Strength = 16,
                    Speed = 5,
                    SpecialAbility = "Tactical Boost: +XP gain"
                },
                new PlayableSmurfViewModel
                {
                    SmurfId = 2,
                    Name = "Brainy Smurf",
                    Role = "Brainy",
                    Level = 7,
                    Experience = 50,
                    Health = 90,
                    Strength = 10,
                    Speed = 6,
                    SpecialAbility = "Smart Route: detects mission zones faster"
                },
                new PlayableSmurfViewModel
                {
                    SmurfId = 3,
                    Name = "Hefty Smurf",
                    Role = "Hefty",
                    Level = 8,
                    Experience = 65,
                    Health = 110,
                    Strength = 20,
                    Speed = 4,
                    SpecialAbility = "Heavy Strike: extra damage to enemies"
                },
                new PlayableSmurfViewModel
                {
                    SmurfId = 4,
                    Name = "Clumsy Smurf",
                    Role = "Clumsy",
                    Level = 5,
                    Experience = 30,
                    Health = 95,
                    Strength = 8,
                    Speed = 7,
                    SpecialAbility = "Lucky Escape: speed burst chance"
                },
                new PlayableSmurfViewModel
                {
                    SmurfId = 5,
                    Name = "Smurf Girl",
                    Role = "Scout",
                    Level = 7,
                    Experience = 40,
                    Health = 95,
                    Strength = 12,
                    Speed = 7,
                    SpecialAbility = "Swift Step: faster movement in mission zones"
                }
            };
        }
    }
}
