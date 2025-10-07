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
    public class SaleMonthCategoryWiseController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public SaleMonthCategoryWiseController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }


		//    [HttpPost]
		//    [Route("SaleMonthCategoryWiseList")]
		//    public IActionResult SaleMonthCategoryWiseList([FromBody] SaleMonthWiseSearch _search)
		//    {
		//        try
		//        {
		//            IQueryable<ViewSaleMonthCategoryWise> query = _context.ViewSaleMonthCategoryWise;

		//if (_search.FItemCategory_ID > 0)
		//	query = query.Where(x => x.ProductCategoryID == _search.FItemCategory_ID);
		//if (_search.FItemSubCategory_ID > 0)
		//	query = query.Where(x => x.ProductSubCategoryID == _search.FItemSubCategory_ID);
		//if (_search.MonthId > 0)
		//	query = query.Where(x => x.MonthId == _search.MonthId);
		//if (_search.Year > 0)
		//	query = query.Where(x => x.Year == _search.Year);

		//query = query.OrderByDescending(x => x.Year);
		//            int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
		//            int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
		//            int recordsTotal = 0;

		//            recordsTotal = query.Count();
		//            var record = query.Skip(skip).Take(pageSize).ToList();
		//            var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
		//            return Ok(jsonData);
		//        }
		//        catch (Exception ex)
		//        {
		//            return Ok(ex.InnerException);
		//        }
		//    }
		//[HttpPost]
		//[Route("SaleMonthCategoryWiseList")]
		//public IActionResult SaleMonthCategoryWiseList([FromBody] SaleMonthWiseSearch _search)
		//{
		//    try
		//    {
		//        IQueryable<ViewSaleMonthCategoryWise> query = _context.ViewSaleMonthCategoryWise;

		//        if (_search.FItemCategory_ID > 0)
		//            query = query.Where(x => x.ProductCategoryID == _search.FItemCategory_ID);
		//        if (_search.FItemSubCategory_ID > 0)
		//            query = query.Where(x => x.ProductSubCategoryID == _search.FItemSubCategory_ID);
		//        if (_search.MonthId > 0)
		//            query = query.Where(x => x.MonthId == _search.MonthId);
		//        if (_search.Year > 0)
		//            query = query.Where(x => x.Year == _search.Year);

		//        query = query.OrderByDescending(x => x.Year);
		//        int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
		//        int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
		//        int recordsTotal = 0;

		//        recordsTotal = query.Count();
		//        var record = query.Skip(skip).Take(pageSize).ToList();
		//        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
		//        return Ok(jsonData);
		//    }
		//    catch (Exception ex)
		//    {
		//        return Ok(ex.InnerException);
		//    }
		//}
		[HttpPost]
		[Route("GetSaleMonthCategoryWiseList")]
		public IActionResult GetSaleMonthCategoryWiseList([FromBody] SaleMonthWiseSearch _search)
		{
			try
			{
				IQueryable<ViewSaleMonthCategoryWise> query = _context.ViewSaleMonthCategoryWise;

				if (_search.FItemCategory_ID > 0)
					query = query.Where(x => x.ProductCategoryID == _search.FItemCategory_ID);
				if (_search.FItemSubCategory_ID > 0)
					query = query.Where(x => x.ProductSubCategoryID == _search.FItemSubCategory_ID);
				if (_search.MonthId > 0)
					query = query.Where(x => x.MonthId == _search.MonthId);
				if (_search.Year > 0)
					query = query.Where(x => x.Year == _search.Year);
				query = query.OrderByDescending(x => x.Year);

				//var record = query.ToListAsync();

				return Ok(query);
			}
			catch (Exception ex)
			{
				return Ok(ex.InnerException);
			}
		}

		[HttpPost]
		[Route("GetSaleMonthList")]
		public IActionResult GetSaleMonthList([FromBody] SaleMonthWiseSearch _search)
		{
			try
			{
				IQueryable<ViewSaleMonthCategoryWise> query = _context.ViewSaleMonthCategoryWise;

				if (_search.FItemCategory_ID > 0)
					query = query.Where(x => x.ProductCategoryID == _search.FItemCategory_ID);
				if (_search.FItemSubCategory_ID > 0)
					query = query.Where(x => x.ProductSubCategoryID == _search.FItemSubCategory_ID);

				int currentYear = DateTime.Now.Year;
				int currentMonth = DateTime.Now.Month;
				
				query = query.Where(x => x.MonthId == currentMonth && x.Year == currentYear);

				query = query.OrderByDescending(x => x.Year);

				return Ok(query);
			}
			catch (Exception ex)
			{
				return Ok(ex.InnerException);
			}
		}

	}
}
