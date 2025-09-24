using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Data.Entites;

namespace WebApi.Services;

public class RoleService : IRoleService
{
    private DataContext _context;

    public RoleService(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Role>> GetAll()
    {
        return await _context.Roles.ToListAsync();
    }

    public async Task<Role?> GetById(string id)
    {
        return await _context.Roles.FindAsync(id);
    }

    public async Task<Role> Create(Role role)
    {
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();
        return role;
    }

    public async Task<Role?> Update(string id, Role role)
    {
        var existing = await _context.Roles.FindAsync(id);
        if (existing == null) return null;

        existing.RoleName = role.RoleName;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(string id)
    {
        var existing = await _context.Roles.FindAsync(id);
        if (existing == null) return false;

        _context.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}