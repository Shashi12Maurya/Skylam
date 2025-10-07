using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Zipper.Models
{
    public class ZipperModel
    {
        public int ZipperId { get; set; }
        [Display(Name = "Zipper Name")]
        public string ZipperName { get; set; }
        [Display(Name = "Remark")]
        public string Remark { get; set; }
    }
}