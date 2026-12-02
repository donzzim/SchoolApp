using School.Domain.Pagination;
using School.Infra.Data.Helpers;
using Microsoft.EntityFrameworkCore;
using School.Domain.Entities;
using School.Domain.Interfaces;
using School.Infra.Data.Context;

namespace School.Infra.Data.Repositories;

public class GradeRepository : IGradeRepository
{
    private readonly ApplicationDbContext _context;

    public GradeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        return await _context.Grade.FindAsync(id);
    }

    public async Task<PagedList<Grade>> GetAllAsync(int pageNumber, int pageSize)
    {
        var query = _context.Grade.AsNoTracking().OrderBy(x => x.Id);
        return await PaginationHelper.CreateAsync(query, pageNumber, pageSize);
    }

    public async Task<Grade> AddAsync(Grade grade)
    {
        _context.Grade.Add(grade);
        await _context.SaveChangesAsync();
        return grade;
    }

    public async Task<Grade?> UpdateAsync(Grade grade)
    {
        var existing = await _context.Grade.FindAsync(grade.Id);
        if (existing == null) return null;
        existing.EnrollmentId = grade.EnrollmentId;
        existing.CourseId = grade.CourseId;
        existing.GradeValue = grade.GradeValue;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<Grade?> DeleteAsync(int id)
    {
        var entity = await _context.Grade.FindAsync(id);
        if (entity == null)
        {
            return null;
        }

        entity.Deleted = true;
        _context.Grade.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<PagedList<Grade>> GetGradesBySchoolClassUser(int schoolClassId, int userId, int pageNumber, int pageSize)
    {
        var query = _context.Grade.Where(x => x.Deleted == false && x.Enrollment.SchoolClassId == schoolClassId && x.Enrollment.UserId == userId).AsNoTracking().OrderBy(x => x.Id);
        return await PaginationHelper.CreateAsync(query, pageNumber, pageSize);
    }
}
