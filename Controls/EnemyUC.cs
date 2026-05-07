using SmurfGame.ViewModels;

namespace SmurfGame.Controls
{
    public class EnemyUC : UserControl
    {
        private readonly PictureBox _enemyPicture;
        private readonly Label _nameLabel;

        private readonly List<Image> _framesRight = new();
        private readonly List<Image> _framesLeft = new();

        private int _direction = 1;
        private int _patrolMinX;
        private int _patrolMaxX;
        private int _frameIndex;
        private int _tickCounter;

        public EnemyViewModel Enemy { get; }

        public int Health => Enemy.Health;
        public int Damage => Enemy.Damage;

        public EnemyUC(EnemyViewModel enemy)
        {
            Enemy = enemy;
            Size = new Size(32, 40);
            BackColor = Color.Transparent;

            _enemyPicture = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 28,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent
            };

            _nameLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 12,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 6f, FontStyle.Bold),
                Text = enemy.Name.Length > 10 ? enemy.Name[..10] : enemy.Name,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(80, 0, 0, 0)
            };

            Controls.Add(_enemyPicture);
            Controls.Add(_nameLabel);

            LoadAnimationFrames();
            ShowFrame(faceRight: true);
        }

        public void SetPatrolRange(int minX, int maxX)
        {
            _patrolMinX = minX;
            _patrolMaxX = maxX;
        }

        public void UpdateBehavior(Point playerLocation, Rectangle movementBounds)
        {
            var distanceToPlayer = Math.Abs(Left - playerLocation.X) + Math.Abs(Top - playerLocation.Y);

            if (distanceToPlayer < 120)
            {
                Chase(playerLocation, movementBounds);
            }
            else
            {
                Patrol(movementBounds);
            }

            Animate();
        }

        public void TakeDamage(int amount)
        {
            Enemy.Health = Math.Max(0, Enemy.Health - amount);
        }

        private void Patrol(Rectangle movementBounds)
        {
            var step = Math.Max(1, Enemy.Speed / 2);
            Left += step * _direction;

            if (_patrolMaxX > _patrolMinX)
            {
                if (Left <= _patrolMinX || Right >= _patrolMaxX)
                {
                    _direction *= -1;
                }
            }
            else if (Left <= movementBounds.Left || Right >= movementBounds.Right)
            {
                _direction *= -1;
            }

            KeepInsideBounds(movementBounds);
            ShowFrame(_direction >= 0);
        }

        private void Chase(Point playerLocation, Rectangle movementBounds)
        {
            var step = Math.Max(1, Enemy.Speed);

            if (playerLocation.X > Left)
            {
                Left += step;
                ShowFrame(true);
            }
            else if (playerLocation.X < Left)
            {
                Left -= step;
                ShowFrame(false);
            }

            if (playerLocation.Y > Top)
            {
                Top += step;
            }
            else if (playerLocation.Y < Top)
            {
                Top -= step;
            }

            KeepInsideBounds(movementBounds);
        }

        private void KeepInsideBounds(Rectangle movementBounds)
        {
            Left = Math.Clamp(Left, movementBounds.Left, movementBounds.Right - Width);
            Top = Math.Clamp(Top, movementBounds.Top, movementBounds.Bottom - Height);
        }

        private void Animate()
        {
            _tickCounter++;
            if (_tickCounter % 3 != 0)
            {
                return;
            }

            _frameIndex = (_frameIndex + 1) % _framesRight.Count;
        }

        private void ShowFrame(bool faceRight)
        {
            if (_framesRight.Count == 0)
            {
                return;
            }

            _enemyPicture.Image = faceRight
                ? _framesRight[_frameIndex]
                : _framesLeft[_frameIndex];
        }

        private void LoadAnimationFrames()
        {
            var zone = (Enemy.Zone ?? string.Empty).Trim().ToLowerInvariant().Replace(" ", "_");

            var frame1 = LoadImage(new[]
            {
                $"enemy_{zone}_1",
                $"enemy_walk_1",
                "enemy_1"
            }, Color.IndianRed);

            var frame2 = LoadImage(new[]
            {
                $"enemy_{zone}_2",
                $"enemy_walk_2",
                "enemy_2"
            }, Color.DarkRed);

            _framesRight.Add(frame1);
            _framesRight.Add(frame2);

            _framesLeft.Add(FlipImage(frame1));
            _framesLeft.Add(FlipImage(frame2));
        }

        private static Image LoadImage(IEnumerable<string> candidateNames, Color fallbackColor)
        {
            foreach (var name in candidateNames)
            {
                var resource = global::SmurfGame.Properties.Resources.ResourceManager.GetObject(name);
                if (resource is Image resourceImage)
                {
                    return new Bitmap(resourceImage);
                }

                var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", $"{name}.png");
                if (File.Exists(imagePath))
                {
                    using var fileImage = Image.FromFile(imagePath);
                    return new Bitmap(fileImage);
                }
            }

            var bitmap = new Bitmap(28, 28);
            using var g = Graphics.FromImage(bitmap);
            g.Clear(fallbackColor);
            g.DrawEllipse(Pens.White, 4, 4, 18, 18);
            g.FillEllipse(Brushes.Black, 9, 9, 3, 3);
            g.FillEllipse(Brushes.Black, 16, 9, 3, 3);
            return bitmap;
        }

        private static Image FlipImage(Image image)
        {
            var clone = new Bitmap(image);
            clone.RotateFlip(RotateFlipType.RotateNoneFlipX);
            return clone;
        }

    }
}
