using System;

namespace ERP.Domain.Entities
{
    public partial class TblDryerPlanChild
    {
        public long DryerPlanChildId { get; set; }
        public string MasterCode { get; set; } 
        public double NoOfSheets { get; set; }
       
        public string Remarks { get; set; }
        public long DryerPlanMasterId { get; set; }
        public long OrderID { get; set; }
        public long ItemID { get; set; }
        public virtual TblDryerPlanMaster TblDryerPlanMaster { get; set; }
        public int RCId {  get; set; }
       



    }
}
