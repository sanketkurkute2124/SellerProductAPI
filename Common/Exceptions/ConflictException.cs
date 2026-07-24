using Microsoft.AspNetCore.Http;

namespace SellerProductAPI.Common.Exceptions;

public class ConflictException : ApiException
{
    public ConflictException(string message) : base(message, StatusCodes.Status409Conflict) { }
}
