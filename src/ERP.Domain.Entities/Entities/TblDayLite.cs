using System;


namespace ERP.Domain.Entities
{
    public partial class TblDayLite
    {
        public long DayLiteId { get; set; }
        public int DayLite { get; set; }
        public string Remark { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }


    }
}
