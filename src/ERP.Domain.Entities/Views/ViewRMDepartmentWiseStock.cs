using System;

namespace ERP.Domain.Entities
{
    public partial class ViewRMDepartmentWiseStock
    {
        public long RitemId { get; set; }
        public long DepartmentID { get; set; }
        public double CurrentStock { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentCode { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string USName { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
    }
}
