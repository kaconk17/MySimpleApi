using System.ComponentModel.DataAnnotations;
namespace MySimpleApi.DTOs;

public class UserResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
   public string LevelUser { get; set; } = string.Empty;
}
public class CreateUserRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    public string LevelUser { get; set; } = "user"; // admin bisa langsung menentukan role
}

public class UpdateUserLevelRequest
{
    public string LevelUser { get; set; } = string.Empty;
}
public class UpdateUserPasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string NewPassword { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;
    [Required, MinLength(6)]
    public string NewPassword { get; set; } = string.Empty;
}
