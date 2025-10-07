using System;

namespace ERP.Domain.Entities
{
    public class ViewProductStockMasterFinishWise
    {
        public string MasterFinish { get; set; }
        public int FinishId { get; set; }
        public string GradeCode { get; set; }
        public Int64 CurrentStock { get; set; }
        public double StockValue { get; set; }

    }
}
