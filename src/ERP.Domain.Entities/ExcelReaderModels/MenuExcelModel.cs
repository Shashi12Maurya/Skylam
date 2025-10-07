using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class MenuExcelModel
    {
        public string MenuName { get; set; }
        public string MenuCategoryName { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string MenuArea { get; set; }
        public string MenuController { get; set; }
        public string MenuAction { get; set; }
        public int IsActive { get; set; }
        public DateTime EntryDate { get; set; }
        public string MenuURL { get; set; }

    }
}
