using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class DelLog_ProductGRNMaster
    {
        public long ProductGRNId { get; set; }
        public long SupplierId { get; set; }
        public long ProductGRNSNo { get; set; }
        public string ProductGRNNo { get; set; }
        public DateTime ProductGRNDate { get; set; }
        public string BillNo { get; set; }
        public string ChallanNo { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string Remark { get; set; }
        public double TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public double GrandTotal { get; set; }
        public string ReferenceNumber { get; set; }
        public long BranchId { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime ChallanDate { get; set; }
        public double TotalCGSTAmt { get; set; }
        public double TotalSGSTAmt { get; set; }
        public double TotalIGSTAmt { get; set; }
        public double TotalTaxAmt { get; set; }
        public double TotalAmtAfterTax { get; set; }
        public int DelUserId { get; set; }
        public DateTime DelDate { get; set; }
    }

   
}
