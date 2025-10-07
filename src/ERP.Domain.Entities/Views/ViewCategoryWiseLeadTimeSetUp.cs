using System;

namespace ERP.Domain.Entities
{
    public partial class ViewCategoryWiseLeadTimeSetUp
    {
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int LeadTimeDays { get; set; }
        public int BufferDays { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
