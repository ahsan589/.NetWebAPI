using EmployeeManagemnetAPI.Models;
using EmployeeManagemnetAPI.Repositories.Interface;
using EmployeeManagemnetAPI.Services.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagemnetAPI.Services.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await _employeeRepository.GetEmployees();
        }

        public async Task<Employee?> GetEmployeeById(int id)
        {
            return await _employeeRepository.GetEmployeeById(id);
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            var id = await _employeeRepository.CreateEmployee(employee);
            employee.Id = id;
            return employee;
        }

        public async Task<bool> UpdateEmployee(Employee employee)
        {
            return await _employeeRepository.UpdateEmployee(employee);
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            return await _employeeRepository.DeleteEmployee(id);
        }

        public async Task<bool> PatchEmployee(int id, EmployeePatchRequest patchRequest)
        {
            return await _employeeRepository.PatchEmployee(id, patchRequest);
        }
    }
}