using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductStockOfAllUnitController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ProductStockOfAllUnitController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetAllUnitName")]
        public IActionResult GetAllUnitName()
        {
            try
            {
                var tissueorbarrier = _context.ProductStockSources
                                             .OrderBy(c => c.Id)
                                             .Select(x => new { Id = x.Id, Value = x.DbName }).ToList();
                return Ok(tissueorbarrier);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("ProductStockOfAllUnit")]
        public async Task<IActionResult> ProductStockOfAllUnit([FromBody] MISSearch _osearch)
        {
            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@CategoryIds",
            !string.IsNullOrEmpty(_osearch.MultiCategoryIds) ? (object)_osearch.MultiCategoryIds : DBNull.Value),

        new SqlParameter("@SubCategoryId",
            _osearch.SubCategoryId > 0 ? (object)_osearch.SubCategoryId : DBNull.Value),

        new SqlParameter("@ItemCode",
            !string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --"
            ? (object)_osearch.MasterCode : DBNull.Value),

        new SqlParameter("@FitemId",
            _osearch.ProductId > 0 ? (object)_osearch.ProductId : DBNull.Value),

        new SqlParameter("@UnitNames",
            !string.IsNullOrEmpty(_osearch.UnitNames) ? (object)_osearch.UnitNames : DBNull.Value)
    };

            try
            {
                var records = await _context.ViewProductStockOfAllUnit
                    .FromSqlRaw(@"EXEC usp_GetProductStockOfAllUnitDymanicDB 
                @CategoryIds, 
                @SubCategoryId, 
                @ItemCode, 
                @FitemId, 
                @UnitNames", parameters.ToArray())
                    .ToListAsync();

                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = records.Count;

                var paginatedRecords = records.ToList();

                return Ok(new
                {
                    recordsFiltered = recordsTotal,
                    recordsTotal = recordsTotal,
                    data = paginatedRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

    }
}
