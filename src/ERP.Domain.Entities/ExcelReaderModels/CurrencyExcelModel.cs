using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class CurrencyExcelModel
    {
        public int Cid { get; set; }
        public string Cname { get; set; }
        public string Csname { get; set; }
        public double Crate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
