using System;

namespace ERP.Domain.Entities
{
    public partial class ScrapProcessChild
    {
        public long ScrapProcessChildID { get; set; }
        public long ScrapProcessMasterID { get; set; }
        public long RItem_ID { set; get; }
        public int NoOfBag { set; get; }
        public int WeightOfBag { set; get; }
        public double TotalWeight { set; get; }

        public int SNo { get; set; }
        public virtual ScrapProcessMaster ScrapProcessMaster { get; set; }
    }
}
