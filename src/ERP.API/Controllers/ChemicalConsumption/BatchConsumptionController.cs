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
    public class BatchConsumptionController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public BatchConsumptionController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
      

        [HttpPost]
        [Route("GetBatchConsumptionWisePrint")]
        public IActionResult GetBatchConsumptionWisePrint([FromBody] CH_BatchEntrySearch _osearch)
        {
            try
            {
                IQueryable<CH_BatchConsumptionReport> query = _context.CH_BatchConsumptionReport;


                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.BatchDate.Date >= (_osearch.DateFrom) && x.BatchDate.Date <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.BatchDate.Date == (_osearch.DateFrom));

                query = query.OrderBy(x => x.BatchDate);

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
