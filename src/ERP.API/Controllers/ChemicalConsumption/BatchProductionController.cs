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
    public class BatchProductionController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public BatchProductionController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        [Route("GetDailyConsumptionReport")]
        public IActionResult GetDailyConsumptionReport()
        {
            try
            {
                var _lstCH_DailyProductionReport = _context.CH_DailyProductionReport
                    .FromSqlRaw("EXEC [dbo].[SP_CHDailyComsumption]").ToList();
                return Ok(_lstCH_DailyProductionReport);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

    }
}
