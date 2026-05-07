using SmurfGame.Controls;

namespace SmurfGame
{
    public partial class MainForm
    {
        private Panel pnlGameArea = null!;
        private Label lblStatus = null!;
        private TextBox txtEventLog = null!;

        private ComboBox cboSmurfs = null!;
        private ListBox lstMissions = null!;
        private Panel pnlMiniMap = null!;

        private Label lblHudName = null!;
        private Label lblHudRole = null!;
        private Label lblHudLevel = null!;
        private Label lblHudXp = null!;
        private Label lblHudHealth = null!;
        private Label lblHudStrength = null!;
        private Label lblHudSpeed = null!;
        private Label lblHudAbility = null!;
        private Label lblHudCurrentMission = null!;
        private Label lblHudMissionProgress = null!;
        private Label lblHudEnemiesLeft = null!;
        private Label lblHudCollectiblesLeft = null!;
        private Label lblHudZone = null!;

        private Label lblTopSelectedSmurf = null!;
        private Label lblTopSelectedMission = null!;

        private SmurfUC _smurfControl = null!;

        private void InitializeComponent()
        {
            Text = "SmurfGame - Mission Adventure";
            Size = new Size(1200, 760);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(31, 41, 55);
            KeyPreview = true;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                BackColor = Color.FromArgb(31, 41, 55)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            Controls.Add(root);

            root.Controls.Add(BuildTopBar(), 0, 0);
            root.Controls.Add(BuildMainArea(), 0, 1);
            root.Controls.Add(BuildBottomBar(), 0, 2);

            _smurfControl = new SmurfUC
            {
                Location = new Point(40, 40),
                Size = new Size(32, 32)
            };
            _smurfControl.SetGameBounds(new Rectangle(10, 10, 760, 500));
            pnlGameArea.Controls.Add(_smurfControl);
        }

