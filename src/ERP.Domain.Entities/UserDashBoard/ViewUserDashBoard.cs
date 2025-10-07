using System.Collections.Generic;
using System;

namespace ERP.Domain.Entities
{
    public partial class ViewUserDashBoard
    {
        public int UserDashBoardId { get; set; }
        public int DashBoardPointId { get; set; }
        public int UserId { get; set; }
        public string DashBoardPoint { get; set; }
        public string LoginName { get; set; }
        public string DashBoardPointCat { get; set; }

    }
}
