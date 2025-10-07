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
    public class QCSummaryController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        public QCSummaryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("GetViewQCSummeryDateWise")]
        public IActionResult GetViewQCSummeryDateWise([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewQCSummaryDateWise> query = _context.ViewQCSummaryDateWise;
                //if (RMS.ChkCreateDateFromInt == 1)
                //    query = query.Where(x => x.ProductOpStockEntryDate >= RMS.CreateDateFrom);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.ProductOpStockEntryDate >= RMS.CreateDateFrom && x.ProductOpStockEntryDate <= RMS.CreateDateTo);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.ProductOpStockEntryDate == (RMS.CreateDateFrom));
                query = query.OrderBy(x => x.ProductOpStockEntryDate).ThenBy(x => x.ProductSubCategoryName);

                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetViewQCSummeryGradeWise")]
        public IActionResult GetViewQCSummeryGradeWise([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewQCSummaryDateGradeWise> query = _context.ViewQCSummaryDateGradeWise;
                //if (RMS.ChkCreateDateFromInt == 1)
                //    query = query.Where(x => x.ProductOpStockEntryDate >= RMS.CreateDateFrom);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.ProductOpStockEntryDate >= RMS.CreateDateFrom && x.ProductOpStockEntryDate <= RMS.CreateDateTo);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.ProductOpStockEntryDate == (RMS.CreateDateFrom));

                query = query.OrderBy(x => x.ProductOpStockEntryDate).ThenBy(x => x.GradeCode); 
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetViewSaleOrderDetails")]
        public IActionResult GetViewSaleOrderDetails([FromBody] OrderSearch _search)
        {
            try
            {
                IQueryable<ViewSaleOrderDetails> query = _context.ViewSaleOrderDetails;

                if (_search.OrderMasterID > 0)
                    query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);
                if (_search.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _search.ThicknessId);
                 if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.BrandId > 0)
                    query = query.Where(x => x.BrandId == _search.BrandId);
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate >= (_search.OrderdateFrom) && x.OrderDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate == (_search.OrderdateFrom));
                query = query.OrderBy(x => x.OrderMasterID) ;

                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetPRD_ViewBGradeDaily")]
        public IActionResult GetPRD_ViewBGradeDaily([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<PRD_ViewBGradeDailyReport> query = _context.PRD_ViewBGradeDailyReport;
                //if (RMS.ChkCreateDateFromInt == 1)
                //    query = query.Where(x => x.ProductOpStockEntryDate >= RMS.CreateDateFrom);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.ProductOpStockEntryDate >= RMS.CreateDateFrom && x.ProductOpStockEntryDate <= RMS.CreateDateTo);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.ProductOpStockEntryDate == (RMS.CreateDateFrom));
                if (!string.IsNullOrEmpty(RMS.ErrorCode))
                    query = query.Where(x => x.ErrorCode.Contains(RMS.ErrorCode));
                query = query.OrderBy(x => x.ProductOpStockEntryDate).ThenBy(x => x.GradeCode);
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetLoadReport")]
        public IActionResult GetLoadReport([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<PRD_ViewLoadReport> query = _context.PRD_ViewLoadReport;

                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= RMS.CreateDateFrom && x.PlanDate <= RMS.CreateDateTo);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.PlanDate == (RMS.CreateDateFrom));

                query = query.OrderBy(x => x.PlanDate).ThenBy(x => x.LoadNo);
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetFinishWiseReport")]
        public IActionResult GetFinishWiseReport([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<PRD_ViewFinishWiseReport> query = _context.PRD_ViewFinishWiseReport;

                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= RMS.CreateDateFrom && x.PlanDate <= RMS.CreateDateTo);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.PlanDate == (RMS.CreateDateFrom));

                query = query.OrderBy(x => x.MFID).ThenBy(x => x.MasterFinishId);
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetProductionPlanningSummaryReport")]
        public IActionResult GetProductionPlanningSummaryReport([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<PRD_ViewPRDPlanSummarryThicknessWise> query = _context.PRD_ViewPRDPlanSummarryThicknessWise;

                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= RMS.CreateDateFrom && x.PlanDate <= RMS.CreateDateTo);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.PlanDate == (RMS.CreateDateFrom));

                query = query.OrderBy(x => x.ThicknessId).ThenBy(x => x.NoOfPlate);
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetPlanSummarryThicknessAndBrand")]
        public IActionResult GetPlanSummarryThicknessAndBrand([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<PRD_ViewPRDPlanSummarryThicknessWise> query = _context.PRD_ViewPRDPlanSummarryThicknessWise;

                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= RMS.CreateDateFrom && x.PlanDate <= RMS.CreateDateTo);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.PlanDate == (RMS.CreateDateFrom));

                query = query.OrderBy(x => x.ThicknessId).ThenBy(x => x.NoOfPlate);
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}