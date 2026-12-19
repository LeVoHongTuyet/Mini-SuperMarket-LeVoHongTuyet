using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

[Table("Orders")]
public class Order
{
    [Key]
    public int OrderId { get; set; }
    [Required, StringLength(30)]
    public string OrderCode { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public int CustomerId { get; set; }
    public int UserId { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }
    [Required, StringLength(20)]
    public string Status { get; set; } = "Paid";
    [JsonIgnore]
    public Customer? Customer { get; set; }
    [JsonIgnore]
    public User? User { get; set; }
    [JsonIgnore]
    public ICollection<OrderDetail> Details { get; set; } = [];
}
