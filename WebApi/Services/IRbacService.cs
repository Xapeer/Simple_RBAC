namespace WebApi.Services;

public interface IRbacService
{
    public Task AssignRoleToUserAsync(string userId, string roleId);
    public Task AssignPermissionToRoleAsync(string roleId, string permissionId);
}