using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDailyProductionWorking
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
        public long DailyProductionEntryChildID { get; set; }
        public int ComponentID { get; set; }
        public string Comp_Name { get; set; }
        public int ComponentQty { get; set; }
        public double ComponentWeight { get; set; }
        public long RitemId { get; set; }
        public string RMName { get; set; }
        public string RMCode { get; set; }
        public int ScrapQty { get; set; }
        public double ScrapWeight { get; set; }
        public int TotalWorkingQty { get; set; }
        public double TotalWorkingWeight { get; set; }
        public int TotalScrapQty { get; set; }
        public double TotalScrapWeight { get; set; }
        public int SNo { get; set; }
        public int Qty { get; set; }
        public double Weight { get; set; }
        public int StoreId { set; get; }
        public string StoreName { get; set; }
        public string Recovery { get; set; }
        public double CurrentStock { get; set; }
    }
}
