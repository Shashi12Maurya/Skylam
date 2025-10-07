using ERP.API;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class RMWiseSalesController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        public RMWiseSalesController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }


        [HttpPost]
        [Route("RMWiseSalesList")]
        public IActionResult RMWiseSalesList([FromBody] MISSearch _search)
        {
            try
            {
                IQueryable<ViewOrderSalesMenList> query = _context.ViewOrderSalesMenList;


                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);

                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate >= (_search.OrderdateFrom) && x.OrderDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate == (_search.OrderdateFrom));

                if (_search.FactoryId > 0)
                    query = query.Where(x => x.FactoryId == _search.FactoryId);
                if (_search.SalesPersonId > 0)
                    query = query.Where(x => x.SalesPersonId == _search.SalesPersonId);

                if (_search.DispatchStatusId != 3)
                    query = query.Where(x => x.DispatchCompleteStatus == _search.DispatchStatusId);

                query = query.OrderByDescending(x => x.OrderMasterID);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).OrderByDescending(x => x.OrderMasterID).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetSalesMenMonthly")]
        public IQueryable<ViewSalesMenMonthly> GetSalesMenMonthly()
        {
            var data = _context.ViewSalesMenMonthly.OrderBy(x => x.OrderMonth).AsQueryable();
            return data;
        }
    }
}