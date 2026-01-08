using DddWebApi.Domain.Entities;
using DddWebApi.Domain.Repositories;

namespace DddWebApi.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public Task<List<User>> GetListAsync() => _repository.GetListAsync();

    public Task<User?> GetByIdAsync(long id) => _repository.GetByIdAsync(id);

    public Task<long> CreateAsync(User user) => _repository.CreateAsync(user);

    public Task<bool> UpdateAsync(User user) => _repository.UpdateAsync(user);

    public Task<bool> DeleteAsync(long id) => _repository.DeleteAsync(id);
}
