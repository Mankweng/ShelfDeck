using System.ComponentModel.DataAnnotations;

namespace ShelfDeck.Models
{
    public class Supplier
    {
        [Key] 
        public int SupplierId { get; set; }
        [Required][StringLength(100, ErrorMessage = "Supplier name cannot exceed 100 characters.")]
        public string SupplierName { get; set; } = string.Empty;
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;
        [Phone(ErrorMessage = "Invalid phone number.")]
        public string Phone { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = [];// Navigation property to the Product class
    }
}
