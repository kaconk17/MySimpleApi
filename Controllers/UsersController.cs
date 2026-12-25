using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySimpleApi.Data;
using MySimpleApi.DTOs;
using MySimpleApi.Models;
using MySimpleApi.Services;

namespace MySimpleApi.Controllers;
[ApiController]
[Route("api/users")]
[Authorize(Roles = "admin")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;
    public UsersController(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _db.Users.Select(u => new UserResponse
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            LevelUser = u.LevelUser
        }).ToListAsync();
        return Ok(users);
    }

    [HttpPatch("{id:long}/password")]
    public async Task<IActionResult> UpdateUserPassword(long id, [FromBody] ResetPasswordRequest request)
    {
       
        var user = await _db.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }
        // Update the user's password
        user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { message = "User password updated successfully." });
    }
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteUser(long id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return Ok(new { message = "User deleted successfully." });
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var emailExists = await _db.Users.AnyAsync(u => u.Email == request.Email);
        if (emailExists)
        {
            return BadRequest(new { message = "Email already exists." });
        }
        var levelUser = request.level_user.ToLower() == "admin" ? "admin" : "user";
        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            LevelUser = levelUser,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        var token = _tokenService.GenerateToken(user);
        return StatusCode(201, new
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
}
