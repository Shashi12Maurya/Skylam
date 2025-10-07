using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ViewScrapProcessList
    {
        public long ScrapProcessChildID { get; set; }
        public long ScrapProcessMasterID { get; set; }
        public long RItem_ID { set; get; }
        public int NoOfBag { set; get; }
        public int WeightOfBag { set; get; }
        public double TotalWeight { set; get; }
        public long ShiftId { get; set; }
        public string ScrapProcessNo { get; set; }
        public string ShiftName { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime ScrapProcessDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }

    }
}
