using SchoolAPI.Extensions;
using SchoolAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.DTO.SchoolClass;
using School.Application.Interfaces;
using School.Infra.Ioc;

namespace SchoolAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SchoolClassController : Controller
{
    private readonly ISchoolClassService _schoolClassService;

    public SchoolClassController(ISchoolClassService schoolClassService)
    {
        _schoolClassService = schoolClassService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreateSchoolClass(SchoolClassPostDto schoolClassPostDto)
    {
        var createdSchoolClass = await _schoolClassService.AddAsync(schoolClassPostDto);
        return Ok(createdSchoolClass);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateSchoolClass(SchoolClassPutDto schoolClassPutDto)
    {
        var updatedSchoolClass = await _schoolClassService.UpdateAsync(schoolClassPutDto);
        return Ok(updatedSchoolClass);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteSchoolClass(int id)
    {
        var deletedSchoolClass = await _schoolClassService.DeleteAsync(id);
        return Ok(deletedSchoolClass);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetSchoolClassById(int id)
    {
        var schoolClass = await _schoolClassService.GetByIdAsync(id);
        return Ok(schoolClass);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAllSchoolClasses([FromQuery] PaginationParams paginationParams)
    {
        var schoolClasses = await _schoolClassService.GetAllAsync(paginationParams.PageNumber, paginationParams.PageSize);
        Response.AddPaginationHeaders(new PaginationHeader(schoolClasses.CurrentPage, schoolClasses.PageSize, schoolClasses.TotalCount, schoolClasses.TotalPages));
        return Ok(schoolClasses);
    }
    [HttpGet("user")]
    [Authorize(Roles = "Admin, Student")]
    public async Task<ActionResult> GetAllSchoolClassesByUser([FromQuery] PaginationParams paginationParams)
    {
        var userId = User.GetUserId();

        var schoolClasses = await _schoolClassService.GetSchoolClassesByUser(userId, paginationParams.PageNumber, paginationParams.PageSize);
        Response.AddPaginationHeaders(new PaginationHeader(schoolClasses.CurrentPage, schoolClasses.PageSize, schoolClasses.TotalCount, schoolClasses.TotalPages));
        return Ok(schoolClasses);
    }
}