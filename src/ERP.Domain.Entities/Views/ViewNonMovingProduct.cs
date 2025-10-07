using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductLastDispatch
    {
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string LastDispatchDate { get; set; } 
        public string DaysBefore { get; set; }
        public int DaysDifference { get; set; }

        public string CName { get; set; }
        public int ID { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
    }
}
