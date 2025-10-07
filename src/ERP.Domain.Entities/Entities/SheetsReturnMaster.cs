using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class SheetsReturnMaster
    {
        public long SheetsReturnId { get; set; }
        public long DispatchId { get; set; }
        public string SheetsReturnNo { get; set; }
        public long SheetsReturnSNo { get; set; }
        public long BuyerId { get; set; }
        public DateTime SheetsReturnDate { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }
        public int TotalQty { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public int SheetsReturnStatus { get; set; }
        public string RefNo { get; set; }
        public string Remarks { get; set; }
        public DateTime SheetsReturnCompleteDate { get; set; }
        public virtual ICollection<SheetsReturnChild> SheetsReturnChild { get; set; }
    }

}
