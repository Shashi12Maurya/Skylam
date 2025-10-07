using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class SaleOrderSummaryController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        public SaleOrderSummaryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("GetViewSaleOrderDetails")]
        public IActionResult GetViewSaleOrderDetails([FromBody] OrderSearch _search)
        {
            try
            {
                //IQueryable<ViewSaleOrderDetails> query = _context.ViewSaleOrderDetails;
                IQueryable<ViewSaleOrderDetailsForSummary> query = _context.ViewSaleOrderDetailsForSummary;

                if (_search.OrderMasterID > 0)
                    query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);
                if (_search.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _search.ThicknessId);
                 if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.BrandId > 0)
                    query = query.Where(x => x.BrandId == _search.BrandId);
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate >= (_search.OrderdateFrom) && x.OrderDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate == (_search.OrderdateFrom));
                query = query.OrderBy(x => x.OrderMasterID) ;

                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetUpdateOrderList")]
        public async Task<IActionResult> GetSaleOrderBalancePrint([FromBody] OrderSearch _search)
        {
            try
            {
                IQueryable<ViewBalanceOrderWithSumQty> query = _context.ViewBalanceOrderWithSumQty.Where(x => x.IsApproved == 1);

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                query = query.OrderBy(x => x.OrderNo);

                var record = await query.ToListAsync();

                return Ok(record);
            }
            catch (Exception ex)
            {
                // Log the exception for more information
                return Ok(ex.InnerException?.Message ?? ex.Message); // Send more informative error
            }
        }

    }
}