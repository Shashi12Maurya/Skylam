using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDryerPlanMasterList
    {
        public long DryerPlanMasterId { get; set; }
        public DateTime DryerPlanDate { get; set; }
        public string DryerPlanNo { get; set; }
        public string UserName { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public double NoOfSheets { get; set; }
        public int DryerTypeId { get; set; }
        public string DryerType { get; set; }

    }
}
