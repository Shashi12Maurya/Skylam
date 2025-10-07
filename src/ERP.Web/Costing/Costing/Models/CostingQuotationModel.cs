using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ERP.Web
{
    public class CostingQuotationModel
    {
    
        public long CostingQuotationId { get; set; }
        [Display(Name = "Code")]
        public long FitemId { get; set; }

        [Display(Name = "Size")]
        public int SizeId { get; set; }
        [Display(Name = "Message")]
        public string Message { get; set; }
        [Display(Name = "Number")]
        public string QuotationNumber { get; set; }
        [Display(Name = "Price")]
        public double QuotationPrice { get; set; }
        public string PhotoPath { get; set; }
        public string Code { get; set; }
        public string SizeName { get; set; }
        public long CostingID { get; set; }
        [Display(Name = "Date")]
        public DateTime QuotationDate { get; set; }
    }
}
