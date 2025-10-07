using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.Employee.Models
{
    public class EmployeeModel
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Remark { get; set; }

        public int RoleId { get; set; }
        public int? ReportsTo { get; set; }
        public SelectList EmployeList { set; get; }
        public SelectList RoleList { set; get; }
    }
}