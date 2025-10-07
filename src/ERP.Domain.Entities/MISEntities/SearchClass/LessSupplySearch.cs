using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{

    public class LessSupplySearch : DataTablesSearchOptions
    {
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }

        public int ChkOrderDateFromInt { get; set; }
        public DateTime OrderDateFrom { set; get; }
        public int UserId { get; set; }
        public int ChkOrderDateToInt { get; set; }
        public DateTime OrderDateTo { set; get; }

        public long FitemId { get; set; }
        public long OrderMasterID { set; get; }
       
        public string MasterCode { set; get; }
        public string MasterFinish { set; get; }
        public long FItemCategory_ID { get; set; }
        public long FItemSubCategory_ID { get; set; }
        //public int ThicknessId { get; set; }
        //public string MasterCode { get; set; }
        public int Color { set; get; }
        public long ItemCodeId { set; get; }
    }
    public class JsonForLessSupply
    {
        public List<ViewLessSupplyReport> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
