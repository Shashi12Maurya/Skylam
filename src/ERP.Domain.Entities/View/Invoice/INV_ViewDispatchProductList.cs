using System;

namespace ERP.Domain.Entities
{
    public partial class INV_ViewDispatchProductList
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public string DispatchNo { get; set; }
        //public DateTime DispatchDate { get; set; }
        public int DispatchCompleteStatus { get; set; }
        //public int UserId { get; set; }
        public int Quantity { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string BuyerName { get; set; }
        public string GradeCode { get; set; }
        //public DateTime DispatchCompleteDate { get; set; }
        public long OrderMasterId { get; set; }
        public string USName { get; set; }
        public string ProductHSNCode { get; set; }
        public int ProductTaxId { get; set; }
        public double TaxPer { get; set; }
        //public string TaxName { get; set; }
        //public string TaxFullName { get; set; }
        //public int HSNId { get; set; }
        public int ProductHSNId { get; set; }
        public int BuyerStateId { get; set; }
        public string BuyerStateName { get; set; }
        public int CID { get; set; }
        public string CSName { get; set; }
        public string BuyerAddress { get; set; }
        public double Price { get; set; }
        public string Declaration1 { get; set; }
        public string Declaration2 { get; set; }
        public string Declaration3 { get; set; }
        //public string BankDetails { get; set; }
        //public string DispatchOrderNo { get; set; }
        public string VehicleNo { get; set; }
        public string BuyerGSTIN { get; set; }
    }
}