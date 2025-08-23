using ByteforceWebApiTask.Entities;
using EmployeeApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ByteforceWebApiTask.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<EmployeeRepository> _logger;

        public EmployeeRepository(ApplicationDbContext db, ILogger<EmployeeRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            try
            {
                return await _db.Employees.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error occurred while retrieving all employees.");
                throw; 
            }
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            try
            {
                return await _db.Employees.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error fetching Employee with ID {Id}", id);
                throw;
            }
        }

        public async Task<Employee> AddAsync(Employee emp)
        {
            try
            {
                _db.Employees.Add(emp);
                await _db.SaveChangesAsync();
                _logger.LogInformation("Repository: Employee with ID {Id} added successfully", emp.EmployeeId);
                return emp;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error adding employee with Email {Email}", emp.Email);
                throw;
            }
        }

        public async Task UpdateAsync(Employee emp)
        {
            try
            {
                _db.Employees.Update(emp);
                await _db.SaveChangesAsync();
                _logger.LogInformation("Repository: Employee with ID {Id} updated successfully", emp.EmployeeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error updating Employee with ID {Id}", emp.EmployeeId);
                throw;
            }
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludingId = null)
        {
            try
            {
                if (excludingId.HasValue)
                {
                    return await _db.Employees
                        .AnyAsync(e => e.Email == email && e.EmployeeId != excludingId.Value);
                }

                return await _db.Employees.AnyAsync(e => e.Email == email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error checking if email {Email} exists.", email);
                throw;
            }
        }
    }
}
