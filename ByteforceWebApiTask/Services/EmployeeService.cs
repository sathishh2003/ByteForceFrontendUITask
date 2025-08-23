using ByteforceWebApiTask.Dto_s;
using ByteforceWebApiTask.Entities;
using ByteforceWebApiTask.Repositories;
using Microsoft.Extensions.Logging;

namespace ByteforceWebApiTask.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(IEmployeeRepository repo, ILogger<EmployeeService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            try
            {
                var list = await _repo.GetAllAsync();
                return list.Select(e => new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    DateOfBirth = e.DateOfBirth,
                    IsActive = e.IsActive
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all employees.");
                return new List<EmployeeDto>();
            }
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            try
            {
                var e = await _repo.GetByIdAsync(id);
                if (e == null) return null;

                return new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    DateOfBirth = e.DateOfBirth,
                    IsActive = e.IsActive
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while fetching employee with Id={id}.");
                return null;
            }
        }

        public async Task<bool> CreateAsync(CreateEmployeeDto dto)
        {
            try
            {
                if (await _repo.EmailExistsAsync(dto.Email))
                {
                    _logger.LogWarning($"Attempt to create employee with duplicate email: {dto.Email}");
                    return false;
                }

                var entity = new Employee
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    DateOfBirth = dto.DateOfBirth,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };

                await _repo.AddAsync(entity);
                _logger.LogInformation($"Employee created successfully with Email={dto.Email}");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating employee.");
                return false;
            }
        }

        public async Task<(EmployeeDto? Employee, string? Error)> UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null)
                {
                    _logger.LogWarning($"Employee with Id={id} not found for update.");
                    return (null, "Employee not found");
                }

                if (await _repo.EmailExistsAsync(dto.Email, id))
                {
                    _logger.LogWarning($"Duplicate email detected during update for EmployeeId={id}, Email={dto.Email}");
                    return (null, "Email already exists");
                }

                existing.FirstName = dto.FirstName;
                existing.LastName = dto.LastName;
                existing.Email = dto.Email;
                existing.DateOfBirth = dto.DateOfBirth;
                existing.IsActive = dto.IsActive;

                await _repo.UpdateAsync(existing);

                _logger.LogInformation($"Employee with Id={id} updated successfully.");

                var dtoResult = new EmployeeDto
                {
                    EmployeeId = existing.EmployeeId,
                    FirstName = existing.FirstName,
                    LastName = existing.LastName,
                    Email = existing.Email,
                    DateOfBirth = existing.DateOfBirth,
                    IsActive = existing.IsActive
                };

                return (dtoResult, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while updating employee with Id={id}.");
                return (null, "Internal error occurred");
            }
        }
    }

}
