using SellerProductAPI.Models.Entities;

namespace SellerProductAPI.Services.Interfaces;

public interface IPdfService
{
    byte[] GenerateProductPdf(Product product, string webRootPath);
}
