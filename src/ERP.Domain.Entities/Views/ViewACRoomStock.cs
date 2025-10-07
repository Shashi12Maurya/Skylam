using System;

namespace ERP.Domain.Entities
{
    public partial class ViewACRoomStock
    {
        public string MasterCode { get; set; }
        public int RCId { get; set; }
        public string RCName { get; set; }
        public double ACRoomStock { get; set; }
        public int OpStock { get; set; }
        public double DryerQty { get; set; }
        public int PlanQty { get; set; }
    }
}
