using System;

namespace ERP.Domain.Entities
{
    public class ViewWorkPlan
    {
        //WorkPlan
        public long PlanId { get; set; }
        public long PlanChildId { get; set; }
        public DateTime PlanDate { get; set; }
        public string PlanNo { get; set; }
        public int MonthId { get; set; }
        public string Monthname { get; set; }
        public int YearId { get; set; }
        public int YearName { get; set; }
        public long ProductCategoryID { get; set; }
        public string ProductCategoryName { get; set; }
        public int TotalPlanQty { get; set; }
        public int PlanQty { get; set; }
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int PlanSNo { get; set; }
    }
}
