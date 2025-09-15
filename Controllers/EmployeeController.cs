using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Mangment_System.Data;

namespace Task_Mangment_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _context.Employees.ToListAsync();
            return Ok(employees);
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

      
        [HttpPost]
        public async Task<IActionResult> AddEmployee(Employee e)
        {
            await _context.Employees.AddAsync(e);
            await _context.SaveChangesAsync();
            return Ok(e);
        }

       
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, Employee e)
        {
            var employee = await _context.Employees.FindAsync(id);
         
            _context.Employees.Update(employee);
            employee.Name = e.Name;
            employee.Position = e.Position;
            employee.Salary = e.Salary;

            await _context.SaveChangesAsync();
            return Ok(employee);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
         

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
