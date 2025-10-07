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
    public class PaperTypeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public PaperTypeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        [Route("GetPaperTypeList")]
        public IActionResult GetPaperTypeList()
        {
            try
            {
                object papertype;
                papertype = _context.CH_PaperType
                                .OrderBy(x => x.PaperTypeId)
                                .Select(x => new { Id = x.PaperTypeId, Value = x.PaperType })
                                .ToList();
                return Ok(papertype);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
