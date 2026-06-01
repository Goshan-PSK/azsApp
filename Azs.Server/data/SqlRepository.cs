using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Azs.Shared;
using Dapper;
using Npgsql;

namespace Azs.Server.Data
{
    public class SqlRepository : IAzsRepository
    {
        private readonly string _connStr = "Host=localhost;Port=5432;Database=luk;Username=postgres;Password=0000";

        private IDbConnection CreateConnection() => new NpgsqlConnection(_connStr);

        private string ComputeHash(string input)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToHexString(sha256.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }

        public WorkShift Authenticate(string login, string passwordHash)
        {
            using var db = CreateConnection();

            string sql = "SELECT * FROM \"WorkShifts\" WHERE \"Login\" = @Login AND UPPER(\"PasswordHash\") = UPPER(@Hash) AND \"EndTime\" IS NULL";

            return db.Query<WorkShift>(sql, new { Login = login, Hash = passwordHash }).FirstOrDefault();
        }


        public void AddSale(Sale sale)
        {
            using var db = CreateConnection();
            string sql = "INSERT INTO Sales (PumpId, ShiftId, CardId, LitersSold, TotalAmount, SaleDate) " +
                         "VALUES (@PumpId, @ShiftId, @CardId, @LitersSold, @TotalAmount, @SaleDate)";
            db.Execute(sql, sale);
        }

        public void UpdateSale(Sale sale)
        {
            using var db = CreateConnection();
            string sql = "UPDATE Sales SET PumpId = @PumpId, ShiftId = @ShiftId, CardId = @CardId, " +
                         "LitersSold = @LitersSold, TotalAmount = @TotalAmount, SaleDate = @SaleDate WHERE Id = @Id";
            db.Execute(sql, sale);
        }

        public void DeleteSale(int id)
        {
            using var db = CreateConnection();
            string sql = "DELETE FROM Sales WHERE Id = @Id";
            db.Execute(sql, new { Id = id });
        }

        public List<Sale> GetSalesWithFilter(int? pumpId, int? cardId)
        {
            using var db = CreateConnection();
            string sql = "SELECT * FROM Sales WHERE 1=1";
            var parameters = new DynamicParameters();

            if (pumpId.HasValue)
            {
                sql += " AND PumpId = @PumpId";
                parameters.Add("PumpId", pumpId.Value);
            }
            if (cardId.HasValue)
            {
                sql += " AND CardId = @CardId";
                parameters.Add("CardId", cardId.Value);
            }

            return db.Query<Sale>(sql, parameters).ToList();
        }
    }
}
