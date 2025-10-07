using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class ProductLedgerController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ProductLedgerController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetProductList")]
        public IActionResult GetProductList()
        {
            try
            {
                object ProductL;
                    ProductL = _context.ProductDetails
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(ProductL);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("ProductLedger")]
        public async Task<IActionResult> ProductLedger([FromBody] MISSearch _osearch)
        {
            try
            {
                if (_osearch.ChkCreateDateFromInt == 0)
                {
                    _osearch.CreateDateFrom = null;
                }

                if (_osearch.ChkCreateDateToInt == 0)
                {
                    _osearch.CreateDateTo = null;
                }

                var result = await _context.ProductLedgerView.FromSqlRaw("EXEC GetProductLedger @ProductId = {0}, @FromDate = {1}, @ToDate = {2}",
                                    _osearch.FItemId, _osearch.CreateDateFrom, _osearch.CreateDateTo)
                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

    }
}