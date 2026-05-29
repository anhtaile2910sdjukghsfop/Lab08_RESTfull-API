using System.ComponentModel.DataAnnotations;

namespace EmployeeApi.Models
{
    /// <summary>
    /// Represents an Employee entity in the system.
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Gets or sets the unique identifier for the employee.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the full name of the employee.
        /// Required field, maximum length 100 characters.
        /// </summary>
        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address of the employee.
        /// Required field, must be in valid email format, maximum length 255 characters.
        /// </summary>
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salary of the employee.
        /// Must be greater than 0.
        /// </summary>
        [Range(0.01, double.MaxValue, ErrorMessage = "Lương phải lớn hơn 0")]
        public double Salary { get; set; }
    }
}
