using LibreriaDigital.API.DTOs;
using LibreriaDigital.API.Helpers;
using LibreriaDigital.API.Models;
using LibreriaDigital.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibreriaDigital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly JwtHelper       _jwt;

    public AuthController(IUserRepository users, JwtHelper jwt)
    {
        _users = users;
        _jwt   = jwt;
    }

    /// <summary>Registrar nuevo usuario</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (await _users.GetByEmailAsync(dto.Email) is not null)
            return Conflict(new { message = "Email ya está en uso" });

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName  = dto.LastName,
            Email     = dto.Email,
            Password  = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        await _users.CreateAsync(user);
        return Ok(BuildResponse(user));
    }

    /// <summary>Login con email y contraseña</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _users.GetByEmailAsync(dto.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            return Unauthorized(new { message = "Credenciales inválidas" });

        return Ok(BuildResponse(user));
    }

    private AuthResponseDto BuildResponse(User user) => new(
        Token: _jwt.GenerateToken(user),
        User:  new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.CreatedAt));
}
