using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities.ExcelReaderModels
{
    public class ComponentExcelModel
    {
        public int CompId { get; set; }
        public string CompName { get; set; }
        public string CompDescr { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
        public int? CompGroupId { get; set; }
        public double Weight { set; get; }
        public int ForPCS { get; set; }
        public string ShortCode { get; set; }
        public string CompGroupName { get; set; }
    }
}
