namespace Azs.Shared
{
    public class Pump
    {
        public int Id { get; set; }
        public int TankId { get; set; }
        public int PumpNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
