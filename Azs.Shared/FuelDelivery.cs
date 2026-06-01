using System;

namespace Azs.Shared
{
    public class FuelDelivery
    {
        public int Id { get; set; }
        public int TankId { get; set; }
        public DateTime DeliveryDate { get; set; } = DateTime.Now;
        public decimal VolumeLiters { get; set; }
        public string SupplierCompany { get; set; }
    }
}
