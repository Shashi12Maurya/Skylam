using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewProductPOForProductGRN
    {
        public long ProductPOChildId { get; set; }
        public long ProductPOId { get; set; }
        public long FItemId { get; set; }
        public double ProductPOQty { get; set; }
        public double ProductPORate { get; set; }
        public double ProductPOAmount { get; set; }
        public int TaxId { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public string ProductPONo { get; set; }
        public DateTime ProductPODate { get; set; }
        //public long OrderId { get; set; }
        public long BranchId { get; set; }
        public long SupplierId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public string SupplierName { get; set; }
        public string SupplierCode { get; set; }
        //public string OrderNo { get; set; }
        public double GRNQty { get; set; }
        //public int SizeId { get; set; }
        //public int ColorId { get; set; }
        //public string ProductSizeName { get; set; }
        //public string CLName { get; set; }
    }
}
