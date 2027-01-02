using System.ComponentModel.DataAnnotations;

namespace ShelfDeck.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }
        public int UserId { get; set; }
        [Required]
        public DateTime SaleDate { get; set; } = DateTime.Now;
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than zero.")]
        public decimal TotalAmount { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = [];// Navigation property to the SaleItem class
    }
}
