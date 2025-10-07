using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;


namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductionPlanPrintController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string sort_session = "";
        UserTokenInfo _UserTokenInfo;
        public ProductionPlanPrintController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("GetProductionPlanReport")]
        public IActionResult GetProductionPlanReport([FromBody] PRDPrintReportSearch search)
        {
            try
            {
                //string productionPlanIds = search.ProductionPlanId.Count() > 50 ? "" : string.Join(",", search.ProductionPlanId);
                string productionPlanIds = string.Join(",", search.ProductionPlanId);

                object dateFrom = search.DateFrom ?? (object)DBNull.Value;
                object dateTo = search.DateTo ?? (object)DBNull.Value;
                object ProductId = (!search.ProductId.HasValue || search.ProductId == 0)? (object)DBNull.Value: search.ProductId.Value;

                var productionPlanIdsParam = new SqlParameter("@ProductionPlanIds", productionPlanIds);
                var dateFromParam = new SqlParameter("@DateFrom", dateFrom);
                var dateToParam = new SqlParameter("@DateTo", dateTo);
                var productId = new SqlParameter("@ProductId", ProductId);

                //1.FinishWithThicknessWiseReport
                //2.FinishWiseReport
                //3.ThicknessWithBrandWiseReport
                //7.ThicknessWiseReport
                if (search.ReportTypeId == 1 || search.ReportTypeId == 2 || search.ReportTypeId == 3 || search.ReportTypeId == 7)
                {
                    var result = _context.PRDReportModel
                        .FromSqlRaw("EXEC SP_PRDFinishWithThicknessWiseReport @ProductionPlanIds, @DateFrom, @DateTo",
                                    productionPlanIdsParam, dateFromParam, dateToParam)
                        .ToList();
                    return Ok(result);
                }
                else
                {
                    var result = _context.PRDItemWiseReportModel
                       .FromSqlRaw("EXEC SP_PRDItemWiseReport @ProductionPlanIds, @DateFrom, @DateTo, @ProductId",
                                   productionPlanIdsParam, dateFromParam, dateToParam, productId)
                       .ToList();
                    return Ok(result);
                }

                //IQueryable<ViewProductionPlanDetails> query = _context.ViewProductionPlanDetails;
                

                //if (search.ChkDateFromInt == 1 && search.ChkDateToInt == 1)
                //    query = query.Where(x => x.PlanDate >= search.DateFrom && x.PlanDate <= search.DateTo);
                //if (search.ChkDateFromInt == 1 && search.ChkDateToInt == 0)
                //    query = query.Where(x => x.PlanDate == (search.DateFrom));
                //if (search.ProductionPlanId.Count() > 0)
                //    query = query.Where(x => search.ProductionPlanId.Contains(x.ProductionPlanId));

                //if (search.ProductId > 0)
                //    query = query.Where(x => x.ProductId == search.ProductId);
                //if (search.ThicknessId > 0)
                //    query = query.Where(x => x.ThicknessId == search.ThicknessId);
                //if (search.PressId > 0)
                //    query = query.Where(x => x.PressId == search.PressId);
                //if (search.LoadNo > 0)
                //    query = query.Where(x => x.LoadNo == search.LoadNo);
                //if (search.PRDId > 0)
                //    query = query.Where(x => x.PRDId == search.PRDId);

                //query = query.OrderBy(x => x.LoadNo).ThenBy(x => x.SNo);
                //var record = query.ToList();
                //return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}


