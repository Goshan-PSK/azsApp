using System;

namespace Azs.Shared
{
    public class Sale
    {
        public int Id { get; set; }
        public int PumpId { get; set; }
        public int ShiftId { get; set; }
        public int? CardId { get; set; } 
        public decimal LitersSold { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
    }
}
