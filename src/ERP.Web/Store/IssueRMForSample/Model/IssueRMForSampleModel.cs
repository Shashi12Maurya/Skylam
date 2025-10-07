using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.IssueRMForSample.Models
{
    public class IssueRMForSampleModel
    {
        public string ProductCode { get; set; }
        public long IssueRMSampleMasterId { get; set; }
        public SelectList CodeList { set; get; }

        [Display(Name = "Issue Date")]
        public DateTime IssueRMSampleDate { get; set; }

        [Display(Name = "Issue To")]
        public string IssueRMSampleTo { get; set; }
        [Display(Name = "Issue No")]
        public string IssueRMSampleNo { get; set; }

        [Display(Name = "Lot No.")]
        public int LotId { get; set; }
        [Display(Name = "Lot No.")]
        public string LotNo { get; set; }
        [Display(Name = "Current Stock")]
        public String CurrentStock { get; set; }

        [Display(Name = "Quantity")]
        public double Quantity { get; set; }
        [Display(Name = "Unit")]
        public string Unit { get; set; }

        public long IssueRMSampleSerialNo { get; set; }

        [Display(Name = "Sample")]
        public int FitemId { get; set; }

        [Display(Name = "Raw Material")]
        public long RitemID { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID { get; set; }

        public SelectList LotNoList { get; set; }


        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string SupplierName { get; set; }
        public string RackNo { get; set; }
        [Display(Name = "Rack Location")]
        public string RackLocation { get; set; }
        public string RMName { get; set; }
        [Display(Name = "RM Code")]
        public string RMCode { get; set; }
        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
        public SelectList RMList { set; get; }
        public SelectList SupplierList { set; get; }
        public SelectList SupplierList_to { set; get; }
        public SelectList RMList_to { set; get; }
        public SelectList RackNoList { set; get; }


        [Display(Name = "Qty On Rack")]
        public double QtyOnRack { get; set; }

        [Display(Name = "Side On Rack")]
        public double SideOnRack { get; set; }
        [Display(Name = "Issue Qty")]
        public double IssueQty { get; set; }
        [Display(Name = "Issue Side")]
        public double Issueside { get; set; }

        [Display(Name = "Issue Qty(SUnit)")]
        public double SQty { get; set; }
        public string SUnit { get; set; }
        public string FUnit { get; set; }
        public double ConversionFactor { get; set; }


        [Display(Name = "Current Stock")]
        public double CurrStock { get; set; }
        public string Comments { get; set; }
        public string CostUnitSName { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public long RItem_Id_For { get; set; }
        public string Remark { get; set; }

        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }

        [Display(Name = "Session Year")]
        public string SessionYear { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }

        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public int SNo { get; set; }
        public List<IssueRMForSampleChildModel> IssueRMForSampleChildModel { get; set; }

        public int SizeId { get; set; }
        public SelectList SizeList { set; get; }
        public double ReturnQty { get; set; }
        public double IssueRate { get; set; }
        public long IssueRMSampleChildId { get; set; }

        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public SelectList BranchList { get; set; }
    }

    public partial class IssueRMForSampleChildModel
    {
        public long IssueRMSampleChildID { get; set; }
        public long IssueRMSampleID { get; set; }
        public long RitemID { get; set; }
        public long RackID { get; set; }
        public long SupplierID { get; set; }
        public string LotNo { get; set; }
        public int CurrStock { get; set; }
        public double IssueQty { get; set; }
        public double IssueRate { get; set; }
        public double Amount { get; set; }
        public string Remark { get; set; }
        public int SNo { get; set; }
    }
}