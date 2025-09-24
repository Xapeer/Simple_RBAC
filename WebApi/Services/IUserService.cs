using WebApi.Data.Entites;

namespace WebApi.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAll();
    Task<User?> GetById(string id);
    Task<User> Create(User user);
    Task<User?> Update(string id, User user);
    Task<bool> Delete(string id);
}