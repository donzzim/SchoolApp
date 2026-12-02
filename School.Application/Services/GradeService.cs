using School.Domain.Pagination;
using School.Application.Exceptions;
using School.Application.DTO.Grade;

using School.Application.Interfaces;
using School.Domain.Entities;
using School.Domain.Interfaces;

namespace School.Application.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _gradeRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ISchoolClassRepository _schoolClassRepository;
    public GradeService(IGradeRepository gradeRepository, IEnrollmentRepository enrollmentRepository, ISchoolClassRepository schoolClassRepository)
    {
        _gradeRepository = gradeRepository;
        _enrollmentRepository = enrollmentRepository;
        _schoolClassRepository = schoolClassRepository;
    }

    public async Task<GradeGetDto?> GetByIdAsync(int id)
    {
        var grade = await _gradeRepository.GetByIdAsync(id);
        if (grade == null) throw new NotFoundException("Grade not found");
        return new GradeGetDto
        {
            Id = grade.Id,
            EnrollmentId = grade.EnrollmentId,
            GradeValue = grade.GradeValue,
            DateGrade = grade.DateGrade,
            IsApproved = grade.IsApproved,
        };
    }

    public async Task<PagedList<GradeGetDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        var entities = await _gradeRepository.GetAllAsync(pageNumber, pageSize);
        var result = new List<GradeGetDto>();
        result.AddRange(entities.Select(grade => new GradeGetDto
        {
            Id = grade.Id,
            EnrollmentId = grade.EnrollmentId,
            GradeValue = grade.GradeValue,
            DateGrade = grade.DateGrade,
            IsApproved = grade.IsApproved,
        }));
        return new PagedList<GradeGetDto>(result, entities.CurrentPage, entities.PageSize, entities.TotalCount);
    }

    public async Task<GradeGetDto> AddAsync(GradePostDto dto)
    {
        var grade = new Grade
        {
            EnrollmentId = dto.EnrollmentId,
            GradeValue = dto.GradeValue,
            IsApproved = dto.GradeValue >= 60,
            DateGrade = DateTime.UtcNow
        };

        var createdGrade = await _gradeRepository.AddAsync(grade);

        return new GradeGetDto
        {
            Id = createdGrade.Id,
            EnrollmentId = createdGrade.EnrollmentId,
            GradeValue = createdGrade.GradeValue,
            DateGrade = createdGrade.DateGrade,
            IsApproved = createdGrade.IsApproved,
        };
    }

    public async Task<GradeGetDto?> UpdateAsync(GradePutDto dto)
    {
        var courseId = await GetCourseIdAsync(dto.EnrollmentId);
        var grade = new Grade
        {
            Id = dto.Id, EnrollmentId = dto.EnrollmentId, CourseId = courseId, GradeValue = dto.GradeValue
        };

        var saved = await _gradeRepository.UpdateAsync(grade);
        if (saved == null) throw new NotFoundException("Grade not found");
        return new GradeGetDto
        {
            Id = saved.Id,
            EnrollmentId = saved.EnrollmentId,
            GradeValue = saved.GradeValue,
            DateGrade = saved.DateGrade,
            IsApproved = saved.IsApproved,
        };
    }

    public async Task<GradeGetDto?> DeleteAsync(int id)
    {
        var deleted = await _gradeRepository.DeleteAsync(id);
        if (deleted == null) throw new NotFoundException("Grade not found");
        return new GradeGetDto
        {
            Id = deleted.Id,
            EnrollmentId = deleted.EnrollmentId,
            GradeValue = deleted.GradeValue,
            DateGrade = deleted.DateGrade,
            IsApproved = deleted.IsApproved,
        };
    }

    public async Task<PagedList<GradeGetDto>> GetGradesBySchoolClassUser(int schoolClassId, int userId, int pageNumber, int pageSize)
    {
        var grades = await  _gradeRepository.GetGradesBySchoolClassUser(schoolClassId, userId, pageNumber, pageSize);
        var gradeDTOs = new List<GradeGetDto>();
        foreach (var grade in grades)
        {
            gradeDTOs.Add(new GradeGetDto
                {
                    Id = grade.Id,
                    EnrollmentId = grade.EnrollmentId,
                    GradeValue = grade.GradeValue,
                    DateGrade = grade.DateGrade,
                    IsApproved = grade.IsApproved,
                }
            );
        }
        return new PagedList<GradeGetDto>(gradeDTOs, grades.CurrentPage, grades.PageSize, grades.TotalCount);
    }

    private async Task<int> GetCourseIdAsync(int enrollmentId)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(enrollmentId)
            ?? throw new NotFoundException("Enrollment not found");
        var schoolClass = await _schoolClassRepository.GetByIdAsync(enrollment.SchoolClassId)
            ?? throw new NotFoundException("School Class not found");
        return schoolClass.CourseId;
    }

}
