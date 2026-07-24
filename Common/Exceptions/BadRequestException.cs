using Microsoft.AspNetCore.Http;

namespace SellerProductAPI.Common.Exceptions;

public class BadRequestException : ApiException
{
    public BadRequestException(string message, IDictionary<string, string[]>? errors = null)
        : base(message, StatusCodes.Status400BadRequest, errors) { }
}
