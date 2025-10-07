using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SaleOrder.Models
{
    public class OrderProductionPriorityModel
    {
        public long OrderProductionPriorityId { get; set; }
        [Display(Name = "Priority Date")]
        public DateTime OrderProductionPriorityDate { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        [Display(Name = "Order")]
        public long OrderMasterID { get; set; }
		[Display(Name = "Order No.")]
		public string OrderNo { set; get; }
		public int Priority { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }

		public bool ChkOrderProductionPriorityDateFrom { get; set; }
		public int ChkOrderProductionPriorityDateFromInt { get; set; }
		[Display(Name = " Date From")]
		public DateTime OrderProductionPriorityDateFrom { set; get; }
		//Search Date To
		public bool ChkOrderProductionPriorityDateTo { get; set; }
		public int ChkBOrderProductionPriorityDateToInt { get; set; }
		[Display(Name = " Date To")]
		public DateTime OrderProductionPriorityDateTo { set; get; }
		public SelectList BuyerList { get; set; }
        public SelectList OrderNoList { get; set; }
        public string BuyerName { get; set; }
        public double Qty { get; set; }
        public DateTime OrderDate {  get; set; }
        public string Code {  get; set; }


    }
}
