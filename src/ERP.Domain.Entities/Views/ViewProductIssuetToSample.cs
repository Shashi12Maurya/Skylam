using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductIssuetToSample
    {

        public long ProductIssuetToSampleId { get; set; }
        public DateTime ProductIssuetToSampleDate { get; set; }
        public string ToName { get; set; }
        public string Remark { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public long ProductId { get; set; }
        public string Name { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string GradeCode { get; set; }
       
    }
}
