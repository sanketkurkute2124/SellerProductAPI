using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellerProductAPI.Common.Exceptions;
using SellerProductAPI.Data;
using SellerProductAPI.Models.DTOs.Common;
using SellerProductAPI.Models.DTOs.Products;
using SellerProductAPI.Models.Entities;
using SellerProductAPI.Services.Interfaces;

namespace SellerProductAPI.Controllers;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
[Authorize(Roles = nameof(UserRole.Seller))]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IFileStorageService _fileStorageService;
    private readonly IPdfService _pdfService;
    private readonly IWebHostEnvironment _env;

    public ProductsController(AppDbContext db, IFileStorageService fileStorageService, IPdfService pdfService, IWebHostEnvironment env)
    {
        _db = db;
        _fileStorageService = fileStorageService;
        _pdfService = pdfService;
        _env = env;
    }

    private int CurrentSellerId
    {
        get
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (idClaim is null || !int.TryParse(idClaim, out var id))
                throw new UnauthorizedException("Invalid authentication token.");
            return id;
        }
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<ProductListDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddProduct([FromForm] AddProductDto dto)
    {
        if (dto.Brands is null || dto.Brands.Count == 0)
        {
            throw new BadRequestException("At least one brand must be provided.");
        }

        var product = new Product
        {
            Name = dto.ProductName.Trim(),
            Description = dto.ProductDescription.Trim(),
            SellerId = CurrentSellerId,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var brandDto in dto.Brands)
        {
            var imagePath = await _fileStorageService.SaveImageAsync(brandDto.Image, "brands");

            product.Brands.Add(new ProductBrand
            {
                BrandName = brandDto.BrandName.Trim(),
                Detail = brandDto.Detail.Trim(),
                ImagePath = imagePath,
                Price = brandDto.Price
            });
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        var result = MapToListDto(product);

        return CreatedAtAction(nameof(GetProductById), new { id = product.Id },
            ApiResponse<ProductListDto>.Ok(result, "Product created successfully."));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductListDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var sellerId = CurrentSellerId;

        var query = _db.Products
            .Where(p => p.SellerId == sellerId)
            .Include(p => p.Brands)
            .AsQueryable();

        var totalCount = await query.CountAsync();

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = products.Select(MapToListDto).ToList();

        var result = new PagedResult<ProductListDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return Ok(ApiResponse<PagedResult<ProductListDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ProductListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await GetOwnedProductOrThrow(id);
        return Ok(ApiResponse<ProductListDto>.Ok(MapToListDto(product)));
    }

    [HttpGet("{id:int}/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductPdf(int id)
    {
        var product = await GetOwnedProductOrThrow(id);

        var webRootPath = string.IsNullOrEmpty(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;

        var pdfBytes = _pdfService.GenerateProductPdf(product, webRootPath);

        var fileName = $"product-{product.Id}-{product.Name.Replace(' ', '-')}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }

 
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await GetOwnedProductOrThrow(id);

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(new { }, "Product deleted successfully."));
    }

    private async Task<Product> GetOwnedProductOrThrow(int id)
    {
        var sellerId = CurrentSellerId;

        var product = await _db.Products
            .Include(p => p.Brands)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
        {
            throw new NotFoundException($"Product with id {id} was not found.");
        }

        if (product.SellerId != sellerId)
        {
            throw new ForbiddenException("You are not allowed to access a product that does not belong to you.");
        }

        return product;
    }

    private ProductListDto MapToListDto(Product product)
    {
        return new ProductListDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Brands = product.Brands.Select(b => new ProductBrandDto
            {
                Id = b.Id,
                BrandName = b.BrandName,
                Detail = b.Detail,
                ImageUrl = b.ImagePath,
                Price = b.Price
            }).ToList(),
            TotalPrice = product.Brands.Sum(b => b.Price),
            CreatedAt = product.CreatedAt,
            PdfUrl = Url.Action(nameof(GetProductPdf), "Products", new { id = product.Id }) ?? $"/api/products/{product.Id}/pdf"
        };
    }
}
