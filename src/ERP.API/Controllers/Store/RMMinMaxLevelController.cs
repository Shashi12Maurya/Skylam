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
    public class RMMinMaxLevelController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public RMMinMaxLevelController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        //[HttpGet]
        //[Route("GetRMConsumptionDetails/{RMConsumeDays}/{MinRequirementDays}/{MaxRequirementDays}")]
        //public async Task<IActionResult> GetRMConsumptionDetails(int RMConsumeDays, int MinRequirementDays, int MaxRequirementDays)
        //{
        //    try
        //    {
        //        List<RMConsumptionDetail> _lstRMConsumptionDetail = await _context.RMConsumptionDetails
        //            .FromSqlRaw("EXEC SP_GetRMConsumptionDetails @p0, @p1, @p2", RMConsumeDays, MinRequirementDays, MaxRequirementDays)
        //            .ToListAsync();

        //        if (_lstRMConsumptionDetail == null || !_lstRMConsumptionDetail.Any())
        //        {
        //            return NotFound("No data found for the given parameters.");
        //        }

        //        return Ok(_lstRMConsumptionDetail);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        //[HttpPost]
        //[Route("GetRMConsumptionDetails")]
        //public async Task<IActionResult> GetRMConsumptionDetails([FromBody] RMMinMaxLevelSearch _search)
        //{
        //    try
        //    {
        //        List<RMConsumptionDetail> _lstRMConsumptionDetail = await _context.RMConsumptionDetails
        //            .FromSqlRaw("EXEC SP_GetRMConsumptionDetails @p0, @p1, @p2", _search.RMConsumptionDays, _search.MinDays, _search.MaxDays)
        //            .ToListAsync();

        //        if (_lstRMConsumptionDetail == null || !_lstRMConsumptionDetail.Any())
        //        {
        //            return NotFound("No data found for the given parameters.");
        //        }

        //        return Ok(_lstRMConsumptionDetail);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        [HttpPost]
        [Route("GetRMConsumptionDetails")]
        public async Task<IActionResult> GetRMConsumptionDetails([FromBody] RMMinMaxLevelSearch _search)
        {
            try
            {
                List<RMConsumptionDetail> _lstRMConsumptionDetail = await _context.RMConsumptionDetails
                    .FromSqlRaw("EXEC SP_GetRMConsumptionDetails @p0, @p1, @p2, @p3, @p4",
                        _search.RMConsumptionDays,
                        _search.MinDays,
                        _search.MaxDays,
                        _search.CategoryID ?? (object)DBNull.Value,
        _search.SubCategoryID ?? (object)DBNull.Value)
                    .ToListAsync();

                if (_lstRMConsumptionDetail == null || !_lstRMConsumptionDetail.Any())
                {
                    return Ok("No data found for the given parameters.");
                }

                return Ok(_lstRMConsumptionDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}
