using System;

namespace Azs.Shared
{
    public class Tank
    {
        public int Id { get; set; }
        public string FuelType { get; set; }
        public decimal MaxCapacity { get; set; }
        public decimal CurrentVolume { get; set; }
        public DateTime LastMeasurement { get; set; } = DateTime.Now;
    }
}
