using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ERP.Domain.Entities.ExcelReaderModels
{
    public class ComponentStockExcelModel
    {
        public int CompId { get; set; }
        public string CompName { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public double Stock { set; get; }
        public int StoreId { set; get; }
        public string StoreName { set; get; }
        public long FitemId { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
    }
}
