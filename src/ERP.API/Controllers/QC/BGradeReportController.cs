using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class BGradeReportController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string sort_session = "";
        UserTokenInfo _UserTokenInfo;
        public BGradeReportController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("GetPRD_ViewBGradeDaily")]
        public IActionResult GetPRD_ViewBGradeDaily([FromBody] ProductSearch PS)
        {
            try
            {
                IQueryable<PRD_ViewBGradeDailyReport> query = _context.PRD_ViewBGradeDailyReport;
                if (PS.ChkCreateDateFromInt == 1 && PS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.ProductOpStockEntryDate >= PS.CreateDateFrom && x.ProductOpStockEntryDate <= PS.CreateDateTo);
                if (PS.ChkCreateDateFromInt == 1 && PS.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.ProductOpStockEntryDate == (PS.CreateDateFrom));
                if (PS.ErrorCodeId > 0)
                    query = query.Where(x => x.ErrorCodeId == PS.ErrorCodeId);
                query = query.OrderBy(x => x.ProductOpStockEntryDate).ThenBy(x => x.GradeCode);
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
