using SmurfGame.Utils;
using System.Windows.Forms;

namespace SmurfGame.Controls
{
    /// <summary>
    /// SmurfUC - UserControl for displaying and moving the Smurf character
    /// Features: 4 directional sprites, smooth timer-based movement, real images with fallback, boundary checking
    /// </summary>
    public class SmurfUC : UserControl
    {
        // PictureBox controls for each direction (superposed at same location)
        private PictureBox pbUp;
        private PictureBox pbDown;
        private PictureBox pbLeft;
        private PictureBox pbRight;

        // Movement and state
        private int _movementSpeed = 5;
        private Direction _currentDirection = Direction.Down;
        private string _spriteSet = "smurf";
        private Rectangle _gameAreaBounds = Rectangle.Empty;
        private List<Control> _obstacles = new List<Control>();
        private System.Windows.Forms.Timer _movementTimer;
        private bool _isMoving = false;

        // Keyboard state tracking
        private bool _keyUpPressed = false;
        private bool _keyDownPressed = false;
        private bool _keyLeftPressed = false;
        private bool _keyRightPressed = false;

        // Events for UI integration
        public event EventHandler<Point>? PositionChanged;
        public event EventHandler<Direction>? DirectionChanged;
        public event EventHandler<string>? CollisionDetected;

        public SmurfUC()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(32, 32);
            this.BackColor = Color.Transparent;
            
            InitializePictureBoxes();
            InitializeMovementTimer();
            SetDefaultDirection();
        }

        // ==================== Initialization ====================

        private void InitializePictureBoxes()
        {
            // Create 4 superposed PictureBoxes (one for each direction)
            pbUp = CreateDirectionPictureBox("pbUp");
            pbDown = CreateDirectionPictureBox("pbDown");
            pbLeft = CreateDirectionPictureBox("pbLeft");
            pbRight = CreateDirectionPictureBox("pbRight");

            this.Controls.Add(pbUp);
            this.Controls.Add(pbDown);
            this.Controls.Add(pbLeft);
            this.Controls.Add(pbRight);

            // Load sprite images from resources or fallback
            LoadSpriteImages();
        }

        private PictureBox CreateDirectionPictureBox(string name)
        {
            return new PictureBox
            {
                Name = name,
                Location = new Point(0, 0),
                Size = new Size(32, 32),
                Visible = false,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent
            };
        }

        private void LoadSpriteImages()
        {
            pbUp.Image = LoadImage(GetDirectionalImageCandidates("up"), Color.Blue);
            pbDown.Image = LoadImage(GetDirectionalImageCandidates("down"), Color.Red);
            pbLeft.Image = LoadImage(GetDirectionalImageCandidates("left"), Color.Green);
            pbRight.Image = LoadImage(GetDirectionalImageCandidates("right"), Color.Yellow);
        }

        public void SetSpriteSet(string spriteSet)
        {
            _spriteSet = string.IsNullOrWhiteSpace(spriteSet)
                ? "smurf"
                : spriteSet.Trim().ToLowerInvariant();

            LoadSpriteImages();
            ShowDirection(_currentDirection);
        }

