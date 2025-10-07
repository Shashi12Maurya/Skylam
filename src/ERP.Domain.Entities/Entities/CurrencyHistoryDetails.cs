using System;

namespace ERP.Domain.Entities
{
    public partial class CurrencyHistoryDetails
    {
        public long CurrencyHistoryId { get; set; }
        public int CID { get; set; }
        public DateTime ChangeDate { get; set; }
        public double PreviousPrice { get; set; }
        public double ChangePrice { get; set; }
        public int? UserId { get; set; }

        public virtual CurrencyDetails CurrencyDetails { get; set; }
    }
}
