using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Bank.Models
{
    public class BankModel
    {
        public int BankId { get; set; }
        [Display(Name = "Bank Name")]
        public string BankName { get; set; }
    }
}