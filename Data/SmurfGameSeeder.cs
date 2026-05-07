using Microsoft.EntityFrameworkCore;
using SmurfGame.Models;

namespace SmurfGame.Data
{
    public static class SmurfGameSeeder
    {
        public static async Task InitializeAsync(SmurfGameContext context)
        {
            await context.Database.MigrateAsync();

            var village = await EnsureVillageAsync(context);
            await EnsureSmurfAsync(context, village.VillageId);
            await EnsureItemsAsync(context);
            await EnsureMissionsAndEnemiesAsync(context);

            var smurfIds = await context.Smurfs.Select(s => s.SmurfId).ToListAsync();
            foreach (var smurfId in smurfIds)
            {
                await EnsureSmurfMissionAssignmentsAsync(context, smurfId);
                await EnsureStarterInventoryAsync(context, smurfId);
            }
        }

        private static async Task<Village> EnsureVillageAsync(SmurfGameContext context)
        {
            var existingVillage = await context.Villages.FirstOrDefaultAsync();
            if (existingVillage != null)
            {
                return existingVillage;
            }

            var village = new Village
            {
                Name = "Smurf Village",
                Location = "Mushroom Valley",
                Capacity = 120
            };

            context.Villages.Add(village);
            await context.SaveChangesAsync();
            return village;
        }

        private static async Task<Smurf> EnsureSmurfAsync(SmurfGameContext context, int villageId)
        {
            var papa = await context.Smurfs.FirstOrDefaultAsync(s => s.Name == "Papa Smurf");
            if (papa == null)
            {
                papa = new Smurf
                {
                    Name = "Papa Smurf",
                    Role = "Leader",
                    Level = 10,
                    Experience = 20,
                    Health = 100,
                    IsLeader = true,
                    VillageId = villageId
                };

                context.Smurfs.Add(papa);
            }

            var smurfGirl = await context.Smurfs.FirstOrDefaultAsync(s => s.Name == "Smurf Girl");
            if (smurfGirl == null)
            {
                smurfGirl = new Smurf
                {
                    Name = "Smurf Girl",
                    Role = "Scout",
                    Level = 7,
                    Experience = 40,
                    Health = 95,
                    IsLeader = false,
                    VillageId = villageId
                };

                context.Smurfs.Add(smurfGirl);
            }

            await context.SaveChangesAsync();
            return papa;
        }

        private static async Task EnsureItemsAsync(SmurfGameContext context)
        {
            if (await context.Items.AnyAsync())
            {
                return;
            }

            context.Items.AddRange(
                new Item { Name = "Health Potion", Type = "Consumable", Value = 25, Rarity = "Common" },
                new Item { Name = "Magic Berry", Type = "Consumable", Value = 40, Rarity = "Uncommon" },
                new Item { Name = "Blue Crystal", Type = "Quest", Value = 120, Rarity = "Rare" }
            );

            await context.SaveChangesAsync();
        }

        private static async Task EnsureMissionsAndEnemiesAsync(SmurfGameContext context)
        {
            if (await context.Missions.AnyAsync())
            {
                return;
            }

            var bridgeDefense = new Mission
            {
                Title = "Bridge Defense",
                Description = "Defend the village bridge from enemy scouts.",
                Difficulty = 3,
                RewardXp = 80,
                IsCompleted = false,
                Enemies = new List<Enemy>
                {
                    new Enemy { Name = "Gargamel Scout", Strength = 12, Health = 35, Zone = "Bridge" },
                    new Enemy { Name = "Azrael", Strength = 10, Health = 30, Zone = "Bridge" }
                }
            };

            var forestRescue = new Mission
            {
                Title = "Forest Rescue",
                Description = "Rescue the lost Smurf near the dark forest ruins.",
                Difficulty = 5,
                RewardXp = 140,
                IsCompleted = false,
                Enemies = new List<Enemy>
                {
                    new Enemy { Name = "Forest Troll", Strength = 20, Health = 60, Zone = "Forest" },
                    new Enemy { Name = "Shadow Bat", Strength = 16, Health = 40, Zone = "Forest" }
                }
            };

            var mushroomCave = new Mission
            {
                Title = "Mushroom Cave Patrol",
                Description = "Clear the cave and secure rare mushrooms for the village.",
                Difficulty = 4,
                RewardXp = 100,
                IsCompleted = false,
                Enemies = new List<Enemy>
                {
                    new Enemy { Name = "Cave Spider", Strength = 14, Health = 45, Zone = "Cave" },
                    new Enemy { Name = "Rock Golem", Strength = 22, Health = 75, Zone = "Cave" }
                }
            };

            var bridgeSupplyRun = new Mission
            {
                Title = "Bridge Supply Run",
                Description = "Collect supplies and reach the bridge delivery point.",
                Difficulty = 4,
                RewardXp = 140,
                IsCompleted = false,
                Enemies = new List<Enemy>
                {
                    new Enemy { Name = "Bridge Raider", Strength = 16, Health = 45, Zone = "Bridge" },
                    new Enemy { Name = "Crate Thief", Strength = 12, Health = 35, Zone = "Bridge" }
                }
            };

            var forestFrontline = new Mission
            {
                Title = "Forest Frontline",
                Description = "Hold the forest line, defeat enemies, then reach extraction point.",
                Difficulty = 5,
                RewardXp = 170,
                IsCompleted = false,
                Enemies = new List<Enemy>
                {
                    new Enemy { Name = "Forest Hunter", Strength = 20, Health = 55, Zone = "Forest" },
                    new Enemy { Name = "Woodland Beast", Strength = 22, Health = 65, Zone = "Forest" }
                }
            };

            context.Missions.AddRange(bridgeDefense, forestRescue, mushroomCave, bridgeSupplyRun, forestFrontline);
            await context.SaveChangesAsync();
        }

        private static async Task EnsureSmurfMissionAssignmentsAsync(SmurfGameContext context, int smurfId)
        {
            var assignedMissionIds = await context.SmurfMissions
                .Where(sm => sm.SmurfId == smurfId)
                .Select(sm => sm.MissionId)
                .ToListAsync();

            var missionIds = await context.Missions
                .Select(m => m.MissionId)
                .ToListAsync();

            var missingAssignments = missionIds
                .Where(missionId => !assignedMissionIds.Contains(missionId))
                .Select(missionId => new SmurfMission
                {
                    SmurfId = smurfId,
                    MissionId = missionId,
                    AssignedDate = DateTime.UtcNow,
                    Status = "Assigned"
                })
                .ToList();

            if (missingAssignments.Count == 0)
            {
                return;
            }

            context.SmurfMissions.AddRange(missingAssignments);
            await context.SaveChangesAsync();
        }

        private static async Task EnsureStarterInventoryAsync(SmurfGameContext context, int smurfId)
        {
            var hasInventory = await context.InventoryItems.AnyAsync(ii => ii.SmurfId == smurfId);
            if (hasInventory)
            {
                return;
            }

            var healthPotion = await context.Items.FirstOrDefaultAsync(i => i.Name == "Health Potion");
            if (healthPotion == null)
            {
                return;
            }

            context.InventoryItems.Add(new InventoryItem
            {
                SmurfId = smurfId,
                ItemId = healthPotion.ItemId,
                Quantity = 3
            });

            await context.SaveChangesAsync();
        }
    }
}
