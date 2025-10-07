using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities.ExcelReaderModels
{
    public class ProductionProcessExcelModel
    {
        public int ProcessID { get; set; }
        public string ProcessName { get; set; }
        public string Description { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int IsRMRequired { get; set; }

        public int IsChargeable { get; set; }
        public int Charge_on_Item_Component { get; set; }
        public int IsDieRequired { get; set; }
    }
}

