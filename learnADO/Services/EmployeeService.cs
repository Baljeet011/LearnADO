using learnADO.Model;
using Microsoft.Data.SqlClient;
using System.Data;
namespace learnADO.Services
{


    public class EmployeeService
    {
        private readonly string _conn;

        public EmployeeService(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        // GET ALL
        public async Task<List<Employee>> GetAllAsync()
        {
            var list = new List<Employee>();

            using var conn = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_GetEmployees", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            await conn.OpenAsync();
            var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Employee
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Salary = reader.GetDecimal(2),
                    Department = reader.GetString(3)
                });
            }

            return list;
        }

        // GET BY ID
        public async Task<Employee?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_GetEmployeeById", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Employee
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Salary = reader.GetDecimal(2),
                    Department = reader.GetString(3)
                };
            }

            return null;
        }

        // INSERT
        public async Task<int> AddAsync(Employee emp)
        {
            using var conn = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_AddEmployee", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@Department", emp.Department);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // UPDATE
        public async Task<bool> UpdateAsync(Employee emp)
        {
            using var conn = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_UpdateEmployee", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", emp.Id);
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@Department", emp.Department);

            await conn.OpenAsync();
            int rows = Convert.ToInt32(await cmd.ExecuteScalarAsync());

            return rows > 0;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_DeleteEmployee", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            int rows = Convert.ToInt32(await cmd.ExecuteScalarAsync());

            return rows > 0;
        }
    }

}
