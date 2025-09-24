using WebApi.Data.Entites;

namespace WebApi.Services;

public interface IRoleService
{
    Task<IEnumerable<Role>> GetAll();
    Task<Role?> GetById(string id);
    Task<Role> Create(Role role);
    Task<Role?> Update(string id, Role role);
    Task<bool> Delete(string id);
}