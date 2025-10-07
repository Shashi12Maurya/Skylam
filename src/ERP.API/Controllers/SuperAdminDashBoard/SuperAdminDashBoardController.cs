using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class SuperAdminDashBoardController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string sort_session = "";
        UserTokenInfo _UserTokenInfo;
        public SuperAdminDashBoardController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
        }
        [HttpGet]
        [Route("GetSalesDashboard")]
        public async Task<IActionResult> GetSalesDashboard()
        {
            SaleOrderDashboardModel _lstSaleOrderDashboardModel = new SaleOrderDashboardModel();
            try
            {
                var result = await _context.SaleOrderDashboardModel
                                  .FromSqlRaw("EXEC SP_SaleOrderDashboard")
                                  .AsNoTracking()
                                  .ToListAsync(); // Materialize the result first

                var dashboard = result.FirstOrDefault(); // Then pick first in memory

                return Ok(dashboard);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetUpdatedOrderList")]
        public async Task<IActionResult> GetUpdatedOrderList()
        {
            try
            {
                IQueryable<ViewBalanceOrderWithSumQty> query = _context.ViewBalanceOrderWithSumQty.Where(x => x.IsApproved == 1);
                query = query.OrderBy(x => x.OrderNo);
                var record = await query.ToListAsync();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message); // Send more informative error
            }
        }
        [HttpGet]
        [Route("GetProductionDashboard")]
        public async Task<IActionResult> GetProductionDashboard()
        {
            ProductionDashboardModel _lstProductionDashboardModel = new ProductionDashboardModel();
            try
            {
                var result = await _context.ProductionDashboardModel
                                  .FromSqlRaw("EXEC SP_ProductionDashboard")
                                  .AsNoTracking()
                                  .ToListAsync(); // Materialize the result first

                var dashboard = result.FirstOrDefault(); // Then pick first in memory

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetViewQCTrend")]
        public async Task<IActionResult> GetViewQCTrend()
        {
            try
            {
                var result = _context.ProductionDashboard_QCTrendModel
                    .FromSqlRaw("EXEC SP_ProductionDashboard_QCTrend")
                    .AsNoTracking()
                    .AsEnumerable() // switch to in-memory processing
                    .OrderByDescending(x => x.QCDate)
                    .Take(15)
                    .ToList();

                return Ok(result); // return full list instead of just FirstOrDefault
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetFGInventoryDashboard")]
        public async Task<IActionResult> GetFGInventoryDashboard()
        {
            FinishGoodsDashboardModel _lstFinishGoodsDashboardModel = new FinishGoodsDashboardModel();
            try
            {
                var result = await _context.FinishGoodsDashboardModel
                                  .FromSqlRaw("EXEC SP_FinishGoodsDashboard")
                                  .AsNoTracking()
                                  .ToListAsync(); // Materialize the result first

                var dashboard = result.FirstOrDefault(); // Then pick first in memory

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetRMInventoryDashboard")]
        public async Task<IActionResult> GetRMInventoryDashboard()
        {
            RMStockSummaryModel _lstRMStockSummaryModel = new RMStockSummaryModel();
            try
            {
                var result = await _context.RMStockSummaryModel
                                  .FromSqlRaw("EXEC SP_RMDashboard")
                                  .AsNoTracking()
                                  .ToListAsync(); // Materialize the result first

                var dashboard = result.FirstOrDefault(); // Then pick first in memory

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRMMinimumLevelReport")]
        public async Task<IActionResult> GetRMMinimumLevelReport(int consumptionDays)
        {
            try
            {
                var result = await _context.RMStockConsumptionSummary
                                            .FromSqlRaw("EXEC SP_RMMinLevelBasedOnAvgConsumption @ConsumptionDays = {0}", consumptionDays)
                                            .AsNoTracking()
                                            .ToListAsync();

                if (result == null || !result.Any())
                {
                    return NotFound("No data found from SP_RMMinLevelBasedOnAvgConsumption.");
                }
                result = result.OrderBy(x => x.CategoryName).ThenBy(x => x.SubCategoryName).ToList();
                return Ok(result); // Return full list, not just first record
            }
            catch (Exception ex)
            {
                return StatusCode(500, new{ Message = "Error occurred while fetching the report.", Details = ex.InnerException?.Message ?? ex.Message});
            }
        }
        [HttpGet]
        [Route("GetPRDCatWiseReport")]
        public async Task<IActionResult> GetPRDCatWiseReport()
        {
            try
            {
                var result = await _context.CategoryWiseQCSummaryForPRDDashBoard
                    .FromSqlRaw("EXEC SP_CategoryWiseQCSummaryForPRDDashBoard")
                    .AsNoTracking()
                    .ToListAsync();

                if (result == null || !result.Any())
                {
                    return NotFound("No data found from SP_CategoryWiseQCSummaryForPRDDashBoard.");
                }

                return Ok(result); // Return full list, not just first record
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error occurred while fetching the report.", Details = ex.InnerException?.Message ?? ex.Message });
            }
        }

        //[HttpGet]
        //[Route("GetBelowAvgDispatchReport")]
        //public async Task<IActionResult> GetBelowAvgDispatchReport()
        //{
        //    try
        //    {
        //        var result = await _context.BelowAvgDispatchReportModel
        //            .FromSqlRaw("EXEC SP_ProductBelowMinLevelByDispatchTrend")
        //            .AsNoTracking()
        //            .ToListAsync();

        //        if (result == null || !result.Any())
        //        {
        //            return NotFound("No data found from SP_ProductBelowMinLevelByDispatchTrend.");
        //        }

        //        return Ok(result); // Return full list, not just first record
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { Message = "Error occurred while fetching the report.", Details = ex.InnerException?.Message ?? ex.Message });
        //    }
        //}
        [HttpGet]
        [Route("GetBelowAvgDispatchReport")]
        public async Task<IActionResult> GetBelowAvgDispatchReport(int dispatchDays, int stockDays)
        {
            try
            {
                var result = await _context.BelowAvgDispatchReportModel
                    .FromSqlRaw("EXEC SP_ProductBelowMinLevelByDispatchTrend @DispatchDays = {0}, @StockDaysThreshold = {1}", dispatchDays, stockDays)
                    .AsNoTracking()
                    .ToListAsync();

                if (result == null || !result.Any())
                {
                    return NotFound("No data found from SP_ProductBelowMinLevelByDispatchTrend.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error occurred while fetching the report.", Details = ex.InnerException?.Message ?? ex.Message });
            }
        }

        [HttpGet]
        [Route("GetPRDCatDashboard")]
        public async Task<IActionResult> GetPRDCatDashboard()
        {
            CategoryWiseQCSummaryForPRDDashBoard _lstCategoryWiseQCSummaryForPRDDashBoard = new CategoryWiseQCSummaryForPRDDashBoard();
            try
            {
                var result = await _context.CategoryWiseQCSummaryForPRDDashBoard
                                  .FromSqlRaw("EXEC SP_CategoryWiseQCSummaryForPRDDashBoard")
                                  .AsNoTracking()
                                  .ToListAsync(); // Materialize the result first

                var dashboard = result.FirstOrDefault(); // Then pick first in memory

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductCateStockWiseReport")]
        public async Task<IActionResult> GetProductCateStockWiseReport()
        {
            try
            {
                var result = await _context.ViewProductStockCatWise
                    .AsNoTracking()
                    .ToListAsync();

                if (result == null || !result.Any())
                {
                    return NotFound("No data found from ViewProductStockCatWise.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error occurred while fetching the report.",
                    Details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        [HttpGet]
        [Route("GetViewCatWiseChart")]
        public async Task<IActionResult> GetViewCatWiseChart()
        {
            try
            {
                var result = await _context.CategoryWiseQCSummaryForPRDDashBoard
                    .FromSqlRaw("EXEC SP_CategoryWiseQCSummaryForPRDDashBoard")
                    .AsNoTracking()
                    .ToListAsync();

                if (result == null || !result.Any())
                {
                    return NotFound("No data found from SP_CategoryWiseQCSummaryForPRDDashBoard.");
                }

                return Ok(result); // Return full list, not just first record
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error occurred while fetching the report.", Details = ex.InnerException?.Message ?? ex.Message });
            }
        }
        [HttpGet]
        [Route("GetRMReorderLevelReport")]
        public async Task<IActionResult> GetRMReorderLevelReport()
        {
            try
            {
                var result = await _context.ViewRMReorderLevelReport
                                           .OrderBy(x => x.CategoryName)
                                           .ThenBy(x => x.SubCategoryName)
                                           .ToListAsync();

                if (result == null || !result.Any())
                    return NotFound("No data found from ViewRMReorderLevelReport.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error occurred while fetching the report.",
                    Details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

    }
}
