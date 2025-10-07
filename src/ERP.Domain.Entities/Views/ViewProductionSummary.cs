using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductionSummary
    {
        public int Count { get; set; }
        public string ProcessName { get; set; }
        public DateTime PRRecvDate { get; set; }
        public int PRRecvQty { get; set; }
        public int ProcessID { get; set; }
    }
}
