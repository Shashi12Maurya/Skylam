using System;

namespace ERP.Domain.Entities
{
    public partial class ViewForPGPPrint
    {
        public long OrderId { get; set; }
        public string OrderNo { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string PlanNo { get; set; }
        public long PGPMasterId { get; set; }
        public long PGPSerialNo { get; set; }
        public string PGPNo { get; set; }
        public long ContractorID { get; set; }
        public DateTime PGPDate { get; set; }
        public int ProcessID { get; set; }
        public int UserId { get; set; }
        public string ProcessName { get; set; }
        public string Code { get; set; }
        public int Comp_Id { get; set; }
        public string Comp_Name { get; set; }
        public int Comp_Qty { get; set; }
        public string Remark { get; set; }
        public long FitemId { get; set; }
        public DateTime EstimatedRecieveDate { get; set; }
        public long PGPChildId { get; set; }
        public int Qty { get; set; }
        public string SizeName { get; set; }
        public string Color { get; set; }
        public long PlanChildId { get; set; }
        public long ToBranchId { get; set; }
        public long FromBranchId { get; set; }
        public string SessionYear { get; set; }
        public double TotalProdQty { get; set; }
        public double TotalCompQty { get; set; }
        public string ToBranch { get; set; }
        public string FromBranch { get; set; }
        public string ContractorName { get; set; }
        public long PlanId { get; set; }
    }
}
