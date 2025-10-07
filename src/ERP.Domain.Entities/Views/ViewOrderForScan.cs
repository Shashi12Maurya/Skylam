using System;   
    
namespace ERP.Domain.Entities   
{   
    public partial class ViewOrderForScan   
    {   
        public long OrderMasterID { get; set; }  
        public string OrderNo { get; set; }      
        public long OrderChildID { get; set; }   
        public long FitemId { get; set; }       
        public int OrderQty { get; set; }       
        public int ScanQty { get; set; }       
        public string GradeCode { get; set; }    
        public string Code { get; set; }    
        public long OrderSheetCloseId { get; set; }    
        public long BuyerId { get; set; }   
        public int BalForScan { get; set; }         
        //public int DispatchCompleteStatus { get; set; }         
            
    }   
}   