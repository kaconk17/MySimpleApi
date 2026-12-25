namespace MySimpleApi.DTOs;

public class UserResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
   public string LevelUser { get; set; } = string.Empty;
}

public class UpdateUserLevelRequest
{
    public string LevelUser { get; set; } = string.Empty;
}