        /// <summary>
        /// Load image from resources or file with fallback to colored placeholder
        /// </summary>
        private Image LoadImage(IEnumerable<string> resourceNames, Color fallbackColor)
        {
            try
            {
                foreach (var resourceName in resourceNames)
                {
                    // Try to load from project resources first
                    foreach (var candidateName in GetResourceNameCandidates(resourceName))
                    {
                        var resource = global::SmurfGame.Properties.Resources.ResourceManager.GetObject(candidateName);
                        if (resource is Image resourceImage)
                        {
                            System.Diagnostics.Debug.WriteLine($"Loaded {resourceName} from resources key '{candidateName}'");
                            return new Bitmap(resourceImage);
                        }
                    }

                    // Try to load from Images folders
                    foreach (var candidateName in GetResourceNameCandidates(resourceName))
                    {
                        foreach (var folder in GetImageFolderCandidates())
                        {
                            if (!Directory.Exists(folder))
                            {
                                continue;
                            }

                            string imagePath = Path.GetFullPath(Path.Combine(folder, $"{candidateName}.png"));
                            if (File.Exists(imagePath))
                            {
                                using var fileImage = Image.FromFile(imagePath);
                                System.Diagnostics.Debug.WriteLine($"Loaded {resourceName} from file: {imagePath}");
                                return new Bitmap(fileImage);
                            }
                        }
                    }

                    // If one specific Smurf Girl direction is missing, fallback to any available Smurf Girl image
                    if (resourceName.StartsWith("smurfgirl", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (var folder in GetImageFolderCandidates())
                        {
                            if (!Directory.Exists(folder))
                            {
                                continue;
                            }

                            var anyGirl = Directory.EnumerateFiles(folder, "smurfgirl*.png", SearchOption.TopDirectoryOnly)
                                .FirstOrDefault();

                            if (!string.IsNullOrWhiteSpace(anyGirl) && File.Exists(anyGirl))
                            {
                                using var fileImage = Image.FromFile(anyGirl);
                                System.Diagnostics.Debug.WriteLine($"Loaded {resourceName} from fallback file: {anyGirl}");
                                return new Bitmap(fileImage);
                            }
                        }
                    }
                }

                // Fallback to colored placeholder
                System.Diagnostics.Debug.WriteLine($"Using placeholder image for spriteset '{_spriteSet}'");
                return CreatePlaceholderImage(fallbackColor);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading sprite for '{_spriteSet}': {ex.Message}");
                return CreatePlaceholderImage(fallbackColor);
            }
        }

        private IEnumerable<string> GetDirectionalImageCandidates(string direction)
        {
            var normalizedDirection = direction.Trim().ToLowerInvariant();

            if (string.Equals(_spriteSet, "smurf_girl", StringComparison.Ordinal) ||
                string.Equals(_spriteSet, "smurfgirl", StringComparison.Ordinal))
            {
                // Exact names provided by user
                yield return $"smurfgirl{normalizedDirection}";
            }

            yield return $"{_spriteSet}_{normalizedDirection}";
            yield return $"{_spriteSet}{normalizedDirection}";

            var compact = _spriteSet.Replace("_", string.Empty);
            if (!string.Equals(compact, _spriteSet, StringComparison.Ordinal))
            {
                yield return $"{compact}_{normalizedDirection}";
                yield return $"{compact}{normalizedDirection}";
            }

            if (_spriteSet.EndsWith("_", StringComparison.Ordinal))
            {
                yield return $"{_spriteSet}{normalizedDirection}";
            }

            if (string.Equals(_spriteSet, "smurf_girl", StringComparison.Ordinal) ||
                string.Equals(_spriteSet, "smurfgirl", StringComparison.Ordinal))
            {
                // Extra aliases for Smurf Girl image names commonly used in folders/resources
                yield return $"smurfgirl_{normalizedDirection}";
                yield return $"smurfgirl{normalizedDirection}";
                yield return $"girl_smurf_{normalizedDirection}";
                yield return $"girlsmurf_{normalizedDirection}";
                yield return $"smurfette_{normalizedDirection}";
                yield return $"smurfette{normalizedDirection}";
                yield return $"girl_{normalizedDirection}";
                yield return $"girl{normalizedDirection}";
            }

            // default fallback set only for standard Smurf skin
            if (string.Equals(_spriteSet, "smurf", StringComparison.Ordinal))
            {
                yield return $"smurf_{normalizedDirection}";
            }
        }

        private static IEnumerable<string> GetImageFolderCandidates()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;

            yield return Path.Combine(baseDir, "Images");
            yield return Path.Combine(baseDir, "images");
            yield return Path.Combine(baseDir, "..", "..", "..", "Images");
            yield return Path.Combine(baseDir, "..", "..", "..", "images");
            yield return Path.Combine(baseDir, "..", "..", "..", "..", "Images");
            yield return Path.Combine(baseDir, "..", "..", "..", "..", "images");
            yield return Path.Combine(baseDir, "..", "..", "..", "..", "..", "Images");
            yield return Path.Combine(baseDir, "..", "..", "..", "..", "..", "images");

            // Also scan current and parent directories for an Images folder.
            var current = new DirectoryInfo(baseDir);
            for (var i = 0; i < 6 && current != null; i++)
            {
                yield return Path.Combine(current.FullName, "Images");
                yield return Path.Combine(current.FullName, "images");
                current = current.Parent;
            }
        }

        private IEnumerable<string> GetResourceNameCandidates(string resourceName)
        {
            var normalized = resourceName.Trim().ToLowerInvariant();
            var noUnderscore = normalized.Replace("_", string.Empty);

            yield return normalized;

            if (!string.Equals(noUnderscore, normalized, StringComparison.Ordinal))
            {
                yield return noUnderscore;
            }
        }

