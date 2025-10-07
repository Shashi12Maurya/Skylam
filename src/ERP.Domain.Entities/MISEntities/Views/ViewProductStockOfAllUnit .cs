using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductStockOfAllUnit
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string ItemCode { get; set; }
        public string GradeCode { get; set; }

        //public long SPLHapur_Stock { get; set; }
        //public long SKYDECOR_Stock { get; set; }
        //public long SKYLAM_Stock { get; set; }
        //public long DLIDepo_Stock { get; set; }
        //public long BLRDepo_Stock { get; set; }
        //public long KOLDepo_Stock { get; set; }

        public string UnitName { get; set; }
        public long Stock { get; set; }
        public long TotalStock { get; set; }

    }
}
