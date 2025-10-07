using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class PackingSearch : DataTablesSearchOptions
    {
        public long BuyerId { set; get; }
        public long OrderId { set; get; }
        public long CartonNo { set; get; }
        public string BuyerCartonNo { set; get; }
        public string Code { get; set; }
        public string OrderNo { get; set; }
        public string Barcode { get; set; }
        public string PackingNo { get; set; }

        public long ProductCategoryID { set; get; }
        public long ProductSubCategoryID { set; get; }
        public string PlanNo { get; set; }

        public string Session_Year { get; set; }
        public int MonthId { get; set; }
        public int YearName { get; set; }

        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long PackingID { get; set; }

        public string PINo { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public string PartyCode { get; set; }
    }
    public class JsonForPackingReport
    {
        public List<ViewPackingChild> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForPI
    {
        public List<ViewPI> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPIReport
    {
        public List<ViewPIReports> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
