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
    public class DispatchSummaryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public DispatchSummaryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
      

        [HttpPost]
        [Route("GetViewDispatchSummaryDateWise")]
        public IActionResult GetViewQCSummeryDateWise([FromBody] DispatchSearch _osearch)
        {
            try
            {
                IQueryable<ViewDispatchProductList> query = _context.ViewDispatchProductList.Where(x=> x.DispatchCompleteStatus == 2);

                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.DispatchCompleteDate.Date >= (_osearch.DateFrom) && x.DispatchCompleteDate.Date <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.DispatchCompleteDate.Date == (_osearch.DateFrom));

                query = query.OrderBy(x => x.DispatchDate);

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
