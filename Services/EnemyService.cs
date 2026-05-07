using Microsoft.EntityFrameworkCore;
using SmurfGame.Data;
using SmurfGame.ViewModels;

namespace SmurfGame.Services
{
    public class EnemyService
    {
        private readonly SmurfGameContext _context;

        public EnemyService(SmurfGameContext context)
        {
            _context = context;
        }

        public async Task<List<EnemyViewModel>> GetEnemiesForMissionAsync(int missionId, string zone)
        {
            var enemies = await _context.Enemies
                .Where(e => e.MissionId == missionId)
                .ToListAsync();

            if (enemies.Count == 0)
            {
                return GetFallbackEnemies(zone);
            }

            return enemies.Select(e => new EnemyViewModel
            {
                EnemyId = e.EnemyId,
                Name = e.Name,
                Type = e.Zone,
                Health = e.Health,
                Damage = Math.Max(4, e.Strength / 2),
                Speed = Math.Clamp(e.Strength / 6, 1, 4),
                Zone = e.Zone
            }).ToList();
        }

        private static List<EnemyViewModel> GetFallbackEnemies(string zone)
        {
            var key = (zone ?? string.Empty).ToLowerInvariant();

            if (key.Contains("cave"))
            {
                return new List<EnemyViewModel>
                {
                    new EnemyViewModel { EnemyId = 9001, Name = "Cave Spider", Type = "Beast", Health = 40, Damage = 8, Speed = 2, Zone = "Cave" },
                    new EnemyViewModel { EnemyId = 9002, Name = "Rock Golem", Type = "Tank", Health = 70, Damage = 10, Speed = 1, Zone = "Cave" }
                };
            }

            if (key.Contains("bridge"))
            {
                return new List<EnemyViewModel>
                {
                    new EnemyViewModel { EnemyId = 9003, Name = "Bridge Raider", Type = "Scout", Health = 35, Damage = 7, Speed = 3, Zone = "Bridge" }
                };
            }

            return new List<EnemyViewModel>
            {
                new EnemyViewModel { EnemyId = 9004, Name = "Forest Goblin", Type = "Runner", Health = 30, Damage = 6, Speed = 3, Zone = "Forest" },
                new EnemyViewModel { EnemyId = 9005, Name = "Wild Boar", Type = "Bruiser", Health = 45, Damage = 9, Speed = 2, Zone = "Forest" }
            };
        }
    }
}
