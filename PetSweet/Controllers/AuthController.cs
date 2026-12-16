using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PetSweet.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(
    UserManager<User> userManager,
    IConfiguration configuration,
    IWebHostEnvironment env
    ) : ControllerBase
{

    [HttpPost("access-token")]
    public async Task<IActionResult> AccessToken([FromBody] LoginRequest model)
    {
        if (env.IsDevelopment())
        {
            Thread.Sleep(500);
        }

        var user = await userManager.FindByNameAsync(model.UserName);
        if (user is null || !await userManager.CheckPasswordAsync(user, model.Password))
        {
            return Unauthorized("Invalid username or password");
        }

        await issueCookieResponse(user, model.IsPersistent);
        var token = await generateTokenForUser(user);
        return Ok(new { AccessToken = token });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["RefreshToken"];
        var user = await userManager.Users.SingleOrDefaultAsync(p => p.RefreshToken != null && p.RefreshToken == refreshToken);
        if (user is null)
        {
            return Unauthorized("Invalid refresh token");
        }
        var token = await generateTokenForUser(user);
        await issueCookieResponse(user, true);
        return Ok(new { AccessToken = token });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var user = await userManager.Users.SingleOrDefaultAsync(p => p.RefreshToken != null && p.RefreshToken == Request.Cookies["RefreshToken"]);
        if (user is null)
        {
            return Unauthorized("Invalid refresh token");
        }
        user.RefreshToken = null;
        await userManager.UpdateAsync(user);
        Response.Cookies.Delete("RefreshToken");
        return NoContent();
    }

    private async Task issueCookieResponse(User user, bool isPersistent)
    {
        var refreshToken = RandomNumberGenerator.GetHexString(32);
        user.RefreshToken = refreshToken;
        await userManager.UpdateAsync(user);

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = isPersistent ? DateTime.UtcNow.AddDays(30) : (DateTime?)null
        };
        Response.Cookies.Append("RefreshToken", refreshToken, cookieOptions);
    }

    private async Task<string> generateTokenForUser(User user)
    {
        var secretKey = configuration.GetValue<string>("Jwt:SecretKey");
        var issuer = configuration.GetValue<string>("Jwt:Issuer");
        var audience = configuration.GetValue<string>("Jwt:Audience");
        var expiresInMinutes = configuration.GetValue<int>("Jwt:ExpiresInMinutes");
        var userRoles = await userManager.GetRolesAsync(user);
        var role = userRoles.FirstOrDefault() ?? "";

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(secretKey!);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Name, user.Name!),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Role, role),
            ]),
            Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
