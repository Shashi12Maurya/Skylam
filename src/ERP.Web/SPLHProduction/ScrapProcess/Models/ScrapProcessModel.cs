using ERP.Web.Areas.ReceiveOrder.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ScrapProcess.Models
{
    public class ScrapProcessModel
    {
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        public long ScrapProcessMasterID { set; get; }
        [Display(Name = "Shift")]
        public long ShiftId { get; set; }
        [Display(Name = "Process NO")]
        public string  ScrapProcessNo { set; get; }
        [Display(Name = "No Of Bag")]
        public int NoOfBag { set; get; }
        [Display(Name = "Weight Of Bag")]
        public int WeightOfBag { set; get; }
        [Display(Name = "Total Weight")]

        public long TotalWeight { set; get; }

        [Display(Name = "Process Date")]
        public DateTime ScrapProcessDate { set; get; }
        public DateTime EntryDate { set; get; }
        public SelectList RMList { get; set; }
        public SelectList ShiftList { get; set; }
        public int EditMode { set; get; }
        public int SNo { get; set; }


        public bool ChkProcessdatefrom { get; set; }
        public bool Chkdeliveryate { get; set; }
        public int ChkProcessDateFromInt { get; set; }
        public int ChkDeliveryDateInt { get; set; }
        public bool ChkProcessdateto { get; set; }
        public int ChkProcessDateIntto { get; set; }
        [Display(Name = "Scrap Process From")]
        public DateTime ProcessdateFrom { set; get; }
        [Display(Name = "Scrap Process To")]
        public DateTime ProcessDateTo { set; get; }
        public bool Chkdeliverydatefrom { get; set; }
        public int ChkDeliveryDateFromInt { get; set; }
        [Display(Name = "Delivery From")]
        public DateTime DeliveryDateFrom { set; get; }
        public bool Chkdeliverydateto { get; set; }
        public int ChkDeliveryDateIntto { get; set; }
        [Display(Name = "Delivery To")]
        public DateTime DeliveryDateTo { set; get; }
        public List<ScrapProcessChildModel> ScrapProcessChildModel { get; set; }
    }
    public class ScrapProcessChildModel
    {
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        public int NoOfBag { set; get; }
        public int WeightOfBag { set; get; }

        public long TotalWeight { set; get; }
    }
}