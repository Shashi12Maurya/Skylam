using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class SaleMonthWiseSearch : DataTablesSearchOptions
    {
		public long FItemCategory_ID { get; set; }
		public long FItemSubCategory_ID { get; set; }
		public int MonthId { get; set; }
		public int Year { get; set; }
	}

    public class JsonForSaleMonthWiseList
    {
        public List<ViewSaleMonthCategoryWise> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
