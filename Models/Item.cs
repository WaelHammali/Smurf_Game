using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Models
{
    public class Item
    {
        public int ItemId { get; set; }

        [Required]
        [StringLength(80)]
        public string Name { get; set; }

        [Required]
        [StringLength(40)]
        public string Type { get; set; }

        [Range(0, 10000)]
        public int Value { get; set; }

        [Required]
        [StringLength(30)]
        public string Rarity { get; set; }

        public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
    }
}
