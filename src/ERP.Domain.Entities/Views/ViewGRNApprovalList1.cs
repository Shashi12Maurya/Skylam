using System;

namespace ERP.Domain.Entities
{
    public class ViewGRNApprovalList1
    {
        public long GRNID { get; set; }
        public long SupplierID { get; set; }
        public long POID { get; set; }
        public string GRNNO { get; set; }
        public DateTime GRNDate { get; set; }
        public string BillNo { get; set; }
        public string ChallanNo { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string Remark { get; set; }
        public long GRNSerial { get; set; }
        public double TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public int StoreID { get; set; }
        public int POManual { get; set; }
        public int Verify { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime ChallanDate { get; set; }
        public string BranchName { get; set; }
        public long BranchID { get; set; }
        public int GRNApprovalStatus { get; set; }
        public long GRNApprovalById { get; set; }
        public DateTime GRNApprovalDate { get; set; }
        public string ReferenceNumber { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public int CancelStatus { get; set; }

        public string SupplierName { get; set; }
        public string PONO { get; set; }
        public string UserName { get; set; }
        
    }
}
