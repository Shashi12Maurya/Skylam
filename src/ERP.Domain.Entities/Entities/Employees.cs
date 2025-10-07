using System;

namespace ERP.Domain.Entities
{
    public partial class Employees
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Remark { get; set; }
        public int RoleId { get; set; }
        public int? ReportsTo { get; set; }
        
    }
}
