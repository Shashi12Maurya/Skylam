using ERP.Domain.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.AllowedIP.Models
{
    public class AllowedIPModel
    {
        public int AllowedIPId { get; set; }
        [Display(Name = "IP")]
        public string IP { get; set; }
        [Display(Name = "IP Provider")]
        public string IPProvider { get; set; }
        public string Remark { get; set; }
        public List<AllowedIPDetails> IPList { get; set; }
    }
}