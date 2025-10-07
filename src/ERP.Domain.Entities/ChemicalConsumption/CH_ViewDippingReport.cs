using System;

namespace ERP.Domain.Entities
{
    public partial class CH_ViewDippingReport
    {
        public long RItemId { get; set; }
        public double Qty { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime BatchDate { get; set; }
        public int CompositionTypeId { get; set; }
        public DateTime TankDippingDate { get; set; }
        public double Opening { get; set; }
        public string CName { get; set; }
        public string AddressWork { get; set; }
        public string CompositionType { get; set; }
        //public long RItemId { get; set; }
        //public double Qty { get; set; }
        //public string Name { get; set; }
        //public string Code { get; set; }
        //public DateTime BatchDate { get; set; }
        //public DateTime TankDippingDate { get; set; }
        //public double Opening { get; set; }
        //public string CName { get; set; }
        //public string AddressWork { get; set; }
        //public int ShiftId { get; set; }
        //public string ShiftName { get; set; }
        //public string BatchNo { get; set; }
        //public int KettleNo { get; set; }
        //public int HelperId { get; set; }
        //public int SupervisorId { get; set; }
        //public string SupervisorName { get; set; }
        //public string HelperName { get; set; }
        //public double NetQty { get; set; }
        //public double NetLoss { get; set; }
        //public double YieldPer { get; set; }
        //public double TransferToTank { get; set; }
        //public double WDistilled { get; set; }
        //public double FinalQty { get; set; }
        //public int UserId { get; set; }
        //public DateTime EntryDate { get; set; }
        //public string SessionYear { get; set; }
        //public string UserName { get; set; }
        //public long BatchLotNo { get; set; }
        //public DateTime BatchLotDate { get; set; }
        //public long BatchSNo { get; set; }
        //public int CompositionTypeId { get; set; }
        //public string CompositionType { get; set; }
    }
}
