using Microsoft.EntityFrameworkCore;
using School.Domain.Entities;
using School.Domain.Interfaces;
using School.Domain.Pagination;
using School.Infra.Data.Context;
using School.Infra.Data.Helpers;

namespace School.Infra.Data.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly ApplicationDbContext _context;

    public CourseRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Course?> GetByIdAsync(int? id)
    {
        return await _context.Course.FindAsync(id);
    }

    public async Task<PagedList<Course>> GetAllAsync(int pageNumber, int pageSize)
    {
        var query = _context.Course.Where(x => x.Deleted == false).AsNoTracking().OrderBy(x => x.Id);
        return await PaginationHelper.CreateAsync(query, pageNumber, pageSize);
    }

    public async Task<Course> AddAsync(Course course)
    {
        _context.Course.Add(course);
        await _context.SaveChangesAsync();
        return course;
    }

    public async Task<Course?> UpdateAsync(Course course)
    {
        var existing = await _context.Course.FindAsync(course.Id);
        if (existing == null) return null;
        existing.Name = course.Name;
        existing.Description = course.Description;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<Course?> DeleteAsync(int id)
    {
        var course = await _context.Course.FindAsync(id);
        if (course == null)
        {
            return null;
        }

        course.Deleted = true;
        _context.Course.Update(course);
        await _context.SaveChangesAsync();
        return course;
    }
}
