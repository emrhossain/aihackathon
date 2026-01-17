using UserManagement.Domain.Models;
using System.Linq.Expressions;

namespace UserManagement.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(string id);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByIdAsync(string id, bool includeDeleted);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByPhoneNumberAsync(string phoneNumber);
    Task<User?> GetDeletedByEmailAsync(string email);
    Task<User?> GetDeletedByPhoneNumberAsync(string phoneNumber);
}
