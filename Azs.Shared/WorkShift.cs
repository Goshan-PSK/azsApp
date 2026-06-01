using System;

namespace Azs.Shared
{
    public class WorkShift
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime? EndTime { get; set; }
    }
}
