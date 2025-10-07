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
    public class NonMovingProductController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public NonMovingProductController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }


        [HttpPost]
        [Route("GetViewNonMovingProduct")]
        public IActionResult GetViewNonMovingProduct([FromBody] RMSearch RMS)
        {
            try
            {
                int x = RMS.NoOfDays;
                var nonDispatchedProducts = _context.ViewProductLastDispatch.Where(p => p.DaysDifference == -1 || p.DaysDifference >= x).ToList();

                return Ok(nonDispatchedProducts);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }



    }
}
