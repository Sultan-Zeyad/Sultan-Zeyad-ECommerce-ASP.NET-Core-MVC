using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shopping.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        [Range(0.1, 10000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Range(0,10000)]
        public int Stock { get; set; }
        [Url]
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category? Category {  get; set; }
    }
}
