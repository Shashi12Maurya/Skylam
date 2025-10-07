using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public partial class DelLog_RMSaleMaster
    {
        public long RMSaleMasterId { get; set; }
        public long BranchId { get; set; }
        public long BuyerId { get; set; }
        public string RMSaleNo { get; set; }
        public long RMSaleSNo { get; set; }
        public DateTime RMSaleDate { get; set; }
        public double NetAmount { get; set; }
        public double TotalIGST { get; set; }
        public double TotalCGST { get; set; }
        public double TotalSGST { get; set; }
        public double TotalAmountAfterTax { get; set; }
        public string Amtwords { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }

        public int DelUserId { get; set; }
        public DateTime DelDate { get; set; }
        public double TotalQty { get; set; }
    }
}
