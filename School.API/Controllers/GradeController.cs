using SchoolAPI.Extensions;
using SchoolAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.DTO.Grade;
using School.Application.Interfaces;
using School.Infra.Ioc;

namespace SchoolAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradeController : Controller
{
    private readonly IGradeService _gradeService;

    public GradeController(IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAllGrades([FromQuery] PaginationParams paginationParams)
    {
        var grades = await _gradeService.GetAllAsync(paginationParams.PageNumber, paginationParams.PageSize);
        Response.AddPaginationHeaders(new PaginationHeader(grades.CurrentPage, grades.PageSize, grades.TotalCount, grades.TotalPages));
        return Ok(grades);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetGradeById(int id)
    {
        var grade = await _gradeService.GetByIdAsync(id);
        if (grade == null) return NotFound();
        return Ok(grade);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteGrade(int id)
    {
        var deletedGrade = await _gradeService.DeleteAsync(id);
        if (deletedGrade == null) return NotFound();
        return Ok(deletedGrade);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreateGrade(GradePostDto gradeDto)
    {
        var createdGrade = await _gradeService.AddAsync(gradeDto);
        if (createdGrade == null) return BadRequest();
        return Ok(createdGrade);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateGrade(GradePutDto gradeDto)
    {
        var updatedGrade = await _gradeService.UpdateAsync(gradeDto);
        if (updatedGrade == null) return BadRequest();
        return Ok(updatedGrade);
    }

    [HttpGet("user/schoolclass/{id}")]
    [Authorize(Roles = "Admin, Student")]
    public async Task<ActionResult> GetAllGradesBySchoolClassUser([FromRoute(Name = "id")] int schoolClassId, [FromQuery] PaginationParams paginationParams)
    {
        var userId = User.GetUserId();

        var grades = await _gradeService.GetGradesBySchoolClassUser(schoolClassId, userId, paginationParams.PageNumber, paginationParams.PageSize);
        Response.AddPaginationHeaders(new PaginationHeader(grades.CurrentPage, grades.PageSize, grades.TotalCount, grades.TotalPages));
        return Ok(grades);
    }
}
