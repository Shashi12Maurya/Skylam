using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class SalesOrderPendingReportController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public SalesOrderPendingReportController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        //[HttpPost]
        //[Route("SalesOrderPendingReport")]
        //public IActionResult SalesOrderPendingReport([FromBody] MISSearch _osearch)
        //{
        //    try
        //    {
        //        IQueryable<ViewSalesOrderPendingReport> query = _context.ViewSalesOrderPendingReport;
        //        if (_osearch.BuyerId > 0)
        //            query = query.Where(x => x.BuyerId == _osearch.BuyerId);

        //        if (_osearch.OrderMasterId > 0)
        //            query = query.Where(x => x.OrderMasterID == _osearch.OrderMasterId);

        //        if (_osearch.BrandId > 0)
        //            query = query.Where(x => x.BrandId == _osearch.BrandId);

        //        if (_osearch.FinishId > 0)
        //            query = query.Where(x => x.FinishId == _osearch.FinishId);

        //        if (_osearch.ChkCreateDateFromInt == 1 && _osearch.ChkCreateDateToInt == 1)
        //            query = query.Where(x => x.QRScanDateTime.Date >= (_osearch.CreateDateFrom) && x.QRScanDateTime.Date <= _osearch.CreateDateTo);

        //        if (_osearch.ChkCreateDateFromInt == 1 && _osearch.ChkCreateDateToInt == 0)
        //            query = query.Where(x => x.QRScanDateTime.Date == (_osearch.CreateDateFrom));

        //        query = query.OrderByDescending(x => x.BuyerName);
        //        int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
        //        int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
        //        int recordsTotal = 0;

        //        recordsTotal = query.Count();
        //        var record = query.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}
        [HttpPost]
        [Route("SalesOrderPendingReport")]
        public async Task<IActionResult> SalesOrderPendingReport([FromBody] MISSearch _osearch)
        {
            if (_osearch.ChkCreateDateFromInt == 0)
            {
                _osearch.CreateDateFrom = null;
            }
            if (_osearch.ChkCreateDateToInt == 0)
            {
                _osearch.CreateDateTo = null;
            }
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrderMasterId",
                    _osearch.OrderMasterId > 0 ? (object)_osearch.OrderMasterId : DBNull.Value),

                new SqlParameter("@FinishId",
                    _osearch.FinishId > 0 ? (object)_osearch.FinishId : DBNull.Value), // Fixed the FinishId check

                new SqlParameter("@BrandId",
                    _osearch.BrandId > 0 ? (object)_osearch.BrandId : DBNull.Value),

                new SqlParameter("@BuyerId",
                    _osearch.BuyerId > 0 ? (object)_osearch.BuyerId : DBNull.Value),

                new SqlParameter("@EmployeeId",
                    _osearch.EmployeeId > 0 ? (object)_osearch.EmployeeId : DBNull.Value),

                // Adding Date Filter Parameters
                new SqlParameter("@FromDate",
                    _osearch.CreateDateFrom != null ? (object)_osearch.CreateDateFrom : DBNull.Value), // Assuming FromDate is nullable DateTime

                new SqlParameter("@ToDate",
                    _osearch.CreateDateTo != null ? (object)_osearch.CreateDateTo : DBNull.Value) // Assuming ToDate is nullable DateTime
            };

            try
            {
                var records = await _context.ViewSalesOrderPendingReport
                    .FromSqlRaw(@"EXEC SP_SalesOrderPendingReport
                    @OrderMasterId, 
                    @FinishId, 
                    @BrandId, 
                    @BuyerId, 
                    @EmployeeId,
                    @FromDate,
                    @ToDate", parameters.ToArray())
                    .ToListAsync();

                //int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                //int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                //int recordsTotal = records.Count;
                //var paginatedRecords = records.ToList();
                //return Ok(new {recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = paginatedRecords});
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = records.Count();
                var record = records.OrderBy(x=>x.BuyerName).ThenByDescending(x=>x.OrderDate).ThenBy(x=>x.OrderNo).ThenBy(x=>x.EmployeeName).Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
    }
}