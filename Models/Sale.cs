using System.ComponentModel.DataAnnotations;

namespace ShelfDeck.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }
        public int UserId { get; set; }
        public DateTime? SaleDate { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than zero.")]
        public decimal TotalAmount { get; set; }
    }
}
