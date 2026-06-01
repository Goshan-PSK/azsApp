using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Azs.Shared;

namespace Azs.Server.Data
{
    public class EfRepository : IAzsRepository
    {
        private string ComputeHash(string input)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToHexString(sha256.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }

        public WorkShift Authenticate(string login, string passwordHash)
        {
            using var db = new AzsDbContext();

            string upperHash = passwordHash.ToUpper();

            return db.WorkShifts.FirstOrDefault(w =>
                w.Login == login &&
                w.PasswordHash.ToUpper() == upperHash &&
                w.EndTime == null);
        }

        public void AddSale(Sale sale)
        {
            using var db = new AzsDbContext();
            db.Sales.Add(sale);
            db.SaveChanges();
        }

        public void UpdateSale(Sale sale)
        {
            using var db = new AzsDbContext();
            db.Sales.Update(sale);
            db.SaveChanges();
        }

        public void DeleteSale(int id)
        {
            using var db = new AzsDbContext();
            var sale = db.Sales.Find(id);
            if (sale != null)
            {
                db.Sales.Remove(sale);
                db.SaveChanges();
            }
        }

        public List<Sale> GetSalesWithFilter(int? pumpId, int? cardId)
        {
            using var db = new AzsDbContext();
            IQueryable<Sale> query = db.Sales;

            if (pumpId.HasValue) query = query.Where(s => s.PumpId == pumpId.Value);
            if (cardId.HasValue) query = query.Where(s => s.CardId == cardId.Value);

            return query.ToList();
        }
    }
}
