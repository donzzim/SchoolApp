using School.Domain.Pagination;
using School.Domain.Entities;

namespace School.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<PagedList<User>> GetAllAsync(int pageNumber, int pageSize);
    Task<User> AddAsync(User user);
    Task<User?> UpdateAsync(User user);
    Task<User?> DeleteAsync(int id);
    Task<bool> UserExistsAsync();
}
