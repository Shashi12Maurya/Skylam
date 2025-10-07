using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class ProductMovementController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ProductMovementController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        //[HttpPost]
        //[Route("ProductMovementList")]
        //public IActionResult ProductMovementList([FromBody] ProductMovementSearch _osearch)
        //{
        //	try
        //	{
        //		IQueryable<ViewProductMovement> query = _context.ViewProductMovement;


        //		if (_osearch.ProductId > 0)
        //			query = query.Where(x => x.FitemId == _osearch.ProductId);

        //		if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
        //			query = query.Where(x => x.ItemCode == _osearch.MasterCode);

        //		if (_osearch.CategoryId > 0)
        //			query = query.Where(x => x.MasterBelongTo == _osearch.CategoryId);

        //		if (_osearch.SubCategoryId > 0)
        //			query = query.Where(x => x.BelongTo == _osearch.SubCategoryId);

        //		if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 1)
        //			query = query.Where(x => x.DispatchCompleteDate.Date >= (_osearch.DispatchCompleteDateFrom) && x.DispatchCompleteDate.Date <= _osearch.DispatchCompleteDateTo);

        //		if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 0)
        //			query = query.Where(x => x.DispatchCompleteDate.Date == (_osearch.DispatchCompleteDateFrom));

        //		var groupedQuery = query
        //			.GroupBy(x => new { x.ItemCode, x.ProductCategoryName, x.ProductSubCategoryName }) 
        //			.Select(g => new
        //			{
        //				g.Key.ItemCode,
        //				g.Key.ProductCategoryName,
        //				g.Key.ProductSubCategoryName,
        //				Quantity = g.Sum(x => x.Quantity) 
        //			}).ToList().OrderBy(X=>X.Quantity);

        //		//groupedQuery = groupedQuery.OrderBy(x => x.Quantity); 

        //		//int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
        //		//int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;

        //		//int recordsTotal = groupedQuery.Count();
        //		//var record = groupedQuery.Skip(skip).Take(pageSize).ToList();

        //		//var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //		//return Ok(jsonData);
        //		return Ok(groupedQuery);
        //	}
        //	catch (Exception ex)
        //	{
        //		return BadRequest(ex.InnerException);
        //	}
        //}

        //[HttpPost]
        //[Route("ProductMovementList")]
        //public async Task<IActionResult> ProductMovementList([FromBody] ProductMovementSearch _osearch)
        //{
        //    var topN = _osearch.NoOfArticles > 0 ? _osearch.NoOfArticles : 10;
        //    var days = _osearch.NoOfPastDays > 0 ? _osearch.NoOfPastDays : 90;

        //    var parameters = new List<SqlParameter>
        //    {
        //        new SqlParameter("@Days", days),
        //        new SqlParameter("@TopN", topN)
        //    };

        //    try
        //    {
        //        var records = await _context.ArticleMovementDto
        //            .FromSqlRaw("EXEC SP_ArticleMovementReport @Days, @TopN", parameters.ToArray())
        //            .ToListAsync();
        //        return Ok(records);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { error = ex.Message, inner = ex.InnerException?.Message });
        //    }
        //}

        [HttpPost]
        [Route("ProductMovementList")]
        public async Task<IActionResult> ProductMovementList([FromBody] ProductMovementSearch _osearch)
        {
          
            var days = _osearch.NoOfPastDays > 0 ? _osearch.NoOfPastDays : 90;

            
            var topN = _osearch.NoOfArticles >= 0 ? _osearch.NoOfArticles : 10;

            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@Days", days),
        new SqlParameter("@TopN", topN)
    };

            try
            {
                var records = await _context.ArticleMovementDto
                    .FromSqlRaw("EXEC SP_ArticleMovementReport @Days, @TopN", parameters.ToArray())
                    .ToListAsync();

                return Ok(records);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message, inner = ex.InnerException?.Message });
            }
        }

    }
}
