using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Mã vạch sản phẩm không được để trống!")]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(typeof(decimal), "0", "999999999999999.999")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal StockQuantity { get; set; }

        [Required]
        [StringLength(20)]
        public string Unit { get; set; } = "kg";

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }
    }
}
