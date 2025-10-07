using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductionQCVerifyMaster
    {
        public long QCVerifyId { get; set; }
        public long QCId { get; set; }
        public int QCCompleteStatus { get; set; }
        public DateTime QCCompleteDate { get; set; }
        public string SessionYear { get; set; }
        public string UserName { get; set; }
        public DateTime EntryDate { get; set; }
        public int PressId { get; set; }
        public int Quantity { get; set; }
        public string Remarks { get; set; }
        public DateTime QCDate { get; set; }
    }
}
