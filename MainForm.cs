using Microsoft.Extensions.DependencyInjection;
using SmurfGame.Controls;
using SmurfGame.Controllers;
using SmurfGame.Data;
using SmurfGame.Helpers;
using SmurfGame.Services;
using SmurfGame.Utils;
using SmurfGame.ViewModels;

namespace SmurfGame
{
    public partial class MainForm : Form
    {
        private readonly List<Control> _obstacles = new();
        private readonly List<EnemyUC> _enemies = new();
        private readonly List<CollectibleUC> _collectibles = new();
        private readonly List<PlayableSmurfViewModel> _smurfs = new();
        private readonly List<MissionRuntimeViewModel> _missions = new();
        private readonly List<ZoneDefinition> _zones = new();
        private MapBuildResult? _activeMap;

        private Panel? _startPointMarker;
        private Panel? _goalPointMarker;

        private readonly System.Windows.Forms.Timer _gameLoopTimer;
        private readonly Random _random = new();

        private DateTime _lastEnemyDamageAt = DateTime.MinValue;
        private PlayableSmurfViewModel? _currentPlayableSmurf;
        private string _currentZone = "Village";

        private SmurfService _smurfService = null!;
        private MissionService _missionService = null!;
        private EnemyService _enemyService = null!;

        private GameController _gameController = null!;
        private MissionController _missionController = null!;

        public MainForm()
        {
            DoubleBuffered = true;

            _gameLoopTimer = new System.Windows.Forms.Timer { Interval = 80 };
            _gameLoopTimer.Tick += GameLoopTick;

            InitializeServices();
            InitializeComponent();
            SubscribeToEvents();

            Shown += async (_, _) => await LoadSmurfsAsync();
        }

        private void InitializeServices()
        {
            var context = Program.ServiceProvider.GetRequiredService<SmurfGameContext>();
            _smurfService = new SmurfService(context);
            _missionService = new MissionService(context);
            _enemyService = new EnemyService(context);
            _gameController = new GameController();
            _missionController = new MissionController();
        }

        private void SubscribeToEvents()
        {
            _gameController.OnSmurfLoaded += (_, smurf) => DisplaySmurfInfo(smurf);
            _gameController.OnSmurfStatsChanged += (_, smurf) => DisplaySmurfInfo(smurf);
            _gameController.OnGameStatusChanged += (_, status) => SetStatus(status);

            _missionController.MissionUpdated += (_, mission) =>
            {
                lblHudCurrentMission.Text = mission.Title;
                lblHudMissionProgress.Text = mission.ProgressText;
                lblTopSelectedMission.Text = $"Mission: {mission.Title} ({mission.Status})";
                SetStatus($"Mission update: {mission.ProgressText}");
                pnlMiniMap.Invalidate();
            };

            _missionController.MissionCompleted += async (_, mission) =>
            {
                _gameController.AddExperience(mission.RewardXp);
                if (_currentPlayableSmurf != null)
                {
                    await _missionService.CompleteMissionAsync(_currentPlayableSmurf.SmurfId, mission.MissionId);
                }

                _gameLoopTimer.Stop();
                _gameController.StopGame();

                SetStatus($"Mission completed! +{mission.RewardXp} XP");
                LogEvent($"Mission completed: {mission.Title}");
                LogEvent("Game stopped after reaching goal point.");
                await LoadMissionsAsync();
                pnlMiniMap.Invalidate();
            };

            _smurfControl.CollisionDetected += (_, collision) =>
            {
                if (collision.StartsWith("obstacle", StringComparison.OrdinalIgnoreCase) || collision == "boundary")
                {
                    return;
                }

                SetStatus($"Collision: {collision}");
            };
        }

        private async Task LoadSmurfsAsync()
        {
            _smurfs.Clear();
            _smurfs.AddRange(await _smurfService.GetPlayableSmurfsAsync());

            cboSmurfs.DataSource = null;
            cboSmurfs.DataSource = _smurfs;
            cboSmurfs.DisplayMember = nameof(PlayableSmurfViewModel.DisplayName);

            if (_smurfs.Count > 0)
            {
                cboSmurfs.SelectedIndex = 0;
            }

            SetStatus($"Loaded {_smurfs.Count} Smurf character(s).");
            LogEvent("Smurf roster loaded.");
        }

