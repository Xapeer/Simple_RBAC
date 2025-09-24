using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Data.Entites;

namespace WebApi.Services;

public class RbacService : IRbacService
{
    private DataContext _context;

    public RbacService(DataContext context)
    {
        _context = context;
    }
    
    public async Task AssignRoleToUserAsync(string userId, string roleId)
    {
        var exists = await _context.UserRoles.AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        if (!exists)
        {
            _context.UserRoles.Add(new UserRole { UserId = userId, RoleId = roleId });
            await _context.SaveChangesAsync();
        }
    }

    public async Task AssignPermissionToRoleAsync(string roleId, string permissionId)
    {
        var exists = await _context.RolePermissions.AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
        if (!exists)
        {
            _context.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = permissionId });
            await _context.SaveChangesAsync();
        }
    }
}