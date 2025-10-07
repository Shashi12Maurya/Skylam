using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SaleOrder.Models
{
    public partial class SaleOrderChildModel
    {
        public long OrderChildID { get; set; }
        public long OrderMasterID { get; set; }
        public long FitemId { get; set; }
        public int Qty { get; set; }
        public string Size { get; set; }
        public int SizeId { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }

        public string Color { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }

        public string PartyCode { set; get; }
        public string Barcode { set; get; }
        public string Logo { set; get; }

        public string OrderChildRemark { get; set; }
        public DateTime ChildDeliveryDate { get; set; }
        public int TransportId { get; set; }
        public string TransportName { get; set; }
        public string ChildTransportName { get; set; }
        public int SNo { get; set; }
        public DateTime ChildMyDeliveryDate { get; set; }

        public List<OrderItemsSize> OrderItemsSize { get; set; }

        public int RowTotalQty { get; set; }
        public double RowPrice { get; set; }
        public double RowAmount { get; set; }

        public SelectList TaxList { get; set; }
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
        [Display(Name = "Disc/Sheet")]
        public double DiscountPerSheet { set; get; }
        [Display(Name = "Terms And Condition")]
        public string TermsAndCondition { get; set; }
        public string GradeCode { get; set; }
        public string TaxExcludedOrIncluded { get; set; }
        public string BrandName { get; set; }
        public int BrandId { get; set; }
        public int ProductStatusId { get; set; }
        public string ProductStatusName { get; set; }
        public bool MainChkTaxExOrIn { get; set; }
        public bool ChkTaxExOrIn { get; set; }
        public string ThicknessName { get; set; }
        public int ThicknessId { get; set; }
    }

    public partial class OrderItemsSize
    {
        public long FitemId { get; set; }
        public int Qty { get; set; }
        public string Size { get; set; }
        public int SizeId { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
    }
    public partial class OrderReservationChildModel
    {
        public long ReservationChildId { get; set; }
        public long ProductId { get; set; }
        public long BrandId { get; set; }
        public string GradeCode { get; set; }
        public int OrderQuantity { get; set; }
        public int ReserveQuantity { get; set; }
        public int Balance { get; set; }
        public long ReservationMasterId { get; set; }
    }
}
