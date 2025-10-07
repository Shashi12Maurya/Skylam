using ERP.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public UploadController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.UploadDetails.FirstOrDefault());
        }
    }
}
