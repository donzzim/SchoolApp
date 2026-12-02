using School.Application.Exceptions;
using School.Application.DTO.Course;

using School.Application.Interfaces;
using School.Domain.Entities;
using School.Domain.Interfaces;
using School.Domain.Pagination;

namespace School.Application.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;

    }

    public async Task<CourseGetDto?> GetByIdAsync(int id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) throw new NotFoundException("Course not found");
        return new CourseGetDto
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
        };
    }

    public async Task<PagedList<CourseGetDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        var courses = await _courseRepository.GetAllAsync(pageNumber, pageSize);
        var courseGetDtos = new List<CourseGetDto>();
        courseGetDtos.AddRange(courses.Select(course => new CourseGetDto
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
        }));
        return new PagedList<CourseGetDto>(courseGetDtos, courses.CurrentPage, courses.PageSize, courses.TotalCount);
    }

    public async Task<CourseGetDto> AddAsync(CoursePostDto dto)
    {

        var course = new Course
        {
            Name = dto.Name, Description = dto.Description
        };

        var saved = await _courseRepository.AddAsync(course);

        return new CourseGetDto
        {
            Id = saved.Id,
            Name = saved.Name,
            Description = saved.Description,
        };
    }

    public async Task<CourseGetDto?> UpdateAsync(CoursePutDto dto)
    {

        var course = new Course
        {
            Id = dto.Id, Name = dto.Name, Description = dto.Description
        };

        var saved = await _courseRepository.UpdateAsync(course);
        if (saved == null) throw new NotFoundException("Course not found");
        return new CourseGetDto
        {
            Id = saved.Id,
            Name = saved.Name,
            Description = saved.Description,
        };
    }

    public async Task<CourseGetDto?> DeleteAsync(int id)
    {
        var deleted = await _courseRepository.DeleteAsync(id);
        if (deleted == null) throw new NotFoundException("Course not found");
        return new CourseGetDto
        {
            Id = deleted.Id,
            Name = deleted.Name,
            Description = deleted.Description,
        };
    }


}
