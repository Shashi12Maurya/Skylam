using System;

namespace ERP.Domain.Entities
{
    public class ViewProductGRNList
    {
        public long ProductGRNChildId { get; set; }
        public long ProductGRNId { get; set; }
        public long ProductPOChildId { get; set; }
        public double GRNQty { get; set; }
        public long SNo { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public long FItemId { get; set; }
        public int TaxId { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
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
        public string Name { get; set; }
        public string Code { get; set; }
        public string TaxName { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public string SupplierName { get; set; }
        public string SupplierCode { get; set; }
        public long ProductPOId { get; set; }
        public string ProductPONo { get; set; }
        public string BranchName { get; set; }
        //public long OrderId { get; set; }
        //public string OrderNo { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        //public string ProductSizeName { get; set; }
        //public string CLName { get; set; }
        public long ProductGRNQRLogId { get; set; }
        public long MasterBelongTo { get; set; }

        public long BelongTo { get; set; }
        public string UserName { get; set; }
    }
}
