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
    public class GradeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public GradeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<GradeDetails> Get()
        {
            return _context.GradeDetails.AsQueryable();
        }        

        [HttpGet]
        [Route("GetGradeList")]
        public IActionResult GetGradeList()
        {
            try
            {
                object obj = _context.GradeDetails
                                    .OrderBy(c => c.GradeCode)
                                    .Select(x => new { Id = x.GradeCode, Value = x.GradeCode }).ToList();
                return Ok(obj);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
