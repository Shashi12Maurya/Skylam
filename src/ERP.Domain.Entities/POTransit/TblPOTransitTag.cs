using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public partial class TblPOTransitTag
    {
        public int POTransitTagId { get; set; }
        public string POTransitTagName { get; set; }
        public string Remark { get; set; }
    }
}
