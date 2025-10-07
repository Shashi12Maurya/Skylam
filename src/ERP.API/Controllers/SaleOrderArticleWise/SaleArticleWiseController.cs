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
    public class SaleArticleWiseController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        public SaleArticleWiseController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("GetSaleArticleWise")]
        public IActionResult GetSaleArticleWise([FromBody] SaleArticleWiseSearch _search)
        {
            try
            {
                IQueryable<ViewSaleReportArticleWise> query = _context.ViewSaleReportArticleWise;

                 if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.CategoryId > 0)
                    query = query.Where(x => x.MasterBelongTo == _search.CategoryId);
                if (_search.SubCategoryId > 0)
                    query = query.Where(x => x.BelongTo == _search.SubCategoryId);
                if (_search.Year > 0)
                    query = query.Where(x => x.Year == _search.Year);
                if (_search.MonthId > 0)
                    query = query.Where(x => x.MonthId == _search.MonthId);
                query = query.OrderBy(x => x.BuyerId) ;

                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetSaleCategoryWisePrint")]
        public IActionResult GetSaleCategoryWisePrint([FromBody] SaleArticleWiseSearch _search)
        {
            try
            {
                IQueryable<ViewSaleReportArticleWise> query = _context.ViewSaleReportArticleWise;

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.CategoryId > 0)
                    query = query.Where(x => x.MasterBelongTo == _search.CategoryId);
                if (_search.SubCategoryId > 0)
                    query = query.Where(x => x.BelongTo == _search.SubCategoryId);
                if (_search.Year > 0)
                    query = query.Where(x => x.Year == _search.Year);
                if (_search.MonthId > 0)
                    query = query.Where(x => x.MonthId == _search.MonthId);
                query = query.OrderBy(x => x.MonthId);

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