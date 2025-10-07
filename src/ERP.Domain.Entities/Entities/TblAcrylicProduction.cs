using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblAcrylicProduction
    {
        public long AcrylicProductionId { get; set; }
        public long ProductId { get; set; }
        public DateTime AcrylicProductionDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int NOOfSheets { get; set; }
        public string Remark { get; set; }
        public long RackID { get; set; }
        //public virtual ICollection<ProductOpStockDetails> ProductOpStockDetails { get; set; }

    }


}
