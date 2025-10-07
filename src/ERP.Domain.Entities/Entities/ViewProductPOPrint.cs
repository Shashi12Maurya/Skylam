using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductPOPrint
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
        public string UserName { get; set; }
        public string CompanyName { get; set; }
        public long FItemId { get; set; }
        public double ProductPOQty { get; set; }
        public double ProductPORate { get; set; }
        public double ProductPOAmount { get; set; }
        public int TaxId { get; set; }
        public string HSNCode { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public string Name { get; set; }
        public string USName { get; set; }
        public string PhotoPath { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
        public string SupplierAddress { get; set; }
        public int SupplierStateId { get; set; }
        public string SupplierGSTN { get; set; }
        public string CompanyGSTN { get; set; }
        public int BranchStateId { get; set; }
        public string BranchAddress { get; set; }

    }
}
