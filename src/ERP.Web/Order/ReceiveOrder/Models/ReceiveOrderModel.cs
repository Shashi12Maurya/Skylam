using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ReceiveOrder.Models
{
    public class ReceiveOrderModel
    {
		[Display(Name = "Dispatch")]
		public long DispatchMasterId { get; set; }
       
        public SelectList DispatchNoList { get; set; }
        [Display(Name = "Company")]
        public int ID { set; get; }
        public SelectList CompanyList { get; set; }
        public int TotalDocQty { get; set; }
        public double TotalRecv { get; set; }
        public double DifferIfAny { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public string OrderNo { get; set; }
        public string DispatchNo { get; set; }
        public string Code { get; set; }
        public long FitemId { get; set; }
        public List<ReceiveOrderChildModel> ReceiveOrderChildModel { get; set; }

        [Display(Name = "Factory")]
        public int FactoryId { get; set; }
        public SelectList FactoryList { set; get; }
        public long RackID { get; set; }
        public SelectList RackNoList { set; get; }
        public string QRCode { get; set; }
        public List<ViewDispatchForReceiveOrder> ViewDispatchForReceiveOrder { get; set; }



    }
    public class ReceiveOrderChildModel
    {
        public int DocQuantity { get; set; }
        public int RecvQty { get; set; }
        public String OrderNo { get; set; }
        public long RackID { get; set; }
        public String Code { get; set; }
        public long FitemId { get; set; }
        public long DispatchMasterId { get; set; }
        public string GradeCode { get; set; }
        public string QRCode { get; set; }
        public string RackNo { get; set; }
        public List<SubChildModel> SubChildren { get; set; }
     }
public class SubChildModel
{

        public long FitemId { get; set; }
        public int DocQuantity { get; set; }
        public long DispatchMasterId { get; set; }
        public string GradeCode { get; set; }
        public string QRCode { get; set; }
        public long RackID { get; set; }
        public string BatchNo { get; set; }
        public string ProductOpStockEntryDate { get; set; }
        public string VerifiedDate { get; set; }
        public string PRDQR { get; set; }
        public string Presss { get; set; }
        public int Delite { get; set; }
        public int SNo { get; set; }
        public string Reason { get; set; }
        public int VerifiedBy { get; set; }
        public long ErrorCodeId { get; set; }
        public long BatchSNo { get; set; }
        public string BatchPrefix { get; set; }
        public long PRDId { get; set; }
        public int SourceOfQR { get; set; }
        public int Verify { get; set; }
    }
}