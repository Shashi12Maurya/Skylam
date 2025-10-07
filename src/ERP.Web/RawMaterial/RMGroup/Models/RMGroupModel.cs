using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.RMGroup.Models
{
    public class RMGroupModel
    {
        public int RMGroupId { get; set; }
        [Display(Name = "RM Group Name")]
        public string RMGroupName { get; set; }
        [Display(Name = "RM Group Desc")]
        public string RMGroupDesc { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserID { get; set; }
        public int InventryValuation { get; set; }
        public bool ChkIsActive { get; set; }
    }
}