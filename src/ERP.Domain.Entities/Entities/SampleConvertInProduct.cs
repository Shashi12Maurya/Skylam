using System;

namespace ERP.Domain.Entities
{
    public class SampleConvertInProduct
    {
        public long ConvertSampleId { get; set; }
        public long FitemId { get; set; }
        public DateTime ConvertDate { get; set; }
        public int? UserId { get; set; }
        public string SampleCode { get; set; }
        public string ProductCode { get; set; }
    }
}
