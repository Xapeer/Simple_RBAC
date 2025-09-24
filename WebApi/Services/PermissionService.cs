using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Data.Entites;

namespace WebApi.Services;

public class PermissionService : IPermissionService
{
    private DataContext _context;

    public PermissionService(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Permission>> GetAll()
    {
        return await _context.Permissions.ToListAsync();
    }

    public async Task<Permission?> GetById(string id)
    {
        return await _context.Permissions.FindAsync(id);
    }

    public async Task<Permission> Create(Permission permission)
    {
        _context.Permissions.Add(permission);
        await _context.SaveChangesAsync();
        return permission;
    }

    public async Task<Permission?> Update(string id, Permission permission)
    {
        var existing = _context.Permissions.Find(id);
        if (existing == null) return null;

        existing.Description = permission.Description;
        existing.PermissionName = permission.PermissionName;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(string id)
    {
        var existing = _context.Permissions.Find(id);
        if (existing == null) return false;

        _context.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}