using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class CountryExcelModel
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
    }
}
