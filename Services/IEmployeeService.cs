using EmployeeApi.DTOs;
using EmployeeApi.Models;

namespace EmployeeApi.Services;

public interface IEmployeeService
{
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee> CreateAsync(EmployeeCreateDto dto);
    Task<bool> UpdateAsync(int id, EmployeeUpdateDto dto);
    Task<bool> DeleteAsync(int id);
Task<List<Employee>> GetAllAsync(string? search);}