using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Packing.Models
{
    public class PackingModel
    {
        //PackingMaster
        [Display(Name = "Packing")]
        public long PackingID { get; set; }
        //[Display(Name = "Buyer")]
        //public long BuyerID { get; set; }
        [Display(Name = "Packing No.")]
        public string PackingNo { get; set; }
        public long PackingSerial { get; set; }
        [Display(Name = "Packing Date")]
        public DateTime PackingDate { get; set; }
        public int TotalPackingQty { get; set; }
        public int IsWeigh { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public int TotalCarton { get; set; }

        public int EditMode { get; set; }

        public SelectList PackingNoList { get; set; }

        public List<PackingChildModel> PackingChildModel { get; set; }
        public List<OrderItemsForPackingModel> OrderItemsForPackingModel { get; set; }

        //Packing Child
        public long PackingChildID { get; set; }
        //public long OrderChildID { get; set; }
        //[Display(Name = "Carton No.")]
        //public int CartonNo { get; set; }

        public SelectList DimensionList { get; set; }
        [Display(Name = "Item In Carton")]
        public int PackingQty { get; set; }
        public int SNo { get; set; }

        //Buyer 
        [Display(Name = "Buyer")]
        public string BuyerName { get; set; }
        [Display(Name = "Currency")]
        public string BuyerCurrency { get; set; }
        public SelectList BuyerList { get; set; }

        //Sale Order

        public SelectList OrderNoList { get; set; }

        //ProductDetails
        public string Code { get; set; }
        public string Name { get; set; }
        //public string Description { get; set; }
        [Display(Name = "Color")]
        public string Color { get; set; }
        //[Display(Name = "Product")]

        //[Display(Name = "SubCategory")]
        //public long ProductSubCategoryID { get; set; }
        //public SelectList ProductSubCategoryList { get; set; }
        //public SelectList ProductCodeList { get; set; }
        //public string PhotoPath { get; set; }

        //saleorderchild 
        public string OrderNo { get; set; }

        //receivewpMaster
        public int ReceiveQty { get; set; }

        public int BalanceQty { get; set; }

        public string Unit { get; set; }

        //packingweight
        public long PackingWeightID { get; set; }
        public string Dimension { get; set; }
        [Display(Name = "Carton Weight")]
        public double CartonWeight { get; set; }
        [Display(Name = "Gross Weight")]
        public double GrossWeight { get; set; }
        [Display(Name = "Net Weight")]
        public double NetWeight { get; set; }

        //Invoice  
        [Display(Name = "Final Destination")]
        public string FinalDestination { get; set; }
        public long InvoiceID { get; set; }
        //public string Packingno { get; set; }
        //public long BuyerID { get; set; }
        [Display(Name = "Consignee")]
        public long ConsigneeId { get; set; }
        [Display(Name = "Consignee Address")]
        public string ConsigneeAdd { get; set; }
        public string Notify { get; set; }
        [Display(Name = "Pre-carriage by")]
        public string Precarrigeby { get; set; }
        [Display(Name = "Place of By Pre-carriage")]
        public string PlaceofReceipt { get; set; }
        public string VesselFlightNo { get; set; }
        [Display(Name = "Port Of Loading")]
        public string PortofLoading { get; set; }
        [Display(Name = "Port Of Discharge")]
        public string PortofDischarge { get; set; }
        [Display(Name = "Delivery")]
        public string PortofDelivery { get; set; }
        [Display(Name = "Invoice No.")]
        public string InvoiceNo { get; set; }
        public long InvoiceSNo { get; set; }
        [Display(Name = "Invoice Date")]
        public DateTime InvoiceDate { get; set; }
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
        public string Terms { get; set; }
        public long CID { get; set; }
        public string InvoiceType { get; set; }
        public string ExporterRefrence { get; set; }
        public string AmtWords { get; set; }
        //public string SessionYear { get; set; }
        //public int UserID { get; set; }
        [Display(Name = "Invoice Amt.")]
        public decimal InvoiceAmount { get; set; }
        [Display(Name = "Payment")]
        public string PayemntTerm { get; set; }
        public string BLAWB { get; set; }
        public string PackingRemark { get; set; }
        //public string TotalCarton { get; set; }
        [Display(Name = "Mode of Shipment")]
        public int FOBCIFID { get; set; }
        public SelectList FOBCIFList { set; get; }

        public int Grosswt { get; set; }
        public int Netwt { get; set; }
        public DateTime CustomPIDate { get; set; }
        public string AccountNo { get; set; }
        public string CustomPITerm { get; set; }
        public string CustomPIPayment { get; set; }

        [Display(Name = "Mode Of Shipment")]
        public string Transport { get; set; }

        [Display(Name = "Awb/b/I No")]
        public string AwbbINo { get; set; }


        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public SelectList ConsigneeList { get; set; }

        [Display(Name = "Invoice/PackingList")]
        public int Inv_Pack { get; set; }
        public SelectList Invoice_Packing { get; set; }

        [Display(Name = "No. Of Cartons")]
        public int NoOfCartons { get; set; }
        [Display(Name = "Packing Marks")]
        public string PackingMarks { get; set; }
        [Display(Name = "Shipping Marks")]
        public string ShippingMarks { get; set; }
        [Display(Name = "Total Gross Weight")]
        public double TotGrossWeight { get; set; }
        [Display(Name = "Total Net Weight")]
        public double TotNetWeight { get; set; }
        [Display(Name = "Total Vol.5")]
        public double TotalVol5 { get; set; }
        [Display(Name = "Total Vol.6")]
        public double TotalVol6 { get; set; }
        [Display(Name = "Cartons Dimension")]
        public string CartonsDimension { get; set; }
        public double Freight { get; set; }

        public long ReadyBoxesID { get; set; }
        [Display(Name = "TB No")]
        public long TBNo { get; set; }
        public int IsAir { get; set; }
        public int Qty { get; set; }
        public string Barcode { get; set; }

        [Display(Name = "Carton Dimension")]
        public string CartonDimensionNDesc { get; set; }

        public string Size { get; set; }
        public string CLName { get; set; }

        //ShoesCartonMaster
        public long ShoesCartonMasterId { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        [Display(Name = "Order")]
        public long OrderId { get; set; }
        public DateTime ShoesCartonDate { get; set; }
        [Display(Name = "No of Carton")]
        public long CartonNo { get; set; }
        public string BuyerCartonNo { get; set; }
        public string ExporterCode { get; set; }
        [Display(Name = "Dimension")]
        public int CartonId { get; set; }
        //public string Dimension { get; set; }
        //public int TotalQty { get; set; }
        //public DateTime EntryDate { get; set; }
        //public string SessionYear { get; set; }
        //public int UserId { get; set; }

        //ShoesCartonChild
        public long ShoesCartonChildId { get; set; }
        //public long ShoesCartonMasterId { get; set; }
        public long OrderChildId { get; set; }
        public long FitemId { get; set; }
        public int SizeId { get; set; }
        //public string Barcode { get; set; }
        //public int Qty { get; set; }
        //public int SNo { get; set; }

        public long CartonFrom { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }


        public int TemplateID { get; set; }

        public double ItemWeight { get; set; }
        public List<PackingCartonSticker> ListPackingCartonSticker { get; set; }

        [Display(Name = "PartyCode")]
        public string PartyCode { get; set; }
    }

    public class PackingCartonSticker
    {
        public int TemplateID { get; set; }
        public string ImagePath { get; set; }
    }
}