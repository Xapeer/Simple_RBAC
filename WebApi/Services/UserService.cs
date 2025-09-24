using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Data.Entites;

namespace WebApi.Services;

public class UserService : IUserService
{
    private DataContext _context;

    public UserService(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAll()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetById(string id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User> Create(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> Update(string id, User user)
    {
        var existing = await _context.Users.FindAsync(id);
        if (existing == null) return null;

        existing.UserName = user.UserName;
        existing.Password = user.Password;
        existing.Email = user.Email;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(string id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}