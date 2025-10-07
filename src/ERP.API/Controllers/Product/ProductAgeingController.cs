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
    public class ProductAgeingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ProductAgeingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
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

        //[HttpPost]
        //[Route("ProductAgeingList")]
        //public IActionResult ProductAgeingList([FromBody] ProductAgeingSearch _search)
        //{
        //    try
        //    {
        //        IQueryable<ViewProductAgeing> query = _context.ViewProductAgeing;


        //        if (_search.FitemId > 0)
        //            query = query.Where(x => x.FitemId == _search.FitemId);

        //        if (_search.DaysSinceEntry >= 60)
        //            query = query.Where(x => x.DaysSinceEntry >= 60);


        //        query = query.OrderByDescending(x => x.DaysSinceEntry);
        //        int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
        //        int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
        //        int recordsTotal = 0;

        //        recordsTotal = query.Count();
        //        var record = query.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("ProductAgeingList")]
        public IActionResult ProductAgeingList([FromBody] ProductAgeingSearch _search)
        {
            try
            {
                IQueryable<ViewProductAgeing> query = _context.ViewProductAgeing;
                              
                if(_search.FitemId>0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                               
                if (_search.DaysSinceEntry >= 0) 
                {
                    query = query.Where(x => x.DaysSinceEntry >= _search.DaysSinceEntry);
                }

                query = query.OrderByDescending(x => x.DaysSinceEntry);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = query.Count(); 
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}