        private Control BuildTopBar()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 58, 95),
                Padding = new Padding(12, 10, 12, 10)
            };

            var lblTitle = new Label
            {
                Text = "SmurfGame - Real Mission Mini-Game",
                AutoSize = true,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 14)
            };
            panel.Controls.Add(lblTitle);

            lblTopSelectedSmurf = new Label
            {
                Text = "Smurf: None",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(226, 232, 240),
                Location = new Point(760, 14)
            };
            panel.Controls.Add(lblTopSelectedSmurf);

            lblTopSelectedMission = new Label
            {
                Text = "Mission: None",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(226, 232, 240),
                Location = new Point(760, 36)
            };
            panel.Controls.Add(lblTopSelectedMission);

            return panel;
        }

        private Control BuildMainArea()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.FromArgb(31, 41, 55)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));

            pnlGameArea = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(12),
                BackColor = Color.FromArgb(232, 237, 242),
                BorderStyle = BorderStyle.FixedSingle
            };
            layout.Controls.Add(pnlGameArea, 0, 0);

            var rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 6,
                ColumnCount = 1,
                BackColor = Color.FromArgb(241, 245, 249),
                Margin = new Padding(0, 12, 12, 12)
            };
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            rightPanel.Controls.Add(BuildSmurfSelectionGroup(), 0, 0);
            rightPanel.Controls.Add(BuildHudGroup(), 0, 1);
            rightPanel.Controls.Add(BuildMissionGroup(), 0, 2);
            rightPanel.Controls.Add(BuildTestingGroup(), 0, 3);
            rightPanel.Controls.Add(BuildMiniMapGroup(), 0, 4);
            rightPanel.Controls.Add(BuildEventLogGroup(), 0, 5);

            layout.Controls.Add(rightPanel, 1, 0);

            return layout;
        }

        private Control BuildBottomBar()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(226, 232, 240),
                Padding = new Padding(12, 8, 12, 8)
            };

            lblStatus = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Welcome! Select a Smurf and load missions to begin.",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lblStatus);

            return panel;
        }

        private Control BuildSmurfSelectionGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Smurf Selection",
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.FromArgb(241, 245, 249),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            cboSmurfs = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(12, 28),
                Size = new Size(290, 28),
                Font = new Font("Segoe UI", 9)
            };
            group.Controls.Add(cboSmurfs);

            var btnLoad = new Button
            {
                Text = "Load Selected Smurf",
                Location = new Point(12, 60),
                Size = new Size(290, 28)
            };
            StyleActionButton(btnLoad, true);
            btnLoad.Click += async (_, _) => await LoadSelectedSmurfAsync();
            group.Controls.Add(btnLoad);

            return group;
        }

        private Control BuildHudGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "HUD",
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.FromArgb(241, 245, 249),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 13,
                Padding = new Padding(8)
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            for (var i = 0; i < 13; i++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));

            AddHudRow(table, 0, "Name", out lblHudName);
            AddHudRow(table, 1, "Role", out lblHudRole);
            AddHudRow(table, 2, "Level", out lblHudLevel);
            AddHudRow(table, 3, "XP", out lblHudXp);
            AddHudRow(table, 4, "Health", out lblHudHealth);
            AddHudRow(table, 5, "Strength", out lblHudStrength);
            AddHudRow(table, 6, "Speed", out lblHudSpeed);
            AddHudRow(table, 7, "Ability", out lblHudAbility);
            AddHudRow(table, 8, "Mission", out lblHudCurrentMission);
            AddHudRow(table, 9, "Progress", out lblHudMissionProgress);
            AddHudRow(table, 10, "Enemies Left", out lblHudEnemiesLeft);
            AddHudRow(table, 11, "Collectibles", out lblHudCollectiblesLeft);
            AddHudRow(table, 12, "Zone", out lblHudZone);

            group.Controls.Add(table);
            return group;
        }

        private Control BuildMissionGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Missions",
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.FromArgb(241, 245, 249),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            lstMissions = new ListBox
            {
                Location = new Point(10, 24),
                Size = new Size(294, 95),
                Font = new Font("Segoe UI", 9)
            };
            group.Controls.Add(lstMissions);

            var btnLoadMissions = new Button { Text = "Load", Location = new Point(10, 125), Size = new Size(94, 30) };
            var btnStartMission = new Button { Text = "Start", Location = new Point(110, 125), Size = new Size(94, 30) };
            var btnCompleteMission = new Button { Text = "Complete", Location = new Point(210, 125), Size = new Size(94, 30) };

            StyleActionButton(btnLoadMissions, false);
            StyleActionButton(btnStartMission, true);
            StyleActionButton(btnCompleteMission, false);

            btnLoadMissions.Click += async (_, _) => await LoadMissionsAsync();
            btnStartMission.Click += async (_, _) => await StartSelectedMissionAsync();
            btnCompleteMission.Click += (_, _) => _missionController.CompleteMissionForTesting();

            group.Controls.Add(btnLoadMissions);
            group.Controls.Add(btnStartMission);
            group.Controls.Add(btnCompleteMission);

            return group;
        }

        private Control BuildTestingGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Testing",
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.FromArgb(241, 245, 249),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(6),
                AutoScroll = true,
                WrapContents = true
            };

            AddTestButton(flow, "Add XP", (_, _) => _gameController.AddExperience(20));
            AddTestButton(flow, "Heal", (_, _) => _gameController.Heal(15));
            AddTestButton(flow, "Take Damage", (_, _) => _gameController.DealDamage(12));
            AddTestButton(flow, "Spawn Enemies", async (_, _) => await SpawnEnemiesForActiveMissionAsync());
            AddTestButton(flow, "Spawn Collectibles", (_, _) => SpawnCollectiblesForActiveMission());
            AddTestButton(flow, "Reset Mission", (_, _) => _missionController.ResetMission());
            AddTestButton(flow, "Reset Position", (_, _) => _smurfControl.ResetPosition());

            group.Controls.Add(flow);
            return group;
        }

        private Control BuildMiniMapGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Mini Map",
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.FromArgb(241, 245, 249),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            pnlMiniMap = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Margin = new Padding(8)
            };
            pnlMiniMap.Paint += PnlMiniMap_Paint;

            group.Controls.Add(pnlMiniMap);
            return group;
        }

        private Control BuildEventLogGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Event Log",
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.FromArgb(241, 245, 249),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtEventLog = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 249, 250)
            };

            group.Controls.Add(txtEventLog);
            return group;
        }

        private static void AddHudRow(TableLayoutPanel table, int row, string title, out Label valueLabel)
        {
            var titleLabel = new Label
            {
                Text = $"{title}:",
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };

            valueLabel = new Label
            {
                Text = "-",
                AutoSize = true,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular)
            };

            table.Controls.Add(titleLabel, 0, row);
            table.Controls.Add(valueLabel, 1, row);
        }

        private static void AddTestButton(FlowLayoutPanel panel, string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(140, 30),
                Margin = new Padding(4)
            };
            StyleActionButton(btn, false);
            btn.Click += onClick;
            panel.Controls.Add(btn);
        }

        private static void StyleActionButton(Button button, bool primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            if (primary)
            {
                button.BackColor = Color.FromArgb(37, 99, 235);
                button.ForeColor = Color.White;
            }
            else
            {
                button.BackColor = Color.FromArgb(226, 232, 240);
                button.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }
    }
}
