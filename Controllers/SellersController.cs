using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellerProductAPI.Common.Exceptions;
using SellerProductAPI.Data;
using SellerProductAPI.Models.DTOs.Common;
using SellerProductAPI.Models.DTOs.Sellers;
using SellerProductAPI.Models.Entities;

namespace SellerProductAPI.Controllers;

[ApiController]
[Route("api/sellers")]
[Produces("application/json")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class SellersController : ControllerBase
{
    private readonly AppDbContext _db;

    public SellersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SellerListDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateSeller([FromBody] CreateSellerDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        var emailExists = await _db.Users.AnyAsync(u => u.Email == normalizedEmail);
        if (emailExists)
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var distinctSkillIds = dto.SkillIds.Distinct().ToList();
        var existingSkills = await _db.Skills
            .Where(s => distinctSkillIds.Contains(s.Id))
            .ToListAsync();

        if (existingSkills.Count != distinctSkillIds.Count)
        {
            var missing = distinctSkillIds.Except(existingSkills.Select(s => s.Id));
            throw new BadRequestException($"Invalid skill id(s): {string.Join(", ", missing)}.");
        }

        var seller = new User
        {
            Name = dto.Name.Trim(),
            Email = normalizedEmail,
            MobileNo = dto.MobileNo.Trim(),
            Country = dto.Country.Trim(),
            State = dto.State.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.Seller,
            CreatedAt = DateTime.UtcNow,
            UserSkills = existingSkills.Select(s => new UserSkill { SkillId = s.Id }).ToList()
        };

        _db.Users.Add(seller);
        await _db.SaveChangesAsync();

        var result = new SellerListDto
        {
            Id = seller.Id,
            Name = seller.Name,
            Email = seller.Email,
            MobileNo = seller.MobileNo,
            Country = seller.Country,
            State = seller.State,
            Skills = existingSkills.Select(s => s.Name).ToList(),
            IsActive = seller.IsActive,
            CreatedAt = seller.CreatedAt
        };

        return CreatedAtAction(nameof(GetSellerById), new { id = seller.Id },
            ApiResponse<SellerListDto>.Ok(result, "Seller created successfully."));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<SellerListDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSellers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Users
            .Where(u => u.Role == UserRole.Seller)
            .Include(u => u.UserSkills)
                .ThenInclude(us => us.Skill)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(u => u.Name.ToLower().Contains(term) || u.Email.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync();

        var sellers = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new SellerListDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                MobileNo = u.MobileNo,
                Country = u.Country,
                State = u.State,
                Skills = u.UserSkills.Select(us => us.Skill!.Name).ToList(),
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        var result = new PagedResult<SellerListDto>
        {
            Items = sellers,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return Ok(ApiResponse<PagedResult<SellerListDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SellerListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSellerById(int id)
    {
        var seller = await _db.Users
            .Where(u => u.Role == UserRole.Seller && u.Id == id)
            .Include(u => u.UserSkills)
                .ThenInclude(us => us.Skill)
            .Select(u => new SellerListDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                MobileNo = u.MobileNo,
                Country = u.Country,
                State = u.State,
                Skills = u.UserSkills.Select(us => us.Skill!.Name).ToList(),
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (seller is null)
        {
            throw new NotFoundException($"Seller with id {id} was not found.");
        }

        return Ok(ApiResponse<SellerListDto>.Ok(seller));
    }
}
