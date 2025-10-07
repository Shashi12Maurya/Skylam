using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class AgingReportController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public AgingReportController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("AgingList")]
        public IActionResult AgingList([FromBody] MISSearch _osearch)
        {
            try
            {
                IQueryable<ViewAgingList> query = _context.ViewAgingList;
                if (_osearch.FinishId > 0)
                    query = query.Where(x => x.FinishId == _osearch.FinishId);
                if (_osearch.CategoryId > 0)
                    query = query.Where(x => x.CategoryId == _osearch.CategoryId);

                if (_osearch.SubCategoryId > 0)
                    query = query.Where(x => x.SubCategoryId == _osearch.SubCategoryId);
                if (!string.IsNullOrEmpty(_osearch.GradeCode) && _osearch.GradeCode != "-- Select --")
                    query = query.Where(x => x.GradeCode == _osearch.GradeCode);

                if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
                    query = query.Where(x => x.ItemCode == _osearch.MasterCode);

                if (!string.IsNullOrEmpty(_osearch.BatchNo))
                    query = query.Where(x => x.BatchNo.Contains(_osearch.BatchNo));

                if (_osearch.NoofDays > 0)
                    query = query.Where(x => x.NoofDays >= _osearch.NoofDays);

                if (_osearch.ChkCreateDateFromInt == 1 && _osearch.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.ProductOpStockEntryDate >= (_osearch.CreateDateFrom) && x.ProductOpStockEntryDate <= _osearch.CreateDateTo);

                if (_osearch.ChkCreateDateFromInt == 1 && _osearch.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.ProductOpStockEntryDate == (_osearch.CreateDateFrom));

                query = query.OrderByDescending(x => x.NoofDays).ThenBy(x => x.ProductId);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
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