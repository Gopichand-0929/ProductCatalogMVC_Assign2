using System.ComponentModel.DataAnnotations;

namespace ProductCatalogMVC_Assign2.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, 999999)]
        public decimal ProductPrice { get; set; }

        [Display(Name = "Category")]   
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
    }
}
