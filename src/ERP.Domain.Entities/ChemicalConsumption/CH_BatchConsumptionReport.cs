using System;

namespace ERP.Domain.Entities
{
    public partial class CH_BatchConsumptionReport
    {
        public long RItem_Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double OpeningStock { get; set; }
        public double ClosingStock { get; set; }
        public double DaysBalance { get; set; }
        public double TotalQty { get; set; }
        public double BatchBalance { get; set; }
        public DateTime BatchDate { get; set; }

        public string CName { get; set; }
        public string AddressOffice { get; set; }
    }
}
