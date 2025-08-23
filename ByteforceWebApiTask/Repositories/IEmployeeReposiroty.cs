using ByteforceWebApiTask.Entities;

namespace ByteforceWebApiTask.Repositories
{ 
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> AddAsync(Employee emp);
        Task UpdateAsync(Employee emp);
        Task<bool> EmailExistsAsync(string email, int? excludingId = null);
    }
}
