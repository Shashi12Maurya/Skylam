using System;
using System.Collections.Generic;
namespace ERP.Domain.Entities
{
    public partial class TblDailyProductionEntryMaster
    {
        public long DailyProductionEntryID { get; set; }
        public long DepartmentID { get; set; }
        public long FitemID { get; set; }
        public string EntryNo { get; set; }
        public DateTime ProductionEntryDate { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int SerialNo { get; set; }
        public int TotalWorkingQty { get; set; }
        public double TotalWorkingWeight { get; set; }
        public int TotalScrapQty { get; set; }
        public double TotalScrapWeight { get; set; }
        public int StoreId { set; get; }
        public virtual ICollection<TblDailyProductionEntryChild> TblDailyProductionEntryChild { get; set; }
    }
}
