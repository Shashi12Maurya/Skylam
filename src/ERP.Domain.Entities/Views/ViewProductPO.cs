using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductPO
    {

        public long ProductPOId { get; set; }
        public int ProductPOSNo { get; set; }
        public string ProductPONo { get; set; }
        public DateTime ProductPODate { get; set; }
        public int POTypeId { get; set; }
        public long BranchId { get; set; }
        public long SupplierId { get; set; }
        public int CurrencyId { get; set; }
        public DateTime DLDate { get; set; }
        public string PaymentTerm { get; set; }
        public string DeliveryTerm { get; set; }
        public string Transport { get; set; }
        public string Remark { get; set; }
        public string Declaration { get; set; }
        public string ForAnyQuery { get; set; }
        public double TotalIGST { get; set; }
        public double TotalCGST { get; set; }
        public double TotalSGST { get; set; }
        public string AMTWords { get; set; }
        public double RMTotal { get; set; }
        public double TaxAmount { get; set; }
        public double TotalAmtAfterTax { get; set; }
        public double SH { get; set; }
        public double Freight { get; set; }
        public double Other { get; set; }
        public double RoundOff { get; set; }
        public double NetAmount { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string BranchName { get; set; }
        public string CName { get; set; }
        public string CSName { get; set; }
        public string SupplierName { get; set; }
        public string SupplierCode { get; set; }

    }
}
