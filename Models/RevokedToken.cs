using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySimpleApi.Models;

[Table("revoked_tokens", Schema = "public")]
public class RevokedToken
{
    [Key]
    [Column("id")]
    public long Id { get; set; }
    [Column("jti")]
    public string Jti { get; set; } = string.Empty;
    [Column("expires_at")]
    public DateTime ExpiresAt { get; set; }

}