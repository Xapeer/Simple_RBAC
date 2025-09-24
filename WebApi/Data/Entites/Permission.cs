namespace WebApi.Data.Entites;

public class Permission
{
    public string Id { get; set; }
    public string PermissionName { get; set; }
    public string Description { get; set; }

    public List<RolePermission> RolePermissions { get; set; }
}