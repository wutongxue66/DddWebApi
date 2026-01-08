using DddWebApi.Domain.Entities;
using DddWebApi.Domain.Repositories;
using SqlSugar;

namespace DddWebApi.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ISqlSugarClient _db;

    public UserRepository(ISqlSugarClient db)
    {
        _db = db;
    }

    public Task<List<User>> GetListAsync()
    {
        return _db.Queryable<User>().OrderBy(u => u.Id, OrderByType.Asc).ToListAsync();
    }

    public Task<User?> GetByIdAsync(long id)
    {
        return _db.Queryable<User>().FirstAsync(u => u.Id == id);
    }

    public Task<long> CreateAsync(User user)
    {
        return _db.Insertable(user).ExecuteReturnBigIdentityAsync();
    }

    public Task<bool> UpdateAsync(User user)
    {
        return _db.Updateable(user).ExecuteCommandHasChangeAsync();
    }

    public Task<bool> DeleteAsync(long id)
    {
        return _db.Deleteable<User>().Where(u => u.Id == id).ExecuteCommandHasChangeAsync();
    }
}
