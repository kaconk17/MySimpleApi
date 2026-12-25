using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySimpleApi.Models;

[Table("users", Schema = "public")]
public class User
{
    [Key]
    [Column("id")]
    public long Id { get; set; }
    [Column("name")]
    public string Name { get; set; } = string.Empty;
    [Column("email")]
    public string Email { get; set; } = string.Empty;
    [Column("email_verified_at")]
    public DateTime? EmailVerifiedAt { get; set; }
    [Column("password")]
    public string Password { get; set; } = string.Empty;
    [Column("level_user")]
    public string LevelUser { get; set; } = "user";
    [Column("api_token")]
    public string? ApiToken { get; set; }
    [Column("remember_token")]
    public string? RememberToken { get; set; }
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
    [Column("deleted_at")]
    public DateTime? DeletedAt { get; set; }
}