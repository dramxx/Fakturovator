using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Fakturovator.API.Controllers;

[ApiController]
[Authorize]
public abstract class AuthorizedControllerBase : ControllerBase
{
    protected int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? throw new UnauthorizedAccessException("User not authenticated");
        
        if (!int.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Invalid user ID");
            
        return userId;
    }

    protected IActionResult Unauthorized(string message) => 
        base.Unauthorized(new { message });
}
