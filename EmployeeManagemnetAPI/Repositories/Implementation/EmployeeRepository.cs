using Dapper;
using EmployeeManagemnetAPI.Models;
using EmployeeManagemnetAPI.Repositories.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeManagemnetAPI.Repositories.Implementation
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnectionString")!;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Employee>("SELECT * FROM Employees");
        }

        public async Task<Employee?> GetEmployeeById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Employee>(
                "SELECT * FROM Employees WHERE Id = @Id", new { id });
        }

        public async Task<int> CreateEmployee(Employee employee)
        {
            const string sql = @"
                INSERT INTO Employees (Name, Department)
                VALUES (@Name, @Department);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>(sql, employee);
        }

        public async Task<bool> UpdateEmployee(Employee employee)
        {
            const string sql = @"
                UPDATE Employees
                SET Name = @Name, Department = @Department
                WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            var rowsAffected = await connection.ExecuteAsync(sql, employee);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            const string sql = "DELETE FROM Employees WHERE Id = @Id";
            using var connection = new SqlConnection(_connectionString);
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

        public async Task<bool> PatchEmployee(int id, EmployeePatchRequest patchRequest)
        {
            // Build dynamic SQL based on provided fields
            var sql = "UPDATE Employees SET ";
            var parameters = new DynamicParameters();
            parameters.Add("Id", id);

            var updates = new List<string>();

            if (patchRequest.Name != null)
            {
                updates.Add("Name = @Name");
                parameters.Add("Name", patchRequest.Name);
            }
            if (patchRequest.Department != null)
            {
                updates.Add("Department = @Department");
                parameters.Add("Department", patchRequest.Department);
            }
          
            // add other fields as needed

            if (!updates.Any())
                return false; // nothing to update

            sql += string.Join(", ", updates) + " WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            var rowsAffected = await connection.ExecuteAsync(sql, parameters);
            return rowsAffected > 0;
        }
    }
}