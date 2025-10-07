using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class MenuCategoryExcelModel
    {
        public string MenuCategoryName { get; set; }
        public string BgColorCode { get; set; }
        public string TextColorCode { get; set; }
        public int DisplayOrder { get; set; }
    }
}
