using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDryerPlanPrint
    {
        public string MasterCode { get; set; }
        public int RCId { get; set; }
        public string RCName { get; set; }
        public double NoOfSheets { get; set; }
        public int ID { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
        public string DryerPlanNo { get; set; }
        public DateTime DryerPlanDate { get; set; }
        public long DryerPlanChildId { get; set; }
        public long DryerPlanMasterId { get; set; }
        public int DryerTypeId { get; set; }
        public string DryerType { get; set; }
    }
}
