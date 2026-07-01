using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required]
        public string? CustomerName { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Address { get; set; }
    }
}