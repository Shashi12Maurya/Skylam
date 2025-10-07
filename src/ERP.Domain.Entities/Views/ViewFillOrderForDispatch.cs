using System;

namespace ERP.Domain.Entities
{
    public partial class ViewFillOrderForDispatch
    {
        public long BuyerId { get; set; }
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }        
        //public int Balance { get; set; }        
    }
}