        /// <summary>
        /// Create a colored placeholder image
        /// </summary>
        private Image CreatePlaceholderImage(Color color)
        {
            var bitmap = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(color);
                g.DrawString("S", new Font("Arial", 10, FontStyle.Bold), Brushes.White, 8, 8);
            }
            return bitmap;
        }

        private void InitializeMovementTimer()
        {
            _movementTimer = new System.Windows.Forms.Timer
            {
                Interval = 20 // 50 FPS for smooth movement
            };
            _movementTimer.Tick += (s, e) => ProcessMovementInput();
        }

        private void SetDefaultDirection()
        {
            ShowDirection(Direction.Down);
        }

        // ==================== Properties ====================

        public int MovementSpeed
        {
            get => _movementSpeed;
            set => _movementSpeed = Math.Max(1, value);
        }

        public Direction CurrentDirection => _currentDirection;

        public bool IsMoving => _isMoving;

        // ==================== Public Methods ====================

        public void SetGameBounds(Rectangle bounds)
        {
            _gameAreaBounds = bounds;
        }

        public void SetObstacles(IEnumerable<Control> obstacles)
        {
            _obstacles = obstacles?.Where(o => o != null).ToList() ?? new List<Control>();
        }

        public void ShowDirection(Direction direction)
        {
            HideAllPictureBoxes();

            switch (direction)
            {
                case Direction.Up: pbUp.Visible = true; break;
                case Direction.Down: pbDown.Visible = true; break;
                case Direction.Left: pbLeft.Visible = true; break;
                case Direction.Right: pbRight.Visible = true; break;
            }

            _currentDirection = direction;
            DirectionChanged?.Invoke(this, direction);
        }

        public void SetDirection(Direction direction)
        {
            ShowDirection(direction);
        }

        public void HideAllPictureBoxes()
        {
            pbUp.Visible = false;
            pbDown.Visible = false;
            pbLeft.Visible = false;
            pbRight.Visible = false;
        }

        public void SyncPositions()
        {
            pbUp.Location = Point.Empty;
            pbDown.Location = Point.Empty;
            pbLeft.Location = Point.Empty;
            pbRight.Location = Point.Empty;
        }

        // ==================== Movement Methods ====================

        public void MoveUp()
        {
            var nextLocation = new Point(this.Left, this.Top - _movementSpeed);
            if (CanMoveTo(nextLocation))
            {
                this.Top -= _movementSpeed;
                ShowDirection(Direction.Up);
                OnPositionChanged();
            }
        }

        public void MoveDown()
        {
            var nextLocation = new Point(this.Left, this.Top + _movementSpeed);
            if (CanMoveTo(nextLocation))
            {
                this.Top += _movementSpeed;
                ShowDirection(Direction.Down);
                OnPositionChanged();
            }
        }

        public void MoveLeft()
        {
            var nextLocation = new Point(this.Left - _movementSpeed, this.Top);
            if (CanMoveTo(nextLocation))
            {
                this.Left -= _movementSpeed;
                ShowDirection(Direction.Left);
                OnPositionChanged();
            }
        }

        public void MoveRight()
        {
            var nextLocation = new Point(this.Left + _movementSpeed, this.Top);
            if (CanMoveTo(nextLocation))
            {
                this.Left += _movementSpeed;
                ShowDirection(Direction.Right);
                OnPositionChanged();
            }
        }

        private bool CanMoveTo(Point nextLocation)
        {
            var nextBounds = new Rectangle(nextLocation, this.Size);

            if (!_gameAreaBounds.IsEmpty && !_gameAreaBounds.Contains(nextBounds))
            {
                CollisionDetected?.Invoke(this, "boundary");
                return false;
            }

            foreach (var obstacle in _obstacles)
            {
                if (!obstacle.Visible)
                {
                    continue;
                }

                if (nextBounds.IntersectsWith(obstacle.Bounds))
                {
                    CollisionDetected?.Invoke(this, string.IsNullOrWhiteSpace(obstacle.Name) ? "obstacle" : obstacle.Name);
                    return false;
                }
            }

            return true;
        }

        private void OnPositionChanged()
        {
            _isMoving = true;
            PositionChanged?.Invoke(this, this.Location);
        }

        // ==================== State Management ====================

        public void ResetPosition()
        {
            this.Location = new Point(50, 50);
            ShowDirection(Direction.Down);
            _isMoving = false;
        }

        public void StartMovement()
        {
            if (!_movementTimer.Enabled)
                _movementTimer.Start();
        }

        public void StopMovement()
        {
            _movementTimer.Stop();
            _isMoving = false;
            ResetKeyState();
        }

        private void ResetKeyState()
        {
            _keyUpPressed = false;
            _keyDownPressed = false;
            _keyLeftPressed = false;
            _keyRightPressed = false;
        }

        // ==================== Collision Detection ====================

        public bool CheckCollision(Control obstacle)
        {
            if (obstacle == null) return false;
            return this.Bounds.IntersectsWith(obstacle.Bounds);
        }

        public bool CheckCollisionAt(Point testPosition)
        {
            var testRect = new Rectangle(testPosition, this.Size);
            return testRect.IntersectsWith(_gameAreaBounds);
        }

        // ==================== Keyboard Input ====================

        protected override void OnKeyDown(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    _keyUpPressed = true;
                    e.Handled = true;
                    break;
                case Keys.Down:
                    _keyDownPressed = true;
                    e.Handled = true;
                    break;
                case Keys.Left:
                    _keyLeftPressed = true;
                    e.Handled = true;
                    break;
                case Keys.Right:
                    _keyRightPressed = true;
                    e.Handled = true;
                    break;
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up: _keyUpPressed = false; e.Handled = true; break;
                case Keys.Down: _keyDownPressed = false; e.Handled = true; break;
                case Keys.Left: _keyLeftPressed = false; e.Handled = true; break;
                case Keys.Right: _keyRightPressed = false; e.Handled = true; break;
            }
            base.OnKeyUp(e);
        }

        private void ProcessMovementInput()
        {
            if (_keyUpPressed) MoveUp();
            if (_keyDownPressed) MoveDown();
            if (_keyLeftPressed) MoveLeft();
            if (_keyRightPressed) MoveRight();
        }

        // ==================== Resource Cleanup ====================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _movementTimer?.Dispose();
                pbUp?.Image?.Dispose();
                pbDown?.Image?.Dispose();
                pbLeft?.Image?.Dispose();
                pbRight?.Image?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
