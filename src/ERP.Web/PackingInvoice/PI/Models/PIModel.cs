using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.PI.Models
{
    public class PIModel
    {
        //pimaster  
        public long PIMasterId { get; set; }
        public long PISNo { get; set; }
        [Display(Name = "PI No.")]
        public string PINo { get; set; }
        [Display(Name = "PI Date")]
        public DateTime PIDate { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerID { get; set; }

        [Display(Name = "Consignee")]
        public long ConsigneeId { get; set; }
        public SelectList ConsigneeList { get; set; }
        [Display(Name = "Consignee Address")]
        public string ConsigneeAdd { get; set; }

        public long CID { get; set; }              //currency id
        [Display(Name = "Order No.")]
        public long OrderId { get; set; }
        public int CompanyId { get; set; }
        public long BranchId { get; set; }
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
        public string Terms { get; set; }
        public string ExporterRefrence { get; set; }
        [Display(Name = "Payment")]
        public string PayemntTerm { get; set; }
        public string BLAWB { get; set; }

        [Display(Name = "Mode of Shipment")]
        public int FOBCIFID { get; set; }
        public SelectList FOBCIFList { set; get; }

        public DateTime CustomPIDate { get; set; }
        public string AccountNo { get; set; }
        public string CustomPITerm { get; set; }
        public string CustomPIPayment { get; set; }
        [Display(Name = "Mode Of Shipment")]
        public string Transport { get; set; }
        public string PIRemark { get; set; }
        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }
        [Display(Name = "PI Amt.")]
        public double PIAmount { get; set; }
        public string AmtWords { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }

        public int EditMode { get; set; }

        public List<PIChildModel> PIChildModel { get; set; }

        //Buyer 
        [Display(Name = "Buyer")]
        public string BuyerName { get; set; }
        //currency
        [Display(Name = "Currency")]
        public string CSName { get; set; }
        public SelectList BuyerList { get; set; }

        //Sale Order
        [Display(Name = "Order")]
        public SelectList OrderNoList { get; set; }
        [Display(Name = "Order No")]
        public string OrderNo { get; set; }

        //ProductDetails
        //public string Code { get; set; }
        [Display(Name = "Product")]
        public string Name { get; set; }
        //public string Description { get; set; }
        //public string Color { get; set; }
        //public long FitemID { get; set; }
        //[Display(Name = "SubCategory")]
        //public long ProductSubCategoryID { get; set; }
        //public SelectList ProductSubCategoryList { get; set; }
        //public SelectList ProductCodeList { get; set; }
        //public string PhotoPath { get; set; }

        //public string Unit { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }

    }
}