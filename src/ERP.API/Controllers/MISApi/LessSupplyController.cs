using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class LessSupplyController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public LessSupplyController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetOrderNoList/{buyerid}")]
        public IActionResult GetOrderNoList(long buyerid)
        {
            try
            {
                object ordernolist = _context.SaleOrderMaster.Where(x => x.BuyerId == buyerid)
                                        .OrderBy(c => c.OrderMasterID)
                                        .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();

                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetLessSupplyReport")]
        public IActionResult GetLessSupplyReport([FromBody] LessSupplySearch _search)
        {
            try
            {
                IQueryable<ViewLessSupplyReport> query = _context.ViewLessSupplyReport;

                if (_search.FItemCategory_ID > 0)
                    query = query.Where(x => x.ProductCategoryID == _search.FItemCategory_ID);
                if (_search.FItemSubCategory_ID > 0)
                    query = query.Where(x => x.ProductSubCategoryId == _search.FItemSubCategory_ID);
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.OrderMasterID > 0)
                    query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);

                if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode.Contains(_search.MasterCode));

                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate.Date >= (_search.OrderDateFrom) && x.OrderDate.Date <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate.Date == (_search.OrderDateFrom.Date));


                query = query.OrderByDescending(x => x.OrderMasterID);

                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();

                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message, stack = ex.StackTrace });
            }
        }

    }
}
