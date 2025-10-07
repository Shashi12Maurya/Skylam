using System;

namespace ERP.Domain.Entities
{
    public class ViewSaleOrderDetails
    {
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public int Qty { get; set; }
       // public int Size { get; set; }               //sizeid
        //public string ProductSizeName { get; set; }

        public double Price { get; set; }
        public double Amount { get; set; }

        public long OrderMasterID { get; set; }
        public long OrderChildID { get; set; }
        //public string CLName { get; set; }

        public string PartyCode { get; set; }
        public string Barcode { get; set; }
        public string Logo { get; set; }
        public string Unit { get; set; }

        public string OrderNo { get; set; }
        public long BuyerId { get; set; }
        public DateTime OrderDate { get; set; }
        //public DateTime DeliveryDate { get; set; }
        public string Remark { get; set; }
        public int CancelStatus { get; set; }

        public int IssuedById { get; set; }
        public string RefrenceNo { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }

        public string RitemName { get; set; }
        public string RitemCode { get; set; }
        public long RitemId { get; set; }

        //public int BalanceQtyForWorkPlan { get; set; }

        public string PhotoPath { get; set; }

        //public string CName { get; set; }
        //public string CSName { get; set; }
        //public int CurrencyID { get; set; }

        public string OrderChildRemark { get; set; }
        //public DateTime ChildDeliveryDate { get; set; }
        //public int ChildTransportId { get; set; }
        //public string ChildTranportName { get; set; }
        public int SNo { get; set; }
       // public int MultipleTransport { get; set; }
        //public int MultipleDeliveryDate { get; set; }
        //public DateTime ChildMyDeliveryDate { get; set; }

        //public string FOBCIF { get; set; }
        //public int TransportId { get; set; }
        //public string TranportName { get; set; }

        public string CompanyName { get; set; }
        public string AddressWork { get; set; }
        public string Phone { get; set; }
        public string GSTN { get; set; }
        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }


        //public DateTime MyDeliveryDate { get; set; }
        //public string TransportCommments { get; set; }
        public int IsShoesOrder { get; set; }
        public string Paper1 { get; set; }
        public string Paper2 { get; set; }
        public string Fabric1 { get; set; }
        public string Fabric2 { get; set; }
        public string PRDWidth { get; set; }
        public string Thickness { get; set; }

        public int WPQty { get; set; }
        //public string WPRemark { get; set; }
        //public string GenderName { get; set; }

        //public long OrderSheetCloseId { get; set; }

        public long BranchId { get; set; }
        public string Consignee { get; set; }
        public string VoucherNo { get; set; }
        public DateTime ValidUPTo { get; set; }
        public string TYPE { get; set; }
        public int CreditDays { get; set; }
        public string TermsAndConditions { get; set; }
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
        public int TaxId { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public double DiscountPerSheet { get; set; }
        public string TaxName { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public string GradeCode { get; set; }
        public string BranchName { get; set; }
        public string TaxExcludedOrIncluded { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public int ProductStatusId { get; set; }
        public string ProductStatusName { get; set; }
        public long CurrentStock { get; set; }
        public int IsApproved { get; set; }
        public int ApprovedBy { get; set; }
        public DateTime ApprovedDate { get; set; }
        public string ApprovedByName { get; set; }
        public string MasterCode { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public string MasterFinish { get; set; }
        public int ThicknessId { get; set; }
        public string THName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerUPTTNo { get; set; }
        public string Texture { get; set; }
        public int DispatchWithQR { get; set; }
        //public int ReserveQty { get; set; }
        public int FinishDisplayLevel { get; set; }
        public int ThicknessDisplayLevel { get; set; }
        public long NumericItemCode { get; set; }
        public string ShortCode { get; set; }
        public long FactoryId { get; set; }
        public string FactoryName { get; set; }
        public int BuyerStateId { get; set; }
        public string BuyerStateCode { get; set; }
        public string BuyerStateName { get; set; }
        public int BranchStateId { get; set; }
        public string BranchStateCode { get; set; }
        public string BranchStateName { get; set; }
        public string PremiumType { get; set; }
        public int FreightTaxId { get; set; }
        public double FreightTaxPer { get; set; }
        public double AfterTaxFreightAmt { get; set; }
    }
}
