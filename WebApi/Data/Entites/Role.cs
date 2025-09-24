namespace WebApi.Data.Entites;

public class Role
{
    public string Id { get; set; }
    public string RoleName { get; set; }

    public List<UserRole> UserRoles { get; set; }
    public List<RolePermission> RolePermissions { get; set; }
}