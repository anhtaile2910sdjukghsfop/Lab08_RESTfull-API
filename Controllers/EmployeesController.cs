using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Controllers
{
    /// <summary>
    /// API Controller for managing Employee entities.
    /// Provides CRUD operations for employee data.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _ctx;

        /// <summary>
        /// Initializes a new instance of the EmployeesController.
        /// </summary>
        /// <param name="ctx">The application database context.</param>
        public EmployeesController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        /// <summary>
        /// Gets all employees.
        /// </summary>
        /// <returns>A list of all employees.</returns>
        // GET: api/employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAll()
        {
            var list = await _ctx.Employees.ToListAsync();
            return Ok(list);
        }

        /// <summary>
        /// Gets an employee by ID.
        /// </summary>
        /// <param name="id">The employee ID.</param>
        /// <returns>The employee if found, otherwise 404 Not Found.</returns>
        // GET: api/employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetById(int id)
        {
            var emp = await _ctx.Employees.FindAsync(id);
            if (emp == null) return NotFound(new { message = $"Không tìm thấy nhân viên có id = {id}" });
            return Ok(emp);
        }

        /// <summary>
        /// Creates a new employee.
        /// </summary>
        /// <param name="employee">The employee data to create.</param>
        /// <returns>The created employee with location header.</returns>
        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> Create(Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _ctx.Employees.Add(employee);
            await _ctx.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        /// <summary>
        /// Updates an existing employee.
        /// </summary>
        /// <param name="id">The employee ID.</param>
        /// <param name="employee">The updated employee data.</param>
        /// <returns>No content on success, otherwise appropriate error response.</returns>
        // PUT: api/employees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            if (id != employee.Id)
                return BadRequest(new { message = "Id trong URL khác Id trong body" });

            if (!ModelState.IsValid) return BadRequest(ModelState);

            var db = await _ctx.Employees.FindAsync(id);
            if (db == null) return NotFound(new { message = $"Không tìm thấy nhân viên có id = {id}" });

            db.FullName = employee.FullName;
            db.Email = employee.Email;
            db.Salary = employee.Salary;
            await _ctx.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Deletes an employee by ID.
        /// </summary>
        /// <param name="id">The employee ID.</param>
        /// <returns>No content on success, otherwise 404 Not Found.</returns>
        // DELETE: api/employees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _ctx.Employees.FindAsync(id);
            if (emp == null) return NotFound(new { message = $"Không tìm thấy nhân viên có id = {id}" });

            _ctx.Employees.Remove(emp);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
