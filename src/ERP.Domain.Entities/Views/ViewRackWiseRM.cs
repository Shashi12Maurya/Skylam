using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public partial class ViewRackWiseRM
    {
        public long RackId { get; set; }
        public string RackNo { get; set; }
        public string RackLocation { get; set;}
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public int NoOfRM { get; set; }
    }
}
