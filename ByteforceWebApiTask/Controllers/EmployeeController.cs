using ByteforceWebApiTask.Dto_s;
using ByteforceWebApiTask.Services;
using Microsoft.AspNetCore.Mvc;

namespace ByteforceWebApiTask.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _service;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(EmployeeService service, ILogger<EmployeesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var list = await _service.GetAllAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all employees");
                return StatusCode(500, "An error occurred while fetching employees.");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var emp = await _service.GetByIdAsync(id);
                if (emp == null)
                {
                    _logger.LogWarning("Employee with ID {Id} not found", id);
                    return NotFound();
                }
                return Ok(emp);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching employee with ID {Id}", id);
                return StatusCode(500, "An error occurred while fetching the employee.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                if (created)
                {
                    return Ok("Employee created successfully.");
                }
                else
                {
                    return BadRequest("Employee could not be created. Email might already exist.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating employee with email {Email}", dto.Email);
                return StatusCode(500, "An error occurred while creating the employee.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
        {
            try
            {
                var (employee, error) = await _service.UpdateAsync(id, dto);

                if (error != null)
                {
                    if (error == "Employee not found")
                        return NotFound(new { message = error });

                    if (error == "Email already exists")
                        return Conflict(new { message = error });

                    return BadRequest(new { message = error });
                }

                return Ok(new { message = "Employee updated successfully", data = employee });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating employee with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while updating the employee." });
            }
        }

    }
}
