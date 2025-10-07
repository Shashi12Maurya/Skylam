using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Invoice.Models
{
    public class InvoiceModel
    {
        //Invoice  
        public long InvoiceID { get; set; }
        public long InvoiceSNo { get; set; }
        [Display(Name = "Invoice No.")]
        public string InvoiceNo { get; set; }
        [Display(Name = "Invoice Date")]
        public DateTime InvoiceDate { get; set; }
        [Display(Name = "Packing")]
        public long PackingID { get; set; }
        [Display(Name = "Order No")]
        public string OrderNo { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerID { get; set; }
        public int CompanyId { get; set; }
        [Display(Name = "Currency")]
        public int CID { get; set; }

        [Display(Name = "Consignee")]
        public long ConsigneeId { get; set; }
        public SelectList ConsigneeList { get; set; }
        [Display(Name = "Consignee Address")]
        public string ConsigneeAdd { get; set; }

        public long NotifyId { get; set; }
        public SelectList NotifyList { get; set; }
        [Display(Name = "Pre-carriage by")]
        public string Precarrigeby { get; set; }
        [Display(Name = "Place of receipt by pre-carrier")]
        public string PlaceofReceipt { get; set; }
        [Display(Name = "Vessel/Flight No")]
        public string VesselFlightNo { get; set; }
        [Display(Name = "Port Of Loading")]
        public string PortofLoading { get; set; }
        [Display(Name = "Port Of Discharge")]
        public string PortofDischarge { get; set; }
        [Display(Name = "Delivery")]
        public string PortofDelivery { get; set; }
        [Display(Name = "Awb/b/I No")]
        public string AwbbINo { get; set; }
        [Display(Name = "Buyer's OrderNo & Date")]
        public string BuyerOrderno { get; set; }
        [Display(Name = "Other References")]
        public string OtherRefrence { get; set; }
        [Display(Name = "Buyer (If Other than Consignee)")]
        public string BuyerifOther { get; set; }
        [Display(Name = "Country of Origin of Goods")]
        public string CountryofOrigin { get; set; }
        [Display(Name = "Country of Final Destination")]
        public string CountryofDestination { get; set; }
        [Display(Name = "Final Destination")]
        public string FinalDestination { get; set; }
        [Display(Name = "Terms of Delivery")]
        public long DeliveryTermId { get; set; }
        public SelectList DeliveryTermList { get; set; }
        public string InvoiceType { get; set; }
        public string ExporterRefrence { get; set; }
        [Display(Name = "Terms of Payment")]
        public long PaymentTermId { get; set; }
        public SelectList PaymentTermList { get; set; }
        public string BLAWB { get; set; }

        [Display(Name = "Mode of Shipment")]
        public int FOBCIFID { get; set; }
        public SelectList FOBCIFList { set; get; }

        [Display(Name = "Mode Of Shipment")]
        public string Transport { get; set; }
        public string PackingRemark { get; set; }

        [Display(Name = "Total Qty")]
        public int TotalQty { get; set; }
        [Display(Name = "Total Amount")]
        public double TotalAmount { get; set; }
        [Display(Name = "Packing Marks")]
        public string PackingMarks { get; set; }
        [Display(Name = "Shipping Marks")]
        public string ShippingMarks { get; set; }
        [Display(Name = "Cartons Dimension  ")]
        public string CartonsDimension { get; set; }
        [Display(Name = "No. Of Cartons")]
        public int TotalCarton { get; set; }
        [Display(Name = "Tot. Gross Wt")]
        public double GrossWeight { get; set; }
        [Display(Name = "Total Net Weight")]
        public double NetWeight { get; set; }
        [Display(Name = "CBM")]
        public double CBM { get; set; }
        [Display(Name = "User CBM")]
        public double UserCBM { get; set; }
        public double Freight { get; set; }

        [Display(Name = "Less Discount")]
        public double LessDiscount { get; set; }
        public DateTime CustomPIDate { get; set; }
        public string AccountNo { get; set; }
        public string CustomPITerm { get; set; }
        public string CustomPIPayment { get; set; }

        [Display(Name = "Invoice Amt.")]
        public double InvoiceAmount { get; set; }
        public string AmtWords { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public int EditMode { get; set; }
        public string Unit { get; set; }
        [Display(Name = "Advance Amt.")]
        public double AdvanceAmount { get; set; }
        [Display(Name = "Reference")]
        public string Reference { get; set; }
        public List<InvoiceChildModel> InvoiceChildModel { get; set; }


        public SelectList PackingNoList { get; set; }

        [Display(Name = "Buyer")]
        public string BuyerName { get; set; }
        public SelectList BuyerList { get; set; }

        [Display(Name = "Currency")]
        public string CSName { get; set; }

        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }

        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList FinalDestinationList { get; set; }
        public SelectList CurrencyList { get; set; }
        public SelectList SessionList { get; set; }

        [Display(Name = "Date From")]
        public DateTime DateFrom { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }

        [Display(Name = "Date To")]
        public DateTime DateTo { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }

        [Display(Name = "Product/Code")]
        public string Name { get; set; }

        //[Display(Name = "LUT / GST")]
        public int LutGstId { get; set; }
        public SelectList LutGstList { set; get; }

        public double TaxPercentage { get; set; }
        public double ExcRate { get; set; }
        public string W_P { get; set; }

        [Display(Name = "Other References (For LUT):")]
        public string OtherRefrenceLUT { get; set; }

        [Display(Name = "Total Tax(INR)")]
        public double TotalTaxINR { get; set; }
        [Display(Name = "After Tax(INR)")]
        public double TotalAmountAfterTax { get; set; }
        [Display(Name = "Total Amt(INR)")]
        public double TotalAmountINR { get; set; }
        public string AmtWordsINR { get; set; }
        [Display(Name = "Exporter Name")]
        public string ExporterName { get; set; }
        [Display(Name = "Exporter Address")]
        public string ExporterAddress { get; set; }
        [Display(Name = "GST State")]
        public string GSTState { get; set; }
        [Display(Name = "PAN NO")]
        public string PANNO { get; set; }
        [Display(Name = "GST Pay.Status")]
        public string GSTPaymentStatusText { get; set; }
        [Display(Name = "Drawback Declaration")]
        public string DrawbackDeclaration { get; set; }
        [Display(Name = "Tax Credit Declaration")]
        public string InputTaxCreditDeclaration { get; set; }
        [Display(Name = "Customer Risk")]
        public string CustomerRiskText { get; set; }
        [Display(Name = "Bank Charges")]
        public string BankChargesText { get; set; }
        [Display(Name = "Goods Despatched")]
        public string GoodsDespatchedText { get; set; }
        [Display(Name = "Jurisdiction")]
        public string JurisdictionText { get; set; }
        [Display(Name = "Shipment Under")]
        public string ShipmentUndertext { get; set; }
        [Display(Name = "Declaration")]
        public string DeclarationText { get; set; }

        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public string BranchName { get; set; }
        [Display(Name = "State")]
        public string BranchState { get; set; }
        public int BranchStateId { get; set; }
        public SelectList BranchList { set; get; }
        [Display(Name = "State")]
        public string BuyerState { get; set; }
        public int BuyerStateId { get; set; }

        public string Tax { get; set; }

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
        public int TaxId { get; set; }
        public SelectList TaxList { set; get; }
        public double TaxPer { get; set; }
        public double TaxAmount { get; set; }
        public double SH { get; set; }
        public double Other { get; set; }
        public double RoundOff { get; set; }
        public double NetAmount { get; set; }
        public string BuyerAddress { get; set; }
        public bool ChkCopyRight { get; set; }
        public long SameAsInvoiceId { get; set; }
        public SelectList InvoiceList { set; get; }
        public long BuyerIfOtherThenConsigneeId { get; set; }
        public SelectList BuyerIfOtherThenConsigneeList { set; get; }
        public long PortOfDischargeId { get; set; }
        public SelectList PortOfDischargeList { set; get; }
        public long PortOfLoadingId { get; set; }
        public SelectList PortOfLoadingList { set; get; }
        public string NotifyAdd { get; set; }
        public string NotifyAdd2 { get; set; }

        [Display(Name = "Branch Address")]
        public string BranchAdd { get; set; }
        [Display(Name = "User Invoice No.")]
        public int UserInvoiceNo { get; set; }


        [Display(Name = "Delivery Note & Date")]
        public string DeliveryNoteDate { get; set; }

        [Display(Name = "Refrence No & Date")]
        public string RefrenceNoDate { get; set; }
        [Display(Name = "Delivery Terms Discription")]
        public string DeliveryTermDiscription { get; set; }
        [Display(Name = "e-Way Bill No")]
        public string EWayBillNo { get; set; }
        [Display(Name = "Dispatch Doc No")]
        public string DispatchDocNo { get; set; }
        [Display(Name = "Dispatch though")]
        public string DispatchThrough { get; set; }
        [Display(Name = "Motor Vehicle No.")]
        public string MotorVehicleNo { get; set; }

        [Display(Name = "Bill Of Lading/ LR-RR No.")]
        public string BillOfLading { get; set; }
        public string TaxAmtWords { get; set; }
        public long DispatchMasterId { get; set; }
        public string BuyerGSTIN { get; set; }

        [Display(Name = "Dispatch From")]
        public long DispatchBranchId { get; set; }
        public string DispatchBranchName { get; set; }
        public string DispatchBranchAddress { get; set; }
        public string DispatchBranchGSTIN { get; set; }
        public string DispatchBranchState { get; set; }
        public double PreviousBalance { get; set; }
        public double NetBalance { get; set; }
        public bool ChkDispatchBranch { get; set; }
        public int IsDispatchBranchId { get; set; }
        public double BillAmount { get; set; }
        public double BuyerInvoiceAmount { get; set; }
        public double TCSDeductAmount { get; set; }
        public long FitemId { get; set; }
        public SelectList ProductList { get; set; }
        public int Qty { get; set; }
        public List<DispatchInvoiceModel> DispatchInvoiceModel { get; set; }
        [Display(Name = "HSN Code")]
        public string HSNCode { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }

        public double ActualRate { get; set; }
        public double LineDiscountPer { set; get; }
        public double LineDiscountAmount { set; get; }
        public double FinalRate { set; get; }
        public long HSNId { get; set; }
        public int IsScrapInvoice { get; set; }
    }

    public class DispatchInvoiceModel
    {
        public long DispatchMasterId { get; set; }
    }
}