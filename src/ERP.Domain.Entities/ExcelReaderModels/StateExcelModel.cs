using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class StateExcelModel
    {
        public int StateId { get; set; }
        public string StateName { get; set; }
        public string StateCode { get; set; }
        public int CountryId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserID { get; set; }
        public string CountryName { get; set; }
    }
}
