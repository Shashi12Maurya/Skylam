using System;
namespace ERP.Domain.Entities
{
    public partial class ViewOperationCost
    {
        public long OperationCostID { get; set; }
        public long ProductID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double LabourCharge { get; set; }
        public int ComponentID { get; set; }
        public string Comp_Name { get; set; }
        public string ShortCode { get; set; }
        public int PCS { get; set; }
        public int ProcessID { get; set; }
        public string ProcessName { get; set; }
        public long BranchID { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public double Weight { get; set; }
        public double Average { get; set; }
        public double Rate { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public double TotalRate { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
    }
}
