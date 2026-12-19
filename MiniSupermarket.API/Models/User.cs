using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

[Table("Users")]
public class User
{
    [Key]
    public int UserId { get; set; }
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;
    [Required, StringLength(500), JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;
    [Required, StringLength(20)]
    public string Role { get; set; } = "Cashier";
    public bool IsActive { get; set; } = true;
}
