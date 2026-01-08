using DddWebApi.Domain.Entities;

namespace DddWebApi.Domain.Repositories;

public interface IUserRepository
{
    Task<List<User>> GetListAsync();
    Task<User?> GetByIdAsync(long id);
    Task<long> CreateAsync(User user);
    Task<bool> UpdateAsync(User user);
    Task<bool> DeleteAsync(long id);
}
