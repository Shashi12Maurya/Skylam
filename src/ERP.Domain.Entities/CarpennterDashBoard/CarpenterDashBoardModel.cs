using System;

namespace ERP.Domain.Entities
{
    public class CarpenterDashBoardModel
    {
        public int total_carpenters { get; set; }
        public int active_carpenters { get; set; }
        public int inactive_carpenters { get; set; }
        public int verified_carpenters { get; set; }
        public int not_verified_carpenters { get; set; }
        public int total_fabricators { get; set; }
        public int active_fabricators { get; set; }
        public int inactive_fabricators { get; set; }
        public int verified_fabricators { get; set; }
        public int not_verified_fabricators { get; set; }
    }
    public class ApiResponseModel
    {
        public string Status { get; set; }
        public int Code { get; set; }
        public CarpenterDashBoardModel Data { get; set; }
    }
}
