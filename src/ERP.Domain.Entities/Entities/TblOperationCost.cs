using System;
namespace ERP.Domain.Entities
{
    public partial class TblOperationCost
    {
        public long OperationCostID { get; set; }
        public long ProductID { get; set; }
        public double LabourCharge { get; set; }
        public int ComponentID { get; set; }
        public int PCS { get; set; }
        public int ProcessID { get; set; }
        public long BranchID { get; set; }
        public double Weight { get; set; }
        public double Average { get; set; }
        public double Rate { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserID { get; set; }
        public string SessionYear { get; set; }
        public double TotalRate { get; set; }
        public int SNo { get; set; }
    }
}
