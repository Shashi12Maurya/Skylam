using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ERP.Web.Areas.RMProperty.Models
{
    public class MappingModel
    {
        public long RMMappingID { get; set; }
        public long CategoryID { get; set; }
        public SelectList RMCategoryList { set; get; }
        public long RMPropertiesID { get; set; }
        public string RMPropertiesName { get; set; }
        public List<RMPropertiesModel> RMPropertiesModel { get; set; }
        public bool Selected { get; set; }
        public int IsRequired { get; set; }
        public SelectList IsRequiredList { set; get; }
    }
}