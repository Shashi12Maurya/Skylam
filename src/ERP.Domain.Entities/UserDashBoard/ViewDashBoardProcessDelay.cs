using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public  class ViewDashBoardProcessDelay
    {


        public string BuyerCode { get; set; }
        public string OrderNo { get; set; }
        public long PRRecvId { get; set; }
        public DateTime EstimatedRecieveDate { get; set; }
        public DateTime PRRecvDate { get; set; }
        public string ProcessName { get; set; }
        public string ContractorName { get; set; }
        public int DaysBetween { get; set; }
        public DateTime PRDate { get; set; }

    }
}
