using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.Worker.Models
{
    public class WorkerModel
    {
        public int WorkerID { get; set; }
        public int WorkerProfileID { get; set; }
        [Display(Name = "Worker Name")]
        public string WorkerName { get; set; }
        public string Remark { get; set; }
        public int Active { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public bool Selected { get; set; }
        public SelectList ProfileList { set; get; }
        public bool ChkActive { get; set; }
        public long ContractorID { get; set; }
        public SelectList ContractorList { set; get; }
    }
}