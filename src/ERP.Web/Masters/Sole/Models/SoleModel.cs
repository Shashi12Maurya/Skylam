using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Sole.Models
{
    public class SoleModel
    {
        public int SoleId { get; set; }
        [Display(Name = "Sole Name")]
        public string SoleName { get; set; }
        [Display(Name = "Remark")]
        public string Remark { get; set; }
    }
}