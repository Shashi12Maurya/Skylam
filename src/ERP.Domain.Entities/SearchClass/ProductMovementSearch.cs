using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ProductMovementSearch : DataTablesSearchOptions
    {
       
        public long ProductId { get; set; }
       
        public long ItemCodeId { get; set; }
       
        public string MasterCode { get; set; }
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
		public string ItemCode { get; set; }

		public int ChkDispatchCompleteDateFromInt { get; set; }
        public int ChkDispatchCompleteDateToInt { get; set; }
        public DateTime DispatchCompleteDateFrom { set; get; }
        public DateTime DispatchCompleteDateTo { set; get; }
        public int NoOfPastDays { get; set; }
        public int NoOfArticles { get; set; }
    }

    public class JsonForProductMovementList
    {
        public List<ViewProductMovement> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
   

   
}
