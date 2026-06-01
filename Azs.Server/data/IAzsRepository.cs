using System.Collections.Generic;
using Azs.Shared;

namespace Azs.Server.Data
{
    public interface IAzsRepository
    {
        WorkShift Authenticate(string login, string password);

        void AddSale(Sale sale);
        void UpdateSale(Sale sale);
        void DeleteSale(int id);

        List<Sale> GetSalesWithFilter(int? pumpId, int? cardId);
    }
}
