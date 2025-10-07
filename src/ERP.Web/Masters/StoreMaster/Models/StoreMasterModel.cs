using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.StoreMaster.Models
{
    public class StoreMasterModel
    {
        public int StoreId { get; set; }
        [Display(Name = "Store Name")]
        public string StoreName { get; set; }

        [Display(Name = "Branch")]
        public int BranchId { get; set; }
        public SelectList BranchList { set; get; }
    }
}