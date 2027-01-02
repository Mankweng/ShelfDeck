using System.ComponentModel.DataAnnotations;

namespace ShelfDeck.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        public string CategoryName { get; set; } = string.Empty;
        [StringLength(100, ErrorMessage = "Description cannot exceed 100 characters.")]
        public string Description { get; set; } = string.Empty;

        public ICollection<Product>? Products { get; set; } = [];// Navigation property to the Product class
    }
}
