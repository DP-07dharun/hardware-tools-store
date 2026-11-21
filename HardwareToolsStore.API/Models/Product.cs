using System.ComponentModel.DataAnnotations;

namespace HardwareToolsStore.API.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        // Relative path of the product picture served by the website (e.g. /images/products/claw-hammer.svg)
        [StringLength(300)]
        public string ImageUrl { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        // Optimistic concurrency: stops two simultaneous checkouts from overselling the same stock
        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
