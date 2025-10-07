using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ERP.Web.Areas.ProductPO.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace  ERP.Web.Areas.POImport.Models
{
    public class POImportModel
    {
            public long POID { set; get; }
            [Display(Name = "PO No.")]
            public string PONO { set; get; }
            [Display(Name = "PO Date.")]
            public DateTime PODate { set; get; }
            [Display(Name = "Delivery Date")]
            public DateTime Dldate { get; set; }
            [Display(Name = "Supplier")]
            public long SupplierId { get; set; }
            public string SupplierName { get; set; }
            public string Mode { get; set; }
            public string Sref { get; set; }
            public string Orf { get; set; }
            public string Dispatch { get; set; }
            public string Destination { get; set; }
            public string Terms { get; set; }

            [Display(Name = "Remark")]
            public string PORemark { get; set; }

            public double TotalAmount { get; set; }
            public string Amtwords { get; set; }
            public string SessionYear { get; set; }
            public long UserId { get; set; }
            public int? PoAgainstOrder { get; set; }
            public int? IssuedBy { get; set; }

            public long? ItemId { get; set; }
            public string ItemCode { get; set; }
            public int? ChangeDilervery { get; set; }
            public DateTime? NewDate { get; set; }
            public string ReasonForChange { get; set; }
            [Display(Name = "Cancel Status")]
            public short? CancelStatus { get; set; }
            public string ReasonForModify { get; set; }
            public string MultipleOrders { get; set; }
            public int POSerial { get; set; }
            public int TaxId { get; set; }
            public int FreightTaxId { get; set; }

            public double RMTotal { get; set; }
            public double TaxAmount { get; set; }
            public double SH { get; set; }
            public double Other { get; set; }
            public double RoundOff { get; set; }
            public double NetAmount { get; set; }

            [Display(Name = "Freight & Insurance")]
            public double Freight { get; set; }
            public string Tax { get; set; }

            [Display(Name = "Raw Material")]
            public String RawMaterial { set; get; }
            public double Qty { set; get; }
            public string Unit { set; get; }
            public double Rate { set; get; }
            public double PORate { set; get; }
            public double Amount { set; get; }
            public string QtyUnit { set; get; }
            public string GrnQtyUnit { set; get; }
            public string BalQtyUnit { set; get; }
            public SelectList PONoList { set; get; }
            public SelectList SupplierList { set; get; }
            public SelectList RMCategoryList { set; get; }
            public SelectList RMSubCategoryList { set; get; }
            public SelectList RMList { set; get; }
            public SelectList TaxList { set; get; }


            [Display(Name = "Sub Category")]
            public int RMSubCategoryID { set; get; }
            [Display(Name = "RM Category")]
            public int RMCategoryID { set; get; }
            [Display(Name = "Raw Material")]
            public long RItem_ID { set; get; }
            public string Code { set; get; }    //rm code
            public string Name { set; get; }    //rm Name
            public double TaxRate { set; get; }

            public int EditMode { set; get; }
            public bool IsPOFromBOM { set; get; }

            public string Currency { set; get; }

            public int POStatus { get; set; }

            public DateTime SuggestedDate { get; set; }
            public int MinDays { set; get; }

            public int SNo { set; get; }

            //PODelayReport
            //public string SupplierName { get; set; }
            public string SupplierCode { get; set; }
            public long GRNID { get; set; }
            public string GRNNO { get; set; }
            public DateTime GRNDate { get; set; }
            public string BillNo { get; set; }
            public string ChallanNo { get; set; }
            public int DelayDay { get; set; }

            //PODelaySum
            public int TotalDays { get; set; }
            public int NoOfPO { get; set; }
            public int AvrageDelay { get; set; }

            //supplierDelay
            public int Days { get; set; }

            public SelectList DeliveryStatusList { set; get; }
            public SelectList CancelStatusList { set; get; }
            public SelectList SessionList { set; get; }
            public string DeliveryStatus { get; set; }
            [Display(Name = "Session Year")]
            public string Session_Year { get; set; }

            public int ChkPODateFromInt { get; set; }
            public bool ChkPODateFrom { get; set; }
            [Display(Name = "PO Date From")]
            public DateTime PODateFrom { set; get; }

            public int ChkPODateToInt { get; set; }
            public bool ChkPODateTo { get; set; }
            [Display(Name = "PO Date To")]
            public DateTime PODateTo { set; get; }

            public int ChkDeliveryDateInt { get; set; }
            public bool ChkDeliveryDate { get; set; }
            [Display(Name = "Delivery From")]
            public DateTime DeliveryDateFrom { set; get; }


            public int ChkDeliveryDateToInt { get; set; }
            public bool ChkDeliveryDateTo { get; set; }
            [Display(Name = "Delivery To")]
            public DateTime DeliveryDateTo { set; get; }
            [Display(Name = "RM Name")]
            public string RMName { get; set; }
            [Display(Name = "Month")]
            public int MonthId { get; set; }
            [Display(Name = "Year")]
            public int YearName { get; set; }

            public SelectList MonthList { get; set; }
            public SelectList YearList { get; set; }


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

            public double ConversionFactor { get; set; }
            [Display(Name = "FQty")]
            public double FactoryQty { set; get; }
            [Display(Name = "FUnit")]
            public string FactoryUnit { set; get; }

            [Display(Name = "PO Balance Type")]
            public int POBalaceTypeId { get; set; }
            public SelectList POBalaceTypeList { set; get; }

            [Display(Name = "Buyer")]
            public long BuyerId { get; set; }
            public SelectList GetBuyerCodeList { set; get; }

            [Display(Name = "Order")]
            public long OrderId { get; set; }
            public SelectList GetSaleOrderList { set; get; }
            // public string OrderIds { get; set; }


            public int ChkCreationDateInt { get; set; }
            public bool ChkCreationDate { get; set; }
            [Display(Name = "Create From")]
            public DateTime CreationDateFrom { set; get; }

            public int ChkCreationDateToInt { get; set; }
            public bool ChkCreationDateTo { get; set; }
            [Display(Name = "Create To")]
            public DateTime CreationDateTo { set; get; }

            public long POChildID { get; set; }
            [Display(Name = "PO Type")]
            public int POTypeId { get; set; }
            public SelectList POTypeList { get; set; }
            public int ByOrderBOM { set; get; }
            public int SupplierCurrencyId { get; set; }

            [Display(Name = "Approved Status")]
            public short? ApprovedStatus { get; set; }
            public SelectList ApprovedStatusList { set; get; }

            public long ApprovedBy { get; set; }
            public int IsApproved { get; set; }

            public SelectList SupplierCurrencyList { set; get; }



            public long ImportFormChildID { get; set; }

            [Display(Name = "Invoice No.")]
            public string InvoiceNo { set; get; }
            [Display(Name = "Invoice Date")]
            public DateTime InvoiceDate { set; get; }

            [Display(Name = "Bill Of Entry No.")]
            public string BillOfEntryNo { set; get; }

            [Display(Name = "Bill Of Entry Date")]
            public DateTime BillOfEntryDate { set; get; }

            [Display(Name = "Currency")]
            public int CurrencyId { get; set; }
            [Display(Name = "Total Freight")]
            public double TotalFreight { get; set; }

            [Display(Name = "Total Insurance")]
            public double TotalInsurance { get; set; }
            [Display(Name = "Total Clearing Chrgs")]
            public double ClearingCharges { get; set; }
            public double Conversion { get; set; }
            public SelectList CurrencyNameList { set; get; }

            public string Size { set; get; }
            public string Colour { set; get; }
            public double AmountIn { set; get; }
            public double AmountInRs { set; get; }
            public double Insurance { set; get; }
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

            [Display(Name = "Total Qty")]
            public double TotalQty { get; set; }

            [Display(Name = "Total AmountRs")]
            public double TotalAmountRs { get; set; }

            [Display(Name = "Total Freight")]
            public double TotalFreights { get; set; }

            [Display(Name = "Total Insurance")]
            public double TotalInsurances { get; set; }
            [Display(Name = "Total Clearing Chrgs")]
            public double TotalClearingChrgs { get; set; }
            public long ImportFormMasterID { get; set; }

            public int ChkInvoiceDateFromInt { get; set; }
            public bool ChkInvoiceDateFrom { get; set; }
            [Display(Name = " Date From")]
            public DateTime InvoiceDateFrom { set; get; }

            public int ChkInvoiceDateToInt { get; set; }
            public bool ChkInvoiceDateTo { get; set; }
            [Display(Name = " Date To")]
            public DateTime InvoiceDateTo { set; get; }

            public int ChkBillOfEntryDatefromInt { get; set; }

            public bool ChkBillOfEntryDateFrom { get; set; }
            [Display(Name = "Bill Date From")]
            public DateTime BillOfEntryDateFrom { set; get; }


            public int ChkBillOfEntryDateToInt { get; set; }
            public bool ChkBillOfEntryDateTo { get; set; }
            [Display(Name = "Bill Date To")]
            public DateTime BillOfEntryDateTo { set; get; }
            public double POQty { set; get; }

            [Display(Name = "Currency")]
            public int FooterCurrencyId { get; set; }
            public double FooterConversion { set; get; }
            public double FooterAmount { set; get; }
            public double ReceivedImportQty { set; get; }
            public double Balance { set; get; }
            [Display(Name = "UpComing PO In (Days)")]
            public int UpComingPOIn { set; get; }
            public SelectList GetBuyerNameList { set; get; }
            [Display(Name = "Ship To")]
            public long ShipToId { get; set; }
            public string ShipToAddress { set; get; }
            public SelectList ShipToList { set; get; }

            public double LineDiscountPer { set; get; }
            public double LineDiscountAmount { set; get; }
            public double ActualRate { set; get; }

            [Display(Name = "Freight Tax Per")]
            public double FreightTaxPer { get; set; }

            [Display(Name = "AfterTaxFreightAmt")]
            public double AfterTaxFreightAmt { get; set; }
            public string RDesc { get; set; }
            public List<POImportChildModel> POImportChildModel { get; set; }

    }
}