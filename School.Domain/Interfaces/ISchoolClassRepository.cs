using School.Domain.Pagination;
using School.Domain.Entities;

namespace School.Domain.Interfaces;

public interface ISchoolClassRepository
{
    Task<SchoolClass?> GetByIdAsync(int id);
    Task<PagedList<SchoolClass>> GetAllAsync(int pageNumber, int pageSize);
    Task<SchoolClass> AddAsync(SchoolClass c);
    Task<SchoolClass?> UpdateAsync(SchoolClass c);
    Task<SchoolClass?> DeleteAsync(int id);
    Task<PagedList<SchoolClass>> GetSchoolClassByUser(int userId, int pageNumber, int pageSize);
}
