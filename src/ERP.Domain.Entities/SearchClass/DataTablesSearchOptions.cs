namespace ERP.Domain.Entities
{
    public class DataTablesSearchOptions
    {
        public long draw { get; set; }
        public long? start { get; set; }
        public long? length { get; set; }
        public string sortColumn { get; set; }
        public string sortColumnDirection { get; set; }
        public string searchValue { get; set; }

        public long pageSize { get; set; }
        public long skip { get; set; }
        public long recordsTotal { get; set; }
    }
}
