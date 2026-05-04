using LibreriaDigital.API.Data;
using LibreriaDigital.API.Models;
using LibreriaDigital.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibreriaDigital.API.Repositories.Implementations;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<User>> GetAllAsync() =>
        await _db.Users.ToListAsync();

    public async Task<User?> GetByIdAsync(int id) =>
        await _db.Users.FindAsync(id);

    public async Task<User?> GetByEmailAsync(string email) =>
        await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User> CreateAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(int id, User updated)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return null;

        if (!string.IsNullOrEmpty(updated.FirstName)) user.FirstName = updated.FirstName;
        if (!string.IsNullOrEmpty(updated.LastName))  user.LastName  = updated.LastName;
        if (!string.IsNullOrEmpty(updated.Email))     user.Email     = updated.Email;
        if (!string.IsNullOrEmpty(updated.Password))  user.Password  = updated.Password;

        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return false;
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }
}
