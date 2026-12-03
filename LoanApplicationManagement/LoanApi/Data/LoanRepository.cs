using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LoanApi.Models;

namespace LoanApi.Data
{
    public class LoanRepository
    {
        private SqlConnection Connect()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["LoanDb"].ConnectionString);
        }
        private const string Columns = "Id, CustomerName, Email, Amount, TermMonths, Status, CreatedAt";
        private static LoanApplication Read(SqlDataReader r)
        {
            return new LoanApplication { Id = r.GetInt32(0), CustomerName = r.GetString(1),
                Email = r.GetString(2), Amount = r.GetDecimal(3), TermMonths = r.GetInt32(4),
                Status = r.GetString(5), CreatedAt = DateTime.SpecifyKind(r.GetDateTime(6), DateTimeKind.Utc) };
        }
        private static void AddValues(SqlCommand cmd, LoanRequest loan)
        {
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = loan.CustomerName.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = loan.Email.Trim();
            var amount = cmd.Parameters.Add("@Amount", SqlDbType.Decimal);
            amount.Precision = 12; amount.Scale = 2; amount.Value = loan.Amount;
            cmd.Parameters.Add("@Term", SqlDbType.Int).Value = loan.TermMonths;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = loan.Status;
        }
        public List<LoanApplication> GetAll()
        {
            var loans = new List<LoanApplication>();
            using (var cn = Connect())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Loans ORDER BY Id", cn))
            {
                cn.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read()) loans.Add(Read(reader));
            }
            return loans;
        }
        public LoanApplication Get(int id)
        {
            using (var cn = Connect())
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Loans WHERE Id=@Id", cn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cn.Open();
                using (var reader = cmd.ExecuteReader()) return reader.Read() ? Read(reader) : null;
            }
        }
        public LoanApplication Create(LoanRequest loan)
        {
            using (var cn = Connect())
            using (var cmd = new SqlCommand(@"INSERT INTO dbo.Loans (CustomerName,Email,Amount,TermMonths,Status)
                OUTPUT inserted.Id,inserted.CustomerName,inserted.Email,inserted.Amount,inserted.TermMonths,inserted.Status,inserted.CreatedAt
                VALUES (@Name,@Email,@Amount,@Term,@Status)", cn))
            {
                AddValues(cmd, loan);
                cn.Open();
                using (var reader = cmd.ExecuteReader()) { reader.Read(); return Read(reader); }
            }
        }
        public bool Update(int id, LoanRequest loan)
        {
            using (var cn = Connect())
            using (var cmd = new SqlCommand(@"UPDATE dbo.Loans SET CustomerName=@Name,Email=@Email,
                Amount=@Amount,TermMonths=@Term,Status=@Status WHERE Id=@Id", cn))
            {
                AddValues(cmd, loan);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cn.Open(); return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Delete(int id)
        {
            using (var cn = Connect())
            using (var cmd = new SqlCommand("DELETE FROM dbo.Loans WHERE Id=@Id", cn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cn.Open(); return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
