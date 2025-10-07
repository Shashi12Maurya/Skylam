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
    public class CompositionTypeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public CompositionTypeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        [Route("GetCompositionTypeList")]
        public IActionResult GetCompositionTypeList()
        {
            try
            {
                object compsitiontype;
                compsitiontype = _context.CH_CompositionType
                                .OrderBy(x => x.CompositionTypeId)
                                .Select(x => new { Id = x.CompositionTypeId, Value = x.CompositionType })
                                .ToList();
                return Ok(compsitiontype);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
