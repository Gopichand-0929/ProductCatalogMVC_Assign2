using System.ComponentModel.DataAnnotations;

namespace ProductCatalogMVC_Assign2.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new();
    }
}
