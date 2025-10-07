using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class SheetsReturnSearch : DataTablesSearchOptions
    {
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long RackID { set; get; }
        public int UserID { set; get; }
        public int BrandId { get; set; }
        public int FinishId { get; set; }
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public long ProductId { get; set; }
        public int SheetsReturnStatusId { get; set; }
        public int ThicknessId { get; set; }
        public long ItemCodeId { get; set; }
        public long MasterFinishId { get; set; }
        public string MasterCode { get; set; }
        public string MasterFinish { get; set; }
        public string SheetsReturnNo { get; set; }
    }

    public class JsonForSheetsReturnList
    {
        public List<ViewSheetsReturnMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForSheetsReturnArtcleWise
    {
        public List<ViewSheetsReturnArticleWise> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
