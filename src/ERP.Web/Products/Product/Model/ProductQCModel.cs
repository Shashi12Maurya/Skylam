using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Product.Models
{
    public partial class ProductQCModel
    {
        [Display(Name = "QC Point")]
        public long QCPointID { get; set; }
        public string QCPoint { get; set; }
        [Display(Name = "Standard Value If Any")]
        public string StandardValue { get; set; }
        public bool Selected { get; set; }
        public string ProductCode { get; set; }
        [Display(Name = "Product")]
        public long FItemId { get; set; }
        public string Code { get; set; }
        public SelectList ProductCodeList { get; set; }
        public SelectList ProductQCPointList { get; set; }


    }
}
