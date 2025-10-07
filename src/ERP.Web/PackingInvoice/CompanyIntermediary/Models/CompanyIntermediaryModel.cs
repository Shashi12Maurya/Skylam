using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Packing.Models
{
    public class CompanyIntermediaryModel
    {
        public int IntermediaryBankID { get; set; }
        public int CompanyID { get; set; }
        [Display(Name = "Comapny")]
        public string CName { get; set; }
        [Display(Name = "Bank")]
        public int BankID { get; set; }
        [Display(Name = "Bank Address")]
        public string BankAddress { get; set; }
        [Display(Name = "Swift ID")]
        public string SwiftID { get; set; }
        public string Remark { get; set; }
        [Display(Name = "Routing Number")]
        public string RoutingNumber { get; set; }

        public SelectList CompanyList { set; get; }
        public SelectList BankList { set; get; }
    }
}