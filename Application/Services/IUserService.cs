using DddWebApi.Domain.Entities;

namespace DddWebApi.Application.Services;

public interface IUserService
{
    Task<List<User>> GetListAsync();
    Task<User?> GetByIdAsync(long id);
    Task<long> CreateAsync(User user);
    Task<bool> UpdateAsync(User user);
    Task<bool> DeleteAsync(long id);
}
