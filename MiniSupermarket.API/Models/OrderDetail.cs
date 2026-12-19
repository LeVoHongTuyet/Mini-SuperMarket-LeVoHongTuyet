using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

[Table("OrderDetails")]
public class OrderDetail
{
    [Key]
    public int OrderDetailId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    [Column(TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
    [Required, StringLength(20)]
    public string Unit { get; set; } = "kg";
    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; private set; }
    [JsonIgnore]
    public Order? Order { get; set; }
    [JsonIgnore]
    public Product? Product { get; set; }
}
