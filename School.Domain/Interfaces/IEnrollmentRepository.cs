using School.Domain.Pagination;
using School.Domain.Entities;

namespace School.Domain.Interfaces;

public interface IEnrollmentRepository
{
    Task<Enrollment?> GetByIdAsync(int id);
    Task<PagedList<Enrollment>> GetAllAsync(int pageNumber, int pageSize);
    Task<Enrollment> AddAsync(Enrollment enrollment);
    Task<Enrollment> UpdateAsync(Enrollment enrollment);
    Task<Enrollment?> DeleteAsync(int id);
}