using School.Domain.Pagination;
using School.Domain.Entities;

namespace School.Domain.Interfaces;

public interface IGradeRepository
{
    Task<Grade?> GetByIdAsync(int id);
    Task<PagedList<Grade>> GetAllAsync(int pageNumber, int pageSize);
    Task<Grade> AddAsync(Grade grade);
    Task<Grade?> UpdateAsync(Grade grade);
    Task<Grade?> DeleteAsync(int id);
    Task<PagedList<Grade>> GetGradesBySchoolClassUser(int schoolClassId, int userId, int pageNumber, int pageSize);
}
