using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;


namespace ERP.Api
{
    [Route("api/[controller]")]
    public class UserDashBoardController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public UserDashBoardController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetUserDashBoardList")]
        public IActionResult GetUserDashBoardList()
        {
            try
            {
                return Ok(_context.TblDashBoardPoints.OrderBy(x => x.DashBoardPoint));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        public IActionResult Post([FromBody] List<TblUserDashBoard> value)
        {
            try
            {
                var _oUserDashBoard = _context.TblUserDashBoard.Where(x => x.UserId == value.FirstOrDefault().UserId).Select(x=>x.DashBoardPointId).ToList();
                int UserDashBoardId;
                TblUserDashBoard _oTblUserDashBoard = new TblUserDashBoard();
                _oTblUserDashBoard = _context.TblUserDashBoard.OrderBy(x => x.UserDashBoardId).LastOrDefault();
                UserDashBoardId = (_oTblUserDashBoard == null ? 0 : _oTblUserDashBoard.UserDashBoardId) + 1;
                foreach (var onerow in value.Where(x=>!_oUserDashBoard.Contains(x.DashBoardPointId)))
                {
                    onerow.UserDashBoardId = UserDashBoardId;
                    _context.TblUserDashBoard.Add(onerow);
                    UserDashBoardId++;
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetUserAssignedDashBoardList/{id}")]
        public IActionResult GetUserAssignedDashBoardList(int id)
        {
            try
            {
                return Ok(_context.ViewUserDashBoard.Where(x=>x.UserId==id).OrderBy(x => x.DashBoardPointId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("RemoveUserAssignedDashBoard")]
        public IActionResult RemoveUserAssignedDashBoard([FromBody] List<TblUserDashBoard> value)
        {
            try
            {
                foreach (var onerow in value)
                {
                    var record = _context.TblUserDashBoard.Where(x => x.DashBoardPointId == onerow.DashBoardPointId && x.UserId == onerow.UserId).FirstOrDefault();
                    _context.TblUserDashBoard.Remove(record);
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetDashBoardRMMinLevel")]
        public IActionResult GetDashBoardRMMinLevel()
        {
            List<ViewDashBoardRMMinLevel> result;
            try
            {
                result = _context.ViewDashBoardRMMinLevel.ToList();
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
            return Ok(result);
        }

        [HttpGet]
        [Route("GetDashBoardDelayedOrder")]
        public IActionResult GetDashBoardDelayedOrder()
        {
            List<ViewDashBoardDelayedOrder> result;
            try
            {
                result = _context.ViewDashBoardDelayedOrder.ToList();
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
            return Ok(result);
        }
        [HttpGet]
        [Route("GetDashBoardUpcomingOrder")]
        public IActionResult GetDashBoardUpcomingOrder()
        {
            try
            {
                //var result = _context.ViewOrderStatus.Where(x => x.MyDeliveryDate >= DateTime.Now.Date).Select(x => new { x.OrderNo, x.OrderDate, x.MyDeliveryDate, x.DeliveryDate, x.BuyerCode,x.DelayDays ,x.OrderMasterId}).Distinct().OrderBy(x => x.MyDeliveryDate).Take(25).ToList();
                var result = _context.ViewOrderStatus.Where(x => x.MyDeliveryDate >= DateTime.Now.Date).Select(x => new { x.OrderNo, x.OrderDate, x.MyDeliveryDate, x.DeliveryDate, x.BuyerCode ,x.OrderMasterId}).Distinct().OrderBy(x => x.MyDeliveryDate).Take(25).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }

        }
        [HttpGet]
        [Route("GetDashBoardUpcomingPO")]
        public IActionResult GetDashBoardUpcomingPO()
        {
            try
            {
                var result = _context.ViewPOBalance.Where(x => x.Dldate >= DateTime.Now.Date).Select(x => new { x.Pono, x.Podate, x.Dldate, x.SupplierName }).Distinct().OrderBy(x => x.Dldate).Take(15).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }

        }
        [HttpGet]
        [Route("GetDashBoardForProcessDelay")]
        public IActionResult GetDashBoardForProcessDelay()
        {
            try
            {
                var result = _context.ViewDashBoardProcessDelay.ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }

        }
        [HttpGet]
        [Route("GetOrderConfirmationDaysForDashboard")]
        public IActionResult GetOrderConfirmationDaysForDashboard()
        {
            try
            {
                var result = _context.ViewOrderConfirmationDaysForDash.OrderBy(x=>x.OrderDate).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }

        }

        //Pragya
        [HttpGet]
        [Route("GetDashBoardPOBalance")]
        public IActionResult GetDashBoardPOBalance()
        {
            try
            {
                var result = _context.ViewPOBalance.OrderByDescending(x=>x.POID).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("JobworkForOrderStatus")]
        //public IActionResult JobworkForOrderStatus()
        //{
        //    try
        //    {
        //        List<ViewProductionJobworkDetails> _lstViewProductionJobworkDetails = new List<ViewProductionJobworkDetails>();
        //        _lstViewProductionJobworkDetails = _context.ViewProductionJobworkDetails.OrderBy(x => x.ProductionJobworkChildId).ToList();
        //        return Ok(_lstViewProductionJobworkDetails);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("SaleOrderDetailsForOrderStatus")]
        public IActionResult SaleOrderDetailsForOrderStatus()
        {
            try
            {
                List<ViewSaleOrderDetails> _lstViewSaleOrderDetails = new List<ViewSaleOrderDetails>();
                _lstViewSaleOrderDetails = _context.ViewSaleOrderDetails.OrderBy(x => x.OrderMasterID).ToList();
                return Ok(_lstViewSaleOrderDetails);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetDashBoardTodayDispatchSummary")]
        public IActionResult GetDashBoardTodayDispatchSummary()
        {
            try
            {
                var result = _context.ViewTodayDispatchSummary.OrderByDescending(x => x.ProductCategoryName).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetDashBoardMinMaxLevelReport")]
        public IActionResult GetDashBoardMinMaxLevelReport()
        {
            try
            {
                var result = _context.ViewProductStock
                    .OrderBy(x => x.FitemId)
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.FitemId,
                        x.Code,
                        x.GradeCode,
                        x.CurrentStock,
                        x.MRP,
                        x.Minlevel,
                        x.MaxLevel,
                        StockValue = x.MRP * x.CurrentStock // Calculate stockValue here
                    })
                    .ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message);
            }
        }

        [HttpGet]
        [Route("GetViewProductStockMasterFinishWise")]
        public IActionResult GetViewProductStockMasterFinishWise()
        {
            try
            {
                var result = _context.ViewProductStockMasterFinishWise.OrderByDescending(x=> x.MasterFinish).AsNoTracking().ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpGet]
        [Route("GetViewProductStockThicknessWise")]
        public IActionResult GetViewProductStockThicknessWise()
        {
            try
            {
                var result = _context.ViewProductStockThicknessWise.OrderByDescending(x => x.Thickness).AsNoTracking().ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewProductStockCatWise")]
        public IActionResult GetViewProductStockCatWise()
        {
            try
            {
                var result = _context.ViewProductStockCatWise.OrderByDescending(x => x.ProductCategoryName).AsNoTracking().ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewScanTrend")]
        public IActionResult GetViewScanTrend()
        {
            try
            {
                var result = _context.ViewScanTrend.OrderByDescending(x => x.ScanDate).Take(15).AsNoTracking().ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewOngoingPacking")]
        public IActionResult GetViewOngoingPacking()
        {
            try
            {
                var result = _context.ViewOngoingPacking.OrderBy(x=> x.DispatchStartDate).AsNoTracking().ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewSaleTrend")]
        public IActionResult GetViewSaleTrend()
        {
            try
            {
                var result = _context.ViewSaleTrend.OrderByDescending(x => x.DispatchCompleteDate).Take(15).AsNoTracking().ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
          [HttpGet]
        [Route("GetViewSaleMonthWise")]
        public IActionResult GetViewSaleMonthWise()
        {
            try
            {
                var result = _context.ViewSaleMonthWise.OrderBy(x => x.SaleYear).ThenBy(x=> x.SaleMonth).Take(6).AsNoTracking().ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
