using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Models
{
    public class InventoryItem
    {
        public int SmurfId { get; set; }

        public int ItemId { get; set; }

        [Range(1, 999)]
        public int Quantity { get; set; }

        public Smurf Smurf { get; set; }

        public Item Item { get; set; }
    }
}
