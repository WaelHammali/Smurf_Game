namespace SmurfGame.Controls
{
    public class CollectibleUC : UserControl
    {
        private readonly Label _label;

        public string ItemType { get; }

        public CollectibleUC(string itemType)
        {
            ItemType = itemType;
            Size = new Size(18, 18);
            BackColor = Color.Gold;
            BorderStyle = BorderStyle.FixedSingle;

            _label = new Label
            {
                Dock = DockStyle.Fill,
                Text = "+",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 9f, FontStyle.Bold),
                ForeColor = Color.DarkOliveGreen
            };

            Controls.Add(_label);
        }
    }
}
