using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDailyProductionEntry
    {
        public long DailyProductionEntryID { get; set; }
        public long DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public long FitemID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime ProductionEntryDate { get; set; }
        public string EntryNo { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int SerialNo { get; set; }
        public int ComponentID { get; set; }
        public string Comp_Name { get; set; }
        public int Qty { get; set; }
        public int PartQty { get; set; }
        public long RitemId { get; set; }
        public string RMName { get; set; }
        public string RMCode { get; set; }
        public double Weight { get; set; }
        public double TotalWeight { get; set; }
        public double PartWeight { get; set; }
    }
}
