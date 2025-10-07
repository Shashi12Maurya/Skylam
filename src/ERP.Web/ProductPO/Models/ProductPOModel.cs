using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductPO.Models
{
    public class ProductPOModel
    {
        [Display(Name = "Product PO")]
        public long ProductPOId { get; set; }
        public int ProductPOSNo { get; set; }
        [Display(Name = "Product PO No.")]
        public string ProductPONo { get; set; }
        [Display(Name = " PO Date")]
        public DateTime ProductPODate { get; set; }
        public string PaymentTerm { get; set; }
        public string DeliveryTerm { get; set; }
        public string Transport { get; set; }
        public string Remark { get; set; }

        [Display(Name = "Delivery Date")]
        public DateTime Dldate { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string Destination { get; set; }
        public string Terms { get; set; }

        [Display(Name = "Remark")]
        public string PORemark { get; set; }
        public double TotalAmount { get; set; }
        public string Amtwords { get; set; }
        public string SessionYear { get; set; }
        public long UserId { get; set; }
        public int TaxId { get; set; }
        public double RMTotal { get; set; }
        public double TaxAmount { get; set; }
        public double SH { get; set; }
        public double Other { get; set; }
        public double RoundOff { get; set; }
        public double NetAmount { get; set; }

        [Display(Name = "Freight & Insurance")]
        public double Freight { get; set; }
        public string Tax { get; set; }
        public double Qty { set; get; }
        public string Unit { set; get; }
        public double Rate { set; get; }
        public double PORate { set; get; }
        public double Amount { set; get; }
        public List<ProductPOChildModel> ProductPOChildModel { get; set; }
        public SelectList SupplierList { set; get; }
        public SelectList TaxList { set; get; }
        public string Code { set; get; }    //rm code
        public string Name { set; get; }    //rm Name
        public double TaxRate { set; get; }
        public int EditMode { set; get; }
        public string Currency { set; get; }
        public SelectList DeliveryStatusList { set; get; }
        public SelectList CancelStatusList { set; get; }
        public SelectList SessionList { set; get; }
        public string DeliveryStatus { get; set; }
        [Display(Name = "Session Year")]
        public string Session_Year { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateFrom { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public bool ChkDateTo { get; set; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public int ChkDeliveryDateToInt { get; set; }
        public bool ChkDeliveryDateTo { get; set; }
        [Display(Name = "Delivery To")]
        public DateTime DeliveryDateTo { set; get; }
        [Display(Name = "Payment Term")]
        public int PTId { get; set; }
        [Display(Name = "Payment Term")]
        public string PT { get; set; }
        public SelectList PaymentTermList { get; set; }
        [Display(Name = "Delivery Term")]
        public int DTId { get; set; }
        [Display(Name = "Delivery Term")]
        public string DT { get; set; }
        public SelectList DeliveryTermList { get; set; }
        [Display(Name = "Transport")]
        public int POTransportId { get; set; }
        [Display(Name = "Transport")]
        public string POTransport { get; set; }
        public SelectList TransportList { get; set; }
        public string Declaration { get; set; }
        [Display(Name = "For Any Query")]
        public string ForAnyQuery { get; set; }
        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public string BranchName { get; set; }
        [Display(Name = "State")]
        public string BranchState { get; set; }
        public int BranchStateId { get; set; }
        public SelectList BranchList { set; get; }
        [Display(Name = "State")]
        public string SupplierState { get; set; }
        public int SupplierStateId { get; set; }
        [Display(Name = "Currency")]
        public string SupplierCurrency { set; get; }
        public int HSNId { get; set; }
        public string HSNCode { get; set; }
        public double TaxPer { get; set; }
        [Display(Name = "Total IGST")]
        public double TotalIGST { get; set; }
        [Display(Name = "Total CGST")]
        public double TotalCGST { get; set; }
        [Display(Name = "Total SGST")]
        public double TotalSGST { get; set; }
        [Display(Name = "IGST %")]
        public double IGSTPer { get; set; }
        [Display(Name = "IGST")]
        public double IGSTAmt { get; set; }
        [Display(Name = "CGST %")]
        public double CGSTPer { get; set; }
        [Display(Name = "CGST")]
        public double CGSTAmt { get; set; }
        [Display(Name = "SGST %")]
        public double SGSTPer { get; set; }
        [Display(Name = "SGST")]
        public double SGSTAmt { get; set; }
        [Display(Name = "After Tax")]
        public double AmtAfterTax { get; set; }
        [Display(Name = "Total Amount After Tax")]
        public double TotalAmtAfterTax { get; set; }
        [Display(Name = "FQty")]
        public double FactoryQty { set; get; }
        [Display(Name = "FUnit")]
        public string FactoryUnit { set; get; }
        [Display(Name = "PO Type")]
        public int POTypeId { get; set; }
        public SelectList POTypeList { get; set; }
        public int SupplierCurrencyId { get; set; }
        public SelectList SupplierCurrencyList { set; get; }
        [Display(Name = "Currency")]
        public int CurrencyId { get; set; }
        [Display(Name = "Total Freight")]
        public double TotalFreight { get; set; }
        public SelectList CurrencyNameList { set; get; }
        [Display(Name = "Product")]
        public long ProductId { get; set; }
        public string Product { get; set; }
        public SelectList ProductList { get; set; }
        public SelectList ProductPONoList { get; set; }
        public string DeclarationHide { get; set; }
    }
}