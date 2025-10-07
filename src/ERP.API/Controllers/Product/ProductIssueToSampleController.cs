using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductIssueToSampleController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ProductIssueToSampleController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        public long GetProductIssuetToSampleId()
        {

            long ProductIssuetToSampleId = 0;
            var last = _context.TblProductIssuetToSample.OrderBy(x => x.ProductIssuetToSampleId).LastOrDefault();
            ProductIssuetToSampleId = (last == null ? 0 : last.ProductIssuetToSampleId) + 1;
            return ProductIssuetToSampleId;
        }


        [HttpPost]
        public IActionResult Post([FromBody] TblProductIssuetToSample value)
        {
            try
            {

                var existingOpStock = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.QRCode);

                if (existingOpStock == null)
                {
                    return Ok(new { StatusCode = 404, Message = "QR Invalid" });
                }

                if (existingOpStock.Verify == 0)
                {
                    return Ok(new { StatusCode = 400, Message = "QR code is not verified." });
                }

                if (existingOpStock.QRDispatchStatus != 0)
                {
                    return Ok(new { StatusCode = 400, Message = "Not available In Stock" });
                }

                long ProductIssuetToSampleId = GetProductIssuetToSampleId();
                value.ProductIssuetToSampleId = ProductIssuetToSampleId;
                value.ProductId = existingOpStock.ProductId;
                value.GradeCode = existingOpStock.GradeCode;

                _context.TblProductIssuetToSample.Add(value);

                // Capture old status
                int oldStatus = existingOpStock.QRDispatchStatus;
                existingOpStock.QRDispatchStatus = 2;
                
                // Log the change
                var log = new QRDispatchStatusLog
                {
                    SourceFrom = "PostInTblProductIssueToSample",
                    QRCode = existingOpStock.QRCode,
                    OldQRDispatchStatus = oldStatus,
                    NewQRDispatchStatus = 2,
                    UserId = value.UserId,
                    EntryDateTime = DateTime.Now
                };
                _context.QRDispatchStatusLog.Add(log);

                _context.SaveChanges();

                return Ok(new { StatusCode = 200, Message = "Record Saved Successfully, QR Dispatch Status updated to 2" });
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500, Message = ex.InnerException?.Message ?? ex.Message });
            }
        }


        [HttpGet]
        [Route("GetProductCodeandNameList")]
        public IActionResult GetProductCodeandNameList()
        {
            try
            {
                object productcodeandnamelist;
                productcodeandnamelist = _context.ProductDetails
                                    .OrderBy(c => c.Name)
                                    .Select(x => new { Id = x.FitemId, Value = x.Name }).ToList();
                return Ok(productcodeandnamelist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("ProductIssueToSampleList")]
        public IActionResult ProductIssueToSampleList([FromBody] ProductIssuesToSampleSearch _search)
        {
            try
            {
                IQueryable<ViewDateWiseProductIssuetToSample> query = _context.ViewDateWiseProductIssuetToSample;

                if (_search.ProductId > 0)
                    query = query.Where(x => x.ProductId == _search.ProductId);
                if (_search.IssueType > 0)
                    query = query.Where(x => x.IssueType == _search.IssueType);

                if (_search.ChkProductIssuetToSampleDateFromInt == 1 && _search.ChkProductIssuetToSampleDateToInt == 1)
                    query = query.Where(x => x.ProductIssuetToSampleDate.Date >= (_search.ProductIssuetToSampleDateFrom) && x.ProductIssuetToSampleDate.Date <= _search.ProductIssuetToSampleDateTo);
                if (_search.ChkProductIssuetToSampleDateFromInt == 1 && _search.ChkProductIssuetToSampleDateToInt == 0)
                    query = query.Where(x => x.ProductIssuetToSampleDate.Date == (_search.ProductIssuetToSampleDateFrom));

                query = query.OrderByDescending(x => x.ProductIssuetToSampleDate);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingProductIssue = _context.TblProductIssuetToSample.Where(x => x.ProductIssuetToSampleId == id).FirstOrDefault<TblProductIssuetToSample>();
                if (existingProductIssue != null)
                {
                    _context.TblProductIssuetToSample.Remove(existingProductIssue);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
