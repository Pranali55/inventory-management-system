using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models
{
    public class Sale
    {
        public int SaleId { get; set; }

        [Required]
        public string? InvoiceNo { get; set; }

        [Required]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal SalePrice { get; set; }

        [Required]
        public DateTime SaleDate { get; set; }
    }
}