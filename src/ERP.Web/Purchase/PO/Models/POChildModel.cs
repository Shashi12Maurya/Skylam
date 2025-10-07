using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.PO.Models
{
    public partial class POChildModel
    {
        public long POChildID { get; set; }
        public long POID { get; set; }
        public int SNo { get; set; }
        public int RItem_Id { get; set; }
        public double Qty { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
        public string RDesc { get; set; }
        public long SupplierId { get; set; }

        public string HSNCode { get; set; }
        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public double FactoryQty { set; get; }
        public string FactoryUnit { set; get; }
        public double ConversionFactor { get; set; }

        public String RMCode { set; get; }
        public String Full_Name { set; get; }
        public String RMSubCategory { set; get; }
        public SelectList RMList { set; get; }

        public long IsPOChildGRNExist { set; get; }


        public long ImportFormChildID { get; set; }
        public long RItemId { get; set; }
        public string Size { set; get; }
        public string Colour { set; get; }
        public double AmountIn { set; get; }
        public double AmountInRs { set; get; }
        public double Insurance { set; get; }
        public double Freight { set; get; }
        public double CustomDutyPer { set; get; }
        public double CustomDuty { set; get; }
        public double CessPer { set; get; }
        public double CessAmt { set; get; }
        public double IGSTAssesible { set; get; }
        public double ClearingDeliveryChrgs { set; get; }
        public double LandingCost { set; get; }
        public double LandingCostUOM { set; get; }
        public double IGSTRate { set; get; }
        public string CostUnitSName { set; get; }
        public double TotalQty { get; set; }
        public double TotalAmountRs { get; set; }
        public double TotalFreights { get; set; }
        public double TotalInsurances { get; set; }
        public double TotalClearingChrgs { get; set; }
        public long ImportFormMasterID { get; set; }

        public double ActualRate { get; set; }
        public double LineDiscountPer { set; get; }
        public double LineDiscountAmount { set; get; }
        public List<PORMSechdulingModel> PORMSechdulingModel { get; set; }
    }
    public partial class PORMSechdulingModel
    {
        public long PORMSchedulingId { get; set; }
        public long POChildId { get; set; }
        public long RitemId { get; set; }
        public long SupplierId { get; set; }
        public long BranchId { get; set; }
        public long POID { get; set; }
        public double ScheduleQty { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string Code { get; set; }
        public int SNo { get; set; }
        public string Name { get; set; }
        public string BranchCode { get; set; }
        public string SupplierName { get; set; }

    }
}
