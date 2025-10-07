using System;

namespace ERP.Domain.Entities
{
    public partial class ViewEmployeeList
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string RoleName { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Remark { get; set; }
        public int RoleId { get; set; }
        public int ReportsTo { get; set; }
        public string EmployeeReport { get; set; }
   
    }
}
