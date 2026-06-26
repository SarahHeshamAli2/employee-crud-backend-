    using System.ComponentModel.DataAnnotations;

    namespace EmployeeApi.DTOs;

    public class EmployeeCreateDto
    {
    [Required]
[MinLength(2)]
public string Name { get; set; } = string.Empty;

        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120")]
        public int Age { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
        public decimal Salary { get; set; }

        [Required]
        public string Department { get; set; } = string.Empty;
    }