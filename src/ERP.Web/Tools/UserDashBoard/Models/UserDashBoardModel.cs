using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.UserDashBoard.Models
{
    public partial class UserDashBoardModel
    {
        public int UserDashBoardId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public SelectList UserList { set; get; }
        public int DashBoardPointId { get; set; }
        public int WithOutlogin { get; set; }
        public List<UserDashBoardRightModel> UserDashBoardRightModel { get; set; }
        public List<ViewUserDashBoard> ViewUserDashBoard { get; set; }

    }
    public partial class UserDashBoardRightModel
    {
        public bool Selected { get; set; }
        public int DashBoardPointId { get; set; }
        public string DashBoardPoint { get; set; }
    }
    public class OrderStatusModel
    {
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        public SelectList BuyerList { get; set; }
        [Display(Name = "Order No.")]
        public long OrderMasterId { get; set; }
        public string OrderNo { get; set; }
        public SelectList OrderNoList { get; set; }
        public int ColorId { get; set; }
        public int SizeId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string PartyCode { get; set; }
        public string ColorName { get; set; }
        public string ProductSize { get; set; }
        public string PhotoPath { get; set; }
        public int ExtraQty { get; set; }
        public int Qty { get; set; }
        public string Unit { get; set; }

        public long ProductionJobworkId { get; set; }
        [Display(Name = "User Jobwork No.")]
        public int JobworkSerialNo { get; set; }
        [Display(Name = "Jobwork No.")]
        public string JobworkNo { get; set; }
        [Display(Name = "Jobwork Date")]
        public DateTime JobworkDate { get; set; }
        [Display(Name = "Contractor")]
        public long ContractorId { get; set; }
        [Display(Name = "Process")]
        public int ProcessId { get; set; }
        [Display(Name = "Process Name")]
        public string ProcessName { get; set; }
        public SelectList ProcessList { get; set; }


        [Display(Name = "Total Qty")]
        public int TotalQty { get; set; }
        [Display(Name = "Total Amount")]
        public double TotalAmount { get; set; }
        public int IsRMRequired { get; set; }
        public bool RdoIsRMRequired { get; set; }
        [Display(Name = "RM")]
        public long FItemId { get; set; }
        public int EditMode { get; set; }
        public string SessionYear { get; set; }
        public List<OrderStatusProcessModel> OrderStatusProcessModel { get; set; }
        [Display(Name = "Jobwork Date From")]
        public DateTime JobworkDateFrom { get; set; }
        [Display(Name = "Jobwork Date To")]
        public DateTime JobworkDateTo { get; set; }
        public bool ChkJobworkDatefrom { get; set; }
        public int ChkJobworkDatefromInt { get; set; }
        public bool ChkJobworkDateTo { get; set; }
        public int ChkJobworkDateToInt { get; set; }


    }
    public class OrderStatusProcessModel
    {
        public long JobworkId { get; set; }
        public string ProcessName { get; set; }
        public string JobworkNo { get; set; }
        public DateTime JobworkDate { get; set; }
        public int JobworkQty { get; set; }

    }
}
