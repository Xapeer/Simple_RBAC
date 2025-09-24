using WebApi.Data.Entites;

namespace WebApi.Services;

public interface IPermissionService
{
    Task<IEnumerable<Permission>> GetAll();
    Task<Permission?> GetById(string id);
    Task<Permission> Create(Permission permission);
    Task<Permission?> Update(string id, Permission permission);
    Task<bool> Delete(string id);
}