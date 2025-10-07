using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.FinishMetal.Models
{
    public class FinishMetalModel
    {
        public int Mfid { get; set; }
        public string Mfname { get; set; }
        public string Description { get; set; }
        public string Texture { get; set; }
        public int FinishDisplayLevel { get; set; }
        [Display(Name = "Master Finish")]
        public long MasterFinishId { get; set; }
        public SelectList MasterFinishList { set; get; }
    }
}