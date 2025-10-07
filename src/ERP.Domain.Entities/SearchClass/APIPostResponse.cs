using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class APIPostResponse
    {

        public long DocId { set; get; }
        public string DocType { set; get; }
        public DateTime DocDate { set; get; }
        public int Status { get; set; }
        public string Message { get; set; }
        public long DocChildId { set; get; }
        public List<ExcelWarningClass> _lstExcelWarningClass { get; set; }

    }

    public class ExcelWarningClass
    {
        public string Message { get; set; }

    }

    public class ReturnValues
    {
        public long Id { get; set; }
        public string Value { get; set; }

    }

}
