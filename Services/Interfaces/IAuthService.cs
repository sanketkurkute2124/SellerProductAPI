using SellerProductAPI.Models.DTOs.Auth;
using SellerProductAPI.Models.Entities;

namespace SellerProductAPI.Services.Interfaces;

public interface IAuthService
{
    AuthResponseDto GenerateToken(User user);
}
