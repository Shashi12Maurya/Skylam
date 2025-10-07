using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.RMSubCat.Models
{
    public class RMSubCategoryModel
    {
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public string Description { get; set; }
        public long CategoryID { get; set; }
        public long Category { get; set; }
        public SelectList RMCategoryList { set; get; }

        [Display(Name = "HSN")]
        public int HSNId { get; set; }
        public SelectList HSNList { set; get; }
        public int DetailsQCId { get; set; }
        public string DetailQC { get; set; }
        public int DetailsQC { get; set; }
        public SelectList DetailsQCList { get; set; }
    }
}