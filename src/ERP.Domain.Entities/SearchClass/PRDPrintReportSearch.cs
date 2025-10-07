using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class PRDPrintReportSearch
    {
        public long[] ProductionPlanId { get; set; }
        public int ReportTypeId { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime? DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime? DateTo { set; get; }
        public long PressId { get; set; }
        public long LoadNo { get; set; }
        public long PRDId { get; set; }
        public long ThicknessId { get; set; }
        public long? ProductId { get; set; }
    }

}
