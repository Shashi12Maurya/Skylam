using System;

namespace ERP.Domain.Entities
{
    public partial class ViewImportFormList
    {
        public long ImportFormMasterID { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int CurrencyId { get; set; }
        public string CName { get; set; }
        public double Conversion { get; set; }
        public string BillOfEntryNo { get; set; }
        public DateTime BillOfEntryDate { get; set; }
        public double TotalFreight { get; set; }
        public double TotalInsurance { get; set; }
        public double TotalQty { get; set; }
        public double TotalAmountRs { get; set; }
        public double ClearingCharges { get; set; }

        public string BranchCode { get; set; }
        public string SupplierName { get; set; }
        public long ImportFormChildID { get; set; }
        public long RitemID { get; set; }
        public string Full_Name { get; set; }
        public string Code { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }
        public double Qty { get; set; }
        public string CostUnitSName { get; set; }
        public double Rate { get; set; }
        public double AmountIn { get; set; }
        public double AmountInRs { get; set; }
        public double Freight { get; set; }
        public double Insurance { get; set; }
        public double CustomDutyPer { get; set; }
        public double CustomDuty { get; set; }
        public double CessPer { get; set; }
        public double CessAmt { get; set; }
        public double IGSTAssesibleValue { get; set; }
        public double IGSTRate { get; set; }
        public double IGSTAmt { get; set; }
        public double ClearingDeliveryChrgs { get; set; }
        public double LandingCost { get; set; }
        public double LandingCostPerUOM { get; set; }
    }
}
