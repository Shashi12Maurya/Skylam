using System;

namespace ERP.Domain.Entities
{
    public partial class ViewMasterCodeRMList
    {
        public string MasterCode { get; set; }
        public long RItem_ID { get; set; }
        public long MasterCodeRMId { get; set; }
       
        public string Name { get; set; }
    }
}
