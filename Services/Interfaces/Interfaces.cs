using project1.DTOs.Departments;
namespace project1.Services.Interfaces;
public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllDepartmentsAsync();
    Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto);
    Task<bool> DeleteDepartmentAsync(int id);
}
