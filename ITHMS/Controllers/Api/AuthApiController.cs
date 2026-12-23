using System.Security.Claims;
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Models.ViewModels;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly HelpdeskDbContext _context;

    public AuthApiController(HelpdeskDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        string email = model.Email!.Trim();
        var account = await _context.UserAccounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Email == email);

        if (account == null)
            return Unauthorized(new { message = "Invalid email or password." });

        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == account.UserId);

        if (user == null || new PasswordHasher<User>().VerifyHashedPassword(
                user, account.PasswordHash, model.Password!) == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Invalid email or password." });

        if (user.Role != UserRole.Employee)
            return StatusCode(403, new { message = "Only employees may use the remote portal." });

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        }, BearerTokenDefaults.AuthenticationScheme);

        return SignIn(new ClaimsPrincipal(identity), BearerTokenDefaults.AuthenticationScheme);
    }
}
