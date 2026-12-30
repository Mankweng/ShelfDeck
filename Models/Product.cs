using System.ComponentModel.DataAnnotations;

namespace ShelfDeck.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Product name cannot exceed 100 characters.")]
        public string ProductName { get; set; } = string.Empty;
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")] //int.MaxValue is the maximum value an integer can hold, which is 2,147,483,647. This means that the Quantity property can hold any non-negative integer value up to this maximum limit.
        public int Quantity { get; set; }
        public int ReorderLevel { get; set; }
        public DateTime? LastRestocked { get; set; }

    }
}
