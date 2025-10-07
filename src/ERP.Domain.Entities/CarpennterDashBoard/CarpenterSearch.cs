using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class CarpenterSearch
    {
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; } 
        public string search { get; set; }
    }
    public class CarpenterApiResponse
    {
        public string Status { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
        public List<CarpenterListModel> Result { get; set; }
    }

}
