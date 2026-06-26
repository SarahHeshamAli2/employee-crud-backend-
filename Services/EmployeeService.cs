using Microsoft.EntityFrameworkCore;
using EmployeeApi.Data;
using EmployeeApi.DTOs;
using EmployeeApi.Models;

namespace EmployeeApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

public async Task<List<Employee>> GetAllAsync(string? search)
{
    var query = _context.Employees.AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
            var isPostgres = _context.Database.IsNpgsql();
      
    query = isPostgres
        ? query.Where(e =>
            EF.Functions.ILike(e.Name, $"%{search}%") ||
            EF.Functions.ILike(e.Department, $"%{search}%"))
        : query.Where(e =>
            EF.Functions.Like(e.Name, $"%{search}%") ||
            EF.Functions.Like(e.Department, $"%{search}%")
        );
    }

    return await query.ToListAsync();
}

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

 public async Task<Employee> CreateAsync(EmployeeCreateDto dto)
{
    var employee = new Employee
    {
        Name = dto.Name,
        Age = dto.Age,
        Salary = dto.Salary,
        Department = dto.Department,
        CreatedDate = DateTime.UtcNow,
        ModifiedDate = DateTime.UtcNow
    };

    _context.Employees.Add(employee);
    await _context.SaveChangesAsync();
    return employee;
}

public async Task<bool> UpdateAsync(int id, EmployeeUpdateDto dto)
{
    var employee = await _context.Employees.FindAsync(id);
    if (employee is null) return false;

    employee.Name = dto.Name;
    employee.Age = dto.Age;
    employee.Salary = dto.Salary;
    employee.Department = dto.Department;
    employee.ModifiedDate = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return true;
}
    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee is null) return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

}