        private async Task LoadSelectedSmurfAsync()
        {
            if (cboSmurfs.SelectedItem is not PlayableSmurfViewModel selected)
            {
                SetStatus("Select a Smurf first.");
                return;
            }

            var fromDatabase = await _smurfService.GetPlayableSmurfByIdAsync(selected.SmurfId);
            _currentPlayableSmurf = fromDatabase ?? selected;

            _gameController.InitializeGame(_currentPlayableSmurf, _smurfControl);
            _smurfControl.MovementSpeed = Math.Max(2, _currentPlayableSmurf.Speed);
            _smurfControl.SetSpriteSet(GetSpriteSetForSmurf(_currentPlayableSmurf));

            lblTopSelectedSmurf.Text = $"Smurf: {_currentPlayableSmurf.Name} ({_currentPlayableSmurf.Role})";
            DisplaySmurfInfo(_currentPlayableSmurf);

            SetStatus($"{_currentPlayableSmurf.Name} loaded. Now load missions.");
            LogEvent($"Selected Smurf: {_currentPlayableSmurf.DisplayName}");

            await LoadMissionsAsync();
        }

        private static string GetSpriteSetForSmurf(PlayableSmurfViewModel smurf)
        {
            var text = $"{smurf.Name} {smurf.Role}".ToLowerInvariant();

            if (text.Contains("girl") || text.Contains("smurfette"))
            {
                // Exact provided names: smurfgirlup/down/left/right
                return "smurfgirl";
            }

            return "smurf";
        }

        private async Task LoadMissionsAsync()
        {
            if (_currentPlayableSmurf == null)
            {
                SetStatus("Load a Smurf before loading missions.");
                return;
            }

            _missions.Clear();
            _missions.AddRange(await _missionService.GetMissionsForSmurfAsync(_currentPlayableSmurf.SmurfId));

            lstMissions.DataSource = null;
            lstMissions.DataSource = _missions;

            SetStatus($"Loaded {_missions.Count} mission(s).");
            LogEvent("Mission list loaded.");
        }

        private async Task StartSelectedMissionAsync()
        {
            if (_currentPlayableSmurf == null)
            {
                SetStatus("Select and load a Smurf first.");
                return;
            }

            if (lstMissions.SelectedItem is not MissionRuntimeViewModel mission)
            {
                SetStatus("Select a mission first.");
                return;
            }

            if (_currentPlayableSmurf.Level < mission.RequiredLevel)
            {
                SetStatus($"Level too low. Required level: {mission.RequiredLevel}.");
                return;
            }

            _missionController.StartMission(mission);
            _gameController.StartGame();
            _gameLoopTimer.Start();

            await BuildMissionMapAsync(mission);
            await SpawnEnemiesForActiveMissionAsync();
            SpawnCollectiblesForActiveMission();

            lblTopSelectedMission.Text = $"Mission: {mission.Title} (Active)";
            lblHudCurrentMission.Text = mission.Title;
            lblHudMissionProgress.Text = mission.ProgressText;

            _smurfControl.Focus();

            SetStatus($"Mission started: {mission.Title}");
            LogEvent($"Mission started: {mission.Title}");
        }

