namespace ERP.Domain.Entities
{
    public class ViewStoreMasterDetails
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public int? UserId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string BranchWithStore { get; set; }
        public string UserName { get; set; }
    }
}
