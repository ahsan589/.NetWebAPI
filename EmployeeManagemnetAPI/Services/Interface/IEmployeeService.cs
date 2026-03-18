using EmployeeManagemnetAPI.Models;

namespace EmployeeManagemnetAPI.Services.Interface
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetEmployees();
        Task<Employee?> GetEmployeeById(int id);
        Task<Employee> CreateEmployee(Employee employee);
        Task<bool> UpdateEmployee(Employee employee);
        Task<bool> DeleteEmployee(int id);
        Task<bool> PatchEmployee(int id, EmployeePatchRequest patchRequest);
    }
}