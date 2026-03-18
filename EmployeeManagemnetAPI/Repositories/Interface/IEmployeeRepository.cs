using EmployeeManagemnetAPI.Models;

namespace EmployeeManagemnetAPI.Repositories.Interface
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetEmployees();
        Task<Employee?> GetEmployeeById(int id);
        Task<int> CreateEmployee(Employee employee);
        Task<bool> UpdateEmployee(Employee employee);
        Task<bool> DeleteEmployee(int id);
        Task<bool> PatchEmployee(int id, EmployeePatchRequest patchRequest);
    }
}