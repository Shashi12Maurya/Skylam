using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas 
{ 
    public class BatchEntryChildModel
    {
        public long BatchChildId { get; set; }
        public long BatchMasterId { get; set; }
        public long RItemId { get; set; }
        public double Qty { get; set; }

    }
}