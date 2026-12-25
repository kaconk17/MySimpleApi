using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySimpleApi.Data;
using MySimpleApi.DTOs;

using MySimpleApi.Services;

namespace MySimpleApi.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }
         // Normalisasi prefix $2y$ dari Laravel ke $2a$ agar aman diverifikasi BCrypt.Net
        var normalizedHash = user.Password.StartsWith("$2y$")
            ? "$2a$" + user.Password[4..]
            : user.Password;
        if (!BCrypt.Net.BCrypt.Verify(request.Password, normalizedHash))
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }
        var token = _tokenService.GenerateToken(user);
        return Ok(new
        {
            token,
            user = new UserResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                LevelUser = user.LevelUser
            }
        });
    }
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
        {
            return Unauthorized(new { message = "Invalid token." });
        }
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found." });
        return Ok(new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            LevelUser = user.LevelUser
        });
    }
}