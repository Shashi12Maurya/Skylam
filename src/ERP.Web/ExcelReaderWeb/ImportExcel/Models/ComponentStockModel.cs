using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ERP.Web.Areas.Models
{
    public class ComponentStockModel
    {
        public int CompId { get; set; }
        public string CompName { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public double Stock { set; get; }
        public int StoreId { set; get; }
        public string StoreName { set; get; }
        public SelectList StoreNameList { set; get; }   
    }
}
