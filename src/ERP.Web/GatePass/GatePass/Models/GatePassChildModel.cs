using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ERP.Web.Areas.GatePass.Models
{
    public partial class GatePassChildModel
    {
        public long GatePassChildID { get; set; }
        public long GatePassMasterID { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        public int MQty { get; set; }

        public long RItem_ID { set; get; }
    }
}
