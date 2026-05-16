using Microsoft.EntityFrameworkCore;
using project1.Data;
using project1.DTOs.Departments;
using project1.Models;
using project1.Services.Interfaces;

namespace project1.Services;


public class DepartmentService : IDepartmentService
{
    private readonly AppDbContext _context;
    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> DeleteDepartmentAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
    {
        return await _context.Departments
        .Select(d => new DepartmentDto
        {
            Id = d.Id,
            Name = d.Name,
            EmployeesCount = d.Employees.Count
        })
        .ToListAsync();
    }

    public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
    {
        return await _context.Departments
        .Where(d => d.Id == id)
        .Select(d => new DepartmentDto
        {
            Id = d.Id,
            Name = d.Name,
            EmployeesCount = d.Employees.Count
        })
        .FirstOrDefaultAsync();
    }

        public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            Name = dto.Name
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            EmployeesCount = 0
        };
    }
}