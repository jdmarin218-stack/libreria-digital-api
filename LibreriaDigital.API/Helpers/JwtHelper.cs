using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LibreriaDigital.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace LibreriaDigital.API.Helpers;

public class JwtHelper
{
    private readonly IConfiguration _cfg;
    public JwtHelper(IConfiguration cfg) => _cfg = cfg;

    public string GenerateToken(User user)
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim(ClaimTypes.Name,           $"{user.FirstName} {user.LastName}")
        };

        var token = new JwtSecurityToken(
            issuer:   _cfg["Jwt:Issuer"],
            audience: _cfg["Jwt:Audience"],
            claims:   claims,
            expires:  DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}