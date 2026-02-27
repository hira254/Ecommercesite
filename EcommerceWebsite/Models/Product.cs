using System.ComponentModel.DataAnnotations;

namespace EcommerceWebsite.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0.01, 10000.00)]
        public decimal Price { get; set; }

        public string? Category { get; set; }

        // This stores the filename or URL of the image from Figma
        public string? ImageUrl { get; set; }

        public int Stock { get; set; }
    }
}