        private async Task BuildMissionMapAsync(MissionRuntimeViewModel mission)
        {
            ClearMissionMap();

            var map = MissionMapBuilder.BuildMap(mission);
            _activeMap = map;
            _zones.Clear();
            _zones.AddRange(map.Zones);

            var obstacleColor = mission.DestinationZone.ToLowerInvariant() switch
            {
                "forest" => Color.ForestGreen,
                "cave" => Color.SlateGray,
                "bridge" => Color.SaddleBrown,
                _ => Color.DimGray
            };

            foreach (var rect in map.Obstacles)
            {
                var panel = new Panel
                {
                    Name = $"obstacle_{_obstacles.Count + 1}",
                    Location = new Point(rect.X, rect.Y),
                    Size = new Size(rect.Width, rect.Height),
                    BackColor = obstacleColor
                };

                _obstacles.Add(panel);
                pnlGameArea.Controls.Add(panel);
                panel.BringToFront();
            }

            _smurfControl.SetObstacles(_obstacles);

            _startPointMarker = new Panel
            {
                Name = "startPoint",
                Location = map.StartPoint,
                Size = new Size(16, 16),
                BackColor = Color.LimeGreen,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlGameArea.Controls.Add(_startPointMarker);

            _goalPointMarker = new Panel
            {
                Name = "goalPoint",
                Location = map.GoalPoint,
                Size = new Size(18, 18),
                BackColor = Color.Gold,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlGameArea.Controls.Add(_goalPointMarker);

            _smurfControl.Location = map.StartPoint;
            _smurfControl.BringToFront();
            pnlMiniMap.Invalidate();

            SetStatus("Mission route ready. Go from the green start point to the gold goal point.");

            await Task.CompletedTask;
        }

        private async Task SpawnEnemiesForActiveMissionAsync()
        {
            if (_missionController.ActiveMission == null)
            {
                SetStatus("Start a mission first.");
                return;
            }

            ClearEnemies();

            var mission = _missionController.ActiveMission;
            var enemies = await _enemyService.GetEnemiesForMissionAsync(mission.MissionId, mission.DestinationZone);
            var map = MissionMapBuilder.BuildMap(mission);

            for (var i = 0; i < enemies.Count; i++)
            {
                var enemyVm = enemies[i];
                var spawn = map.EnemySpawnPoints.Count > 0
                    ? map.EnemySpawnPoints[i % map.EnemySpawnPoints.Count]
                    : new Point(_random.Next(120, 650), _random.Next(80, 420));

                var enemy = new EnemyUC(enemyVm)
                {
                    Location = spawn
                };

                enemy.SetPatrolRange(Math.Max(20, spawn.X - 60), Math.Min(730, spawn.X + 60));

                _enemies.Add(enemy);
                pnlGameArea.Controls.Add(enemy);
                enemy.BringToFront();
            }

            _smurfControl.BringToFront();
            UpdateCountsInHud();
            LogEvent($"Spawned {_enemies.Count} enemy unit(s).");
            pnlMiniMap.Invalidate();
        }

        private void SpawnCollectiblesForActiveMission()
        {
            if (_missionController.ActiveMission == null)
            {
                SetStatus("Start a mission first.");
                return;
            }

            ClearCollectibles();

            var mission = _missionController.ActiveMission;
            var map = MissionMapBuilder.BuildMap(mission);
            var count = mission.TargetItemCount > 0 ? mission.TargetItemCount : Math.Max(2, map.CollectibleSpawnPoints.Count);

            for (var i = 0; i < count; i++)
            {
                var spawn = map.CollectibleSpawnPoints.Count > 0
                    ? map.CollectibleSpawnPoints[i % map.CollectibleSpawnPoints.Count]
                    : new Point(_random.Next(120, 650), _random.Next(80, 420));

                var collectible = new CollectibleUC("MissionItem")
                {
                    Location = spawn
                };

                _collectibles.Add(collectible);
                pnlGameArea.Controls.Add(collectible);
                collectible.BringToFront();
            }

            _smurfControl.BringToFront();
            UpdateCountsInHud();
            LogEvent($"Spawned {_collectibles.Count} collectible item(s).");
            pnlMiniMap.Invalidate();
        }

        private void GameLoopTick(object? sender, EventArgs e)
        {
            if (!_gameController.IsGameRunning || _currentPlayableSmurf == null)
            {
                return;
            }

            var playerBounds = _smurfControl.Bounds;
            var gameBounds = new Rectangle(10, 10, pnlGameArea.Width - 20, pnlGameArea.Height - 20);

            foreach (var enemy in _enemies.ToList())
            {
                enemy.UpdateBehavior(_smurfControl.Location, gameBounds);

                if (enemy.Bounds.IntersectsWith(playerBounds) && (DateTime.Now - _lastEnemyDamageAt).TotalMilliseconds > 650)
                {
                    _lastEnemyDamageAt = DateTime.Now;
                    _gameController.DealDamage(enemy.Damage);
                    SetStatus($"{_currentPlayableSmurf.Name} was hit by {enemy.Enemy.Name} (-{enemy.Damage} HP)");
                    LogEvent($"Enemy hit: {enemy.Enemy.Name} dealt {enemy.Damage} damage.");
                }
            }

            foreach (var collectible in _collectibles.ToList())
            {
                if (!collectible.Bounds.IntersectsWith(playerBounds))
                {
                    continue;
                }

                pnlGameArea.Controls.Remove(collectible);
                _collectibles.Remove(collectible);
                collectible.Dispose();

                _missionController.RegisterCollectiblePickup();
                _gameController.AddExperience(5);
                LogEvent("Collectible picked up.");
                SetStatus("Bonus collected: +5 XP");
                UpdateCountsInHud();
            }

            if (_goalPointMarker != null &&
                playerBounds.IntersectsWith(_goalPointMarker.Bounds) &&
                _missionController.ActiveMission is { GoalReached: false })
            {
                _missionController.RegisterGoalReached();
            }

            UpdateCurrentZone();
            pnlMiniMap.Invalidate();

            if (_currentPlayableSmurf.Health <= 0)
            {
                _gameController.StopGame();
                _gameLoopTimer.Stop();
                SetStatus("Game over. Your Smurf has been defeated.");
                LogEvent("Mission failed: Smurf defeated.");
            }
        }

        private void UpdateCurrentZone()
        {
            var center = new Point(_smurfControl.Left + (_smurfControl.Width / 2), _smurfControl.Top + (_smurfControl.Height / 2));
            var zone = _zones.FirstOrDefault(z => z.Area.Contains(center));

            var zoneName = zone?.Name ?? "Unknown";
            if (string.Equals(zoneName, _currentZone, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _currentZone = zoneName;
            lblHudZone.Text = _currentZone;

            _missionController.RegisterZoneReached(_currentZone);
            LogEvent($"Entered zone: {_currentZone}");
        }

        private void PnlMiniMap_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.FromArgb(30, 30, 30));

            if (_zones.Count == 0)
            {
                using var b = new SolidBrush(Color.Gainsboro);
                g.DrawString("No map loaded", Font, b, 8, 8);
                return;
            }

            const int sourceWidth = 780;
            const int sourceHeight = 520;
            var sx = pnlMiniMap.Width / (float)sourceWidth;
            var sy = pnlMiniMap.Height / (float)sourceHeight;

            foreach (var zone in _zones)
            {
                var rect = new RectangleF(zone.Area.X * sx, zone.Area.Y * sy, zone.Area.Width * sx, zone.Area.Height * sy);
                var fill = string.Equals(zone.Name, _currentZone, StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(80, 90, 200, 120)
                    : Color.FromArgb(55, 130, 130, 130);

                using var brush = new SolidBrush(fill);
                using var pen = new Pen(Color.LightGray, 1f);
                g.FillRectangle(brush, rect);
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
            }

            if (_activeMap != null)
            {
                using var startBrush = new SolidBrush(Color.LimeGreen);
                using var goalBrush = new SolidBrush(Color.Gold);
                g.FillRectangle(startBrush, _activeMap.StartPoint.X * sx, _activeMap.StartPoint.Y * sy, 6, 6);
                g.FillRectangle(goalBrush, _activeMap.GoalPoint.X * sx, _activeMap.GoalPoint.Y * sy, 7, 7);
            }

            var targetZone = _missionController.ActiveMission?.DestinationZone;
            if (!string.IsNullOrWhiteSpace(targetZone))
            {
                var target = _zones.FirstOrDefault(z => string.Equals(z.Name, targetZone, StringComparison.OrdinalIgnoreCase));
                if (target != null)
                {
                    var targetRect = new RectangleF(target.Area.X * sx, target.Area.Y * sy, target.Area.Width * sx, target.Area.Height * sy);
                    using var targetPen = new Pen(Color.Gold, 2f);
                    g.DrawRectangle(targetPen, targetRect.X, targetRect.Y, targetRect.Width, targetRect.Height);
                }
            }

            if (_smurfControl != null)
            {
                var playerX = (_smurfControl.Left + 8) * sx;
                var playerY = (_smurfControl.Top + 8) * sy;
                using var playerBrush = new SolidBrush(Color.DeepSkyBlue);
                g.FillEllipse(playerBrush, playerX, playerY, 6, 6);
            }

            using var enemyBrush = new SolidBrush(Color.IndianRed);
            foreach (var enemy in _enemies)
            {
                g.FillEllipse(enemyBrush, enemy.Left * sx, enemy.Top * sy, 5, 5);
            }
        }

        private void AttackNearestEnemy()
        {
            if (_currentPlayableSmurf == null || !_gameController.IsGameRunning)
            {
                return;
            }

            var playerCenter = new Point(_smurfControl.Left + 16, _smurfControl.Top + 16);
            var target = _enemies
                .Select(e => new
                {
                    Enemy = e,
                    Distance = Math.Abs(e.Left - playerCenter.X) + Math.Abs(e.Top - playerCenter.Y)
                })
                .OrderBy(x => x.Distance)
                .FirstOrDefault();

            if (target == null || target.Distance > 80)
            {
                SetStatus("No enemy in attack range.");
                return;
            }

            var damage = Math.Max(8, _currentPlayableSmurf.Strength);
            target.Enemy.TakeDamage(damage);
            SetStatus($"You attacked {target.Enemy.Enemy.Name} for {damage} damage.");

            if (target.Enemy.Health > 0)
            {
                return;
            }

            pnlGameArea.Controls.Remove(target.Enemy);
            _enemies.Remove(target.Enemy);
            target.Enemy.Dispose();

            _missionController.RegisterEnemyDefeat();
            _gameController.AddExperience(10);
            LogEvent("Enemy defeated.");
            UpdateCountsInHud();
            pnlMiniMap.Invalidate();
        }

        private void DisplaySmurfInfo(SmurfViewModel smurf)
        {
            lblHudName.Text = smurf.Name;
            lblHudRole.Text = smurf.Role;
            lblHudLevel.Text = smurf.Level.ToString();
            lblHudXp.Text = smurf.Experience.ToString();
            lblHudHealth.Text = smurf.Health.ToString();

            if (_currentPlayableSmurf != null && _currentPlayableSmurf.SmurfId == smurf.SmurfId)
            {
                _currentPlayableSmurf.Level = smurf.Level;
                _currentPlayableSmurf.Experience = smurf.Experience;
                _currentPlayableSmurf.Health = smurf.Health;
            }

            if (smurf is PlayableSmurfViewModel playable)
            {
                _currentPlayableSmurf = playable;
            }

            if (_currentPlayableSmurf != null)
            {
                lblHudStrength.Text = _currentPlayableSmurf.Strength.ToString();
                lblHudSpeed.Text = _currentPlayableSmurf.Speed.ToString();
                lblHudAbility.Text = _currentPlayableSmurf.SpecialAbility;
            }
        }

        private void UpdateCountsInHud()
        {
            lblHudEnemiesLeft.Text = _enemies.Count.ToString();
            lblHudCollectiblesLeft.Text = _collectibles.Count.ToString();

            if (_missionController.ActiveMission != null)
            {
                lblHudMissionProgress.Text = _missionController.ActiveMission.ProgressText;
            }
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void LogEvent(string message)
        {
            txtEventLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private void ClearMissionMap()
        {
            ClearEnemies();
            ClearCollectibles();

            if (_startPointMarker != null)
            {
                pnlGameArea.Controls.Remove(_startPointMarker);
                _startPointMarker.Dispose();
                _startPointMarker = null;
            }

            if (_goalPointMarker != null)
            {
                pnlGameArea.Controls.Remove(_goalPointMarker);
                _goalPointMarker.Dispose();
                _goalPointMarker = null;
            }

            foreach (var obstacle in _obstacles)
            {
                pnlGameArea.Controls.Remove(obstacle);
                obstacle.Dispose();
            }

            _obstacles.Clear();
            _smurfControl.SetObstacles(_obstacles);
            _activeMap = null;
        }

        private void ClearEnemies()
        {
            foreach (var enemy in _enemies)
            {
                pnlGameArea.Controls.Remove(enemy);
                enemy.Dispose();
            }

            _enemies.Clear();
            UpdateCountsInHud();
        }

        private void ClearCollectibles()
        {
            foreach (var collectible in _collectibles)
            {
                pnlGameArea.Controls.Remove(collectible);
                collectible.Dispose();
            }

            _collectibles.Clear();
            UpdateCountsInHud();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_gameController.CurrentSmurf == null || !_gameController.IsGameRunning)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            switch (keyData)
            {
                case Keys.Up:
                    _smurfControl.MoveUp();
                    return true;
                case Keys.Down:
                    _smurfControl.MoveDown();
                    return true;
                case Keys.Left:
                    _smurfControl.MoveLeft();
                    return true;
                case Keys.Right:
                    _smurfControl.MoveRight();
                    return true;
                case Keys.Space:
                    AttackNearestEnemy();
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _gameLoopTimer.Stop();
            _smurfControl?.StopMovement();
            base.OnFormClosing(e);
        }
    }
}
