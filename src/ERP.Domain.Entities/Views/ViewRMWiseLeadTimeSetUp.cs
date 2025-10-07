using System;

namespace ERP.Domain.Entities
{
    public partial class ViewRMWiseLeadTimeSetUp
    {
        public long RMId { get; set; }              // RItemId
        public string RMCode { get; set; }          // RItemCode
        public string RMName { get; set; }          // RItemName
        public int CategoryId { get; set; }         // CategoryID
        public string CategoryName { get; set; }    // CategoryName
        public int LeadTimeDays { get; set; }       // Nullable in SQL, default to 0
        public int BufferDays { get; set; }         // Nullable in SQL, default to 0
    }
}
