using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string? ProductName { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        // This property is NOT stored in the database
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public int Stock { get; set; }
    }
}