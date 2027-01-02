using System.ComponentModel.DataAnnotations;

namespace ShelfDeck.Models
{
    public class SaleItem
    {
        [Key]
        public int SaleItemId { get; set; }
        public int SaleId { get; set; }
        public Sale? Sale { get; set; } // Navigation property to the Sale class
        public int ProductId { get; set; }
        public Product? Product { get; set; } // Navigation property to the Product class
        [Range(1, int.MaxValue, ErrorMessage = "Quantity sold must be at least 1.")]
        public int QuantitySold { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be a positive value.")]
        public decimal UnitPrice { get; set; }

    }
}
