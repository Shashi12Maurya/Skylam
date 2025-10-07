using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class CityExcelModel
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserID { get; set; }
        public string StateName { get; set; }
    }
}
