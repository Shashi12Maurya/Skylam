using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewRMSale
    {
        public long RMSaleMasterId { get; set; }
        public long BranchId { get; set; }
        public long BuyerId { get; set; }
        public string RMSaleNo { get; set; }
        public long RMSaleSNo { get; set; }
        public DateTime RMSaleDate { get; set; }
        public double NetAmount { get; set; }
        public double TotalIGST { get; set; }
        public double TotalCGST { get; set; }
        public double TotalSGST { get; set; }
        public double TotalAmountAfterTax { get; set; }
        public string Amtwords { get; set; }
        public long RMSaleChildId { get; set; }
        public long RItemId { get; set; }
        public long SupplierId { get; set; }
        public long RackId { get; set; }
        public string LotNo { get; set; }
        public string HSNCode { get; set; }
        public double RMSaleQty { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public double IGSTAmt { get; set; }
        public double SGSTAmt { get; set; }
        public double CGSTAmt { get; set; }
        public double AmountAfterTax { get; set; }
        public int Tax { get; set; }
        public string BranchName { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string SupplierName { get; set; }
        public string SupplierCode { get; set; }
        public string RackNo { get; set; }
        public string BranchCode { get; set; }
        public string Full_Name { get; set; }
        public string CategoryName { get; set; }
        public long CategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public long SubCategoryID { get; set; }
        public string UName { get; set; }
        public string TaxFullName { get; set; }
        public int UnitId { set; get; }


    }
}
