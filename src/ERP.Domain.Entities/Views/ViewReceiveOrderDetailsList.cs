using System;

namespace ERP.Domain.Entities
{
    public partial class ViewReceiveOrderDetailsList
    {
        public long DispatchMasterId { get; set; }
        public long RecvOrderMasterId { get; set; }
        public int ID { get;set; }
        public int FactoryId { get; set; }
        public double TotalDocQty { get; set; }
        public double TotalRecv { get; set; }
        public double DifferIfAny { get; set; }
        public String DispatchNo { get; set; }
        public String FactoryName { get; set; }
        public String CName { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime RecvOrderDate { get; set; }
    }
}