using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class MISDispatchSummaryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public MISDispatchSummaryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
      
        [HttpPost]
        [Route("GetDispatchDateBuyerWisePrint")]
        public IActionResult GetDispatchDateBuyerWisePrint([FromBody] MISSearch _osearch)
        {
            try
            {
                IQueryable<ViewDispatchSummaryDateBuyerWise> query = _context.ViewDispatchSummaryDateBuyerWise;

                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                if (_osearch.ChkCreateDateFromInt == 1 && _osearch.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.DispatchCompleteDate.Date >= (_osearch.CreateDateFrom) && x.DispatchCompleteDate.Date <= _osearch.CreateDateTo);

                if (_osearch.ChkCreateDateFromInt == 1 && _osearch.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.DispatchCompleteDate.Date == (_osearch.CreateDateFrom));

                query = query.OrderBy(x => x.DispatchCompleteDate);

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
