using Microsoft.AspNetCore.Mvc;
using project1.Services.Interfaces;
using project1.Services.Interfaces;

namespace project1.DTOs.Departments;
[ApiController] // this is for automatic model validation and other API-specific features
[Route("api/[controller]")] // this is for routing, it means the route will be api/departments

public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;
    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDepartments()
    {
        var departments = await _departmentService.GetAllDepartmentsAsync();
        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult>GetDepartmentById(int id)
    {
        var department = await _departmentService.GetAllDepartmentsAsync();

        if(department == null)
        return NotFound($"Department with id {id} not found");
        return Ok(department);
    }

    [HttpPost]
    public async Task<IActionResult>CreateDepartment(CreateDepartmentDto  dto)
    {
        var department = await _departmentService.CreateDepartmentAsync(dto);
        return CreatedAtAction(
            nameof(GetDepartmentById),
            new {id = department.Id},
            department
        );
    }
}