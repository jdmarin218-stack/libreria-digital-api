using System.Security.Claims;
using LibreriaDigital.API.DTOs;
using LibreriaDigital.API.Models;
using LibreriaDigital.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibreriaDigital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;
    public UsersController(IUserRepository users) => _users = users;

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Listar todos los usuarios</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        var users = await _users.GetAllAsync();
        return Ok(users.Select(ToDto));
    }

    /// <summary>Obtener usuario por ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await _users.GetByIdAsync(id);
        return user is null ? NotFound() : Ok(ToDto(user));
    }

    /// <summary>Obtener mi perfil</summary>
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me()
    {
        var user = await _users.GetByIdAsync(CurrentUserId);
        return user is null ? NotFound() : Ok(ToDto(user));
    }

    /// <summary>Actualizar usuario</summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> Update(int id, UpdateUserDto dto)
    {
        if (id != CurrentUserId)
            return Forbid();

        var updated = new User
        {
            FirstName = dto.FirstName ?? string.Empty,
            LastName  = dto.LastName  ?? string.Empty,
            Email     = dto.Email     ?? string.Empty,
            Password  = dto.Password is not null
                ? BCrypt.Net.BCrypt.HashPassword(dto.Password)
                : string.Empty
        };

        var user = await _users.UpdateAsync(id, updated);
        return user is null ? NotFound() : Ok(ToDto(user));
    }

    /// <summary>Eliminar usuario</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id != CurrentUserId)
            return Forbid();

        return await _users.DeleteAsync(id) ? NoContent() : NotFound();
    }

    private static UserDto ToDto(User u) =>
        new(u.Id, u.FirstName, u.LastName, u.Email, u.CreatedAt);
}
