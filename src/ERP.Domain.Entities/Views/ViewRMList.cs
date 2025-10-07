using System;

namespace ERP.Domain.Entities
{
    public class ViewRMList
    {
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public long RitemId { get; set; }
        public string Code { get; set; }
        public int BelongTo { get; set; }
        public int MasterBelongTo { get; set; }
        public double ConversionFactor { get; set; }
        public double Min_Stock { get; set; }
        public double Max_Stock { get; set; }
        public string Full_Name { get; set; }
        public string Title { get; set; }
        public string CostUnitSName { get; set; }
        public string PUnitSName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime RMUpdateOn { get; set; }
        public DateTime RMReviewOn { get; set; }
        public int RMReviewStatus { get; set; }
        public int SFG { get; set; }
        public string SizeName { get; set; }
        public string CLName { get; set; }        
        public int CLID { get; set; }
        public int HSNId { get; set; }
        public int GSM { get; set; }
        public string SuppCode { get; set; }
        public string HSNCode { get; set; }
        public string GSMName { get; set; }        
    }

}
