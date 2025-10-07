using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.MoveRMStock.Models
{
    public class MoveRMStockModel
    {
        public long MoveRMStockID { get; set; }

        [Display(Name = "Raw Material")]
        public long RitemID_From { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID_From { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID_From { get; set; }

        [Display(Name = "Stock OnRack")]
        public String StockOnRack { get; set; }

        [Display(Name = "Move Quantity")]
        public double Quantity { get; set; }

        [Display(Name = "RM Category")]
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public SelectList RMCategoryList { set; get; }

        [Display(Name = "RM Sub Category")]
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public SelectList RMSubCategoryList { set; get; }

        public string RMName { get; set; }
        public SelectList RMList { set; get; }

        public string SupplierName { get; set; }
        public SelectList SupplierList { set; get; }

        public string RackNo { get; set; }
        public SelectList RackNoList { set; get; }

        [Display(Name = "Raw Material")]
        public long RitemID_To { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID_To { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID_To { get; set; }


        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Display(Name = "Remark")]
        public string Remark { get; set; }


        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }

        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }

        [Display(Name = "Lot No")]
        public int LotId { get; set; }
        public string LotNo { get; set; }
        public SelectList LotNoList { get; set; }
        [Display(Name = "Store No")]
        public int StoreId { get; set; }
        public SelectList StoreList { get; set; }
        public List<MoveRMRackStockModel>  MoveRMRackStockModel { get; set; }
}
public partial class MoveRMRackStockModel
{
    public long RItemID { get; set; }
    public string Full_Name { get; set; }
    public string RMCode { get; set; }
    public double RequiredQty { set; get; }
    public string RequiredQtyUnit { set; get; }
    public int CostUnit { get; set; }
    public string CostUnitName { get; set; }
    public string CostUnitSName { get; set; }
    public string Title { get; set; }
    public double ReserveQty { set; get; }
    public double IssueQty { set; get; }
    public double BalanceQty { set; get; }
    public double RMStock { set; get; }
    public double RMCAmount { get; set; }
    public double IssueAmount { get; set; }
    public double ScrapUsesQty { set; get; }
    public long SupplierId { get; set; }
    public string SupplierName { get; set; }
    public string LotNo { get; set; }
    public double CurrentStock { get; set; }
    public long RackId { get; set; }
    public string RackNo { get; set; }
    public double Rate { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; }
    public string BranchCode { get; set; }
}
}