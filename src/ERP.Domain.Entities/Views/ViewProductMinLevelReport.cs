using System;

namespace ERP.Domain.Entities
{
    public class ViewProductMinLevelReport
    {
        public long FitemId { get; set; }                  
        public string Code { get; set; }                  
        public long CurrentStock { get; set; }           
        public string GradeCode { get; set; }           
        public double MRP { get; set; }                
        public double StockValue { get; set; }           
        public double Minlevel { get; set; }             
        public double MaxLevel { get; set; }             
        public double CostPrice { get; set; }              
        public long MasterBelongTo { get; set; }        
        public long BelongTo { get; set; }                 
        public int ProductStatusId { get; set; }          
        public int FinishId { get; set; }                 
        public string ProductCategoryName { get; set; }    
        public string ProductSubCategoryName { get; set; } 
        public string ProductStatusName { get; set; }    
        public string MFName { get; set; }                 
        public int BrandId { get; set; }                  
        public string BrandName { get; set; }           
    }
}
