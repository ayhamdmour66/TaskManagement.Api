using System.Security.Claims;

namespace TaskManagement.Api.Helpers;

public static class ClaimsExtensions
{
    public static long GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst("UserId")?.Value;
        return long.TryParse(value, out var id) ? id : throw new UnauthorizedAccessException("Invalid token.");
    }
}
