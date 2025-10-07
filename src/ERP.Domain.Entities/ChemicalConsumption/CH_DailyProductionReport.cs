using System;
namespace ERP.Domain.Entities
{
    public partial class CH_DailyProductionReport
    {
        public DateTime EntryDate { get; set; }
        public string PaperType { get; set; }
        public int TotalBatchesCreated { get; set; }
        public double TotalTransferToTank { get; set; }
        public double OpeningDipping { get; set; }
        public double NextDayDipping { get; set; }
        public double ExactConsumption { get; set; }
        public double TotalSheetsCut { get; set; }
        public double PlannedConsumption { get; set; }

    }
}
