using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellerProductAPI.Common.Exceptions;
using SellerProductAPI.Data;
using SellerProductAPI.Models.DTOs.Auth;
using SellerProductAPI.Models.DTOs.Common;
using SellerProductAPI.Models.Entities;
using SellerProductAPI.Services.Interfaces;

namespace SellerProductAPI.Controllers;
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAuthService _authService;

    public AuthController(AppDbContext db, IAuthService authService)
    {
        _db = db;
        _authService = authService;
    }

    [HttpPost("admin/login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AdminLogin([FromBody] AdminLoginDto dto)
    {
        var user = await Authenticate(dto.Email, dto.Password, UserRole.Admin);
        var response = _authService.GenerateToken(user);
        return Ok(ApiResponse<AuthResponseDto>.Ok(response, "Admin login successful."));
    }

 
    [HttpPost("seller/login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SellerLogin([FromBody] SellerLoginDto dto)
    {
        var user = await Authenticate(dto.Email, dto.Password, UserRole.Seller);
        var response = _authService.GenerateToken(user);
        return Ok(ApiResponse<AuthResponseDto>.Ok(response, "Seller login successful."));
    }

    private async Task<User> Authenticate(string email, string password, UserRole expectedRole)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail && u.Role == expectedRole);

        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return user;
    }
}
