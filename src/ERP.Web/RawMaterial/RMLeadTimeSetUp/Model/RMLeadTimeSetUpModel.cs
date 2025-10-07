using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System;
using ERP.Domain.Entities;
using System.Collections;

namespace ERP.Web
{
    //public class RMLeadTimeSetUpModel
    //{
    //    ///////////
    //    public string CategoryName { get; set; }
    //    public string RMName { get; set; }

    //    public int LeadTimeDays { get; set; }
    //    public int BufferDays { get; set; }

    //    public bool IsActive { get; set; } = true;

    //    public int CreatedBy { get; set; }
    //    public DateTime CreatedOn { get; set; }

    //    // Dropdowns and helper lists
    //    public List<RMCategory> CategoryList { get; set; }
    //    //public List<RMList> RMList { get; set; }
    //    public SelectList RMCategoryList { get; set; }
    //}
    public class RMLeadTimeSetUpViewModel
    {
        public string SetupScope { get; set; }          // "category" or "rm"
        public int? SelectedCategoryId { get; set; }

        public List<LeadTimeRow> CategoryRows { get; set; }
        public List<LeadTimeRow> RMWiseRows { get; set; }

        // Dropdown
        //public List<RMCategory> CategoryList { get; set; }
        public long CategoryId { get; set; }
        public SelectList CategoryList { get; set; }
    }

    public class LeadTimeRow
    {
        public long? RMId { get; set; }
        public long? CategoryId { get; set; }
        public string RMName { get; set; }
        public string RMCode { get; set; }
        public string CategoryName { get; set; }

        public int LeadTimeDays { get; set; }
        public int BufferDays { get; set; }
        public bool IsActive { get; set; } = true;
    }

}