using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeManagement
{
    public class EmployeeRepository
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;
        public DataTable GetAll()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var adapter = new SqlDataAdapter("SELECT EmployeeID, EmployeeName, Email, Department, Salary FROM dbo.Employees ORDER BY EmployeeID", connection))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
        public DataRow GetById(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT * FROM dbo.Employees WHERE EmployeeID=@ID", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                var table = new DataTable();
                adapter.Fill(table);
                return table.Rows.Count == 0 ? null : table.Rows[0];
            }
        }
        public int Save(int? id, string name, string email, string department, decimal salary)
        {
            string sql = id.HasValue
                ? "UPDATE dbo.Employees SET EmployeeName=@Name, Email=@Email, Department=@Department, Salary=@Salary WHERE EmployeeID=@ID"
                : "INSERT INTO dbo.Employees (EmployeeName,Email,Department,Salary) VALUES (@Name,@Email,@Department,@Salary)";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email;
                command.Parameters.Add("@Department", SqlDbType.NVarChar, 50).Value = department;
                var salaryParameter = command.Parameters.Add("@Salary", SqlDbType.Decimal);
                salaryParameter.Precision = 18;
                salaryParameter.Scale = 2;
                salaryParameter.Value = salary;
                if (id.HasValue) command.Parameters.Add("@ID", SqlDbType.Int).Value = id.Value;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
        public int Delete(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("DELETE FROM dbo.Employees WHERE EmployeeID=@ID", connection))
            {
                command.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}
