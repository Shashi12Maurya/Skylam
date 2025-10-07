using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public partial class OrderProductionPriority
    {
       public  long OrderProductionPriorityId {  get; set; }
        public DateTime OrderProductionPriorityDate { get; set; }
        public  long BuyerId { get; set; }
        public long OrderMasterID { get; set; }
        public int Priority { get; set; }
        public string SessionYear { get; set; }
        public  int UserID { get; set; }
        public DateTime EntryDate { get; set; }

    } 
}
