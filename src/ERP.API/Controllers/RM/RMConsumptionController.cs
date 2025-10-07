using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class RMConsumptionController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public RMConsumptionController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        [Route("GetRMCategoryDetail/{id}")]
        public IActionResult GetRMCategoryDetail(long id)
        {
            try
            {
                return Ok(_context.ViewRMConsumptionList.Where(x => x.CategoryID == id).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult SaveRMConsumption([FromBody] List<TblRMConsumption> list)
        {
            if (list == null || !list.Any())
                return BadRequest("No data received");

            long RMConsumptionId = 0;
            var lastproduction = _context.TblRMConsumption.OrderBy(x => x.RMConsumptionId).LastOrDefault();
            RMConsumptionId = (lastproduction == null ? 0 : lastproduction.RMConsumptionId);

            foreach (var item in list)
            {
                RMConsumptionId++;
                item.RMConsumptionId = RMConsumptionId;
                item.EntryDate = DateTime.Now;
                item.SessionYear = DateTime.Now.Year.ToString();
            }

            try
            {
                _context.TblRMConsumption.AddRange(list);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] List<TblRMConsumption> values)
        {
            if (values == null || !values.Any())
                return BadRequest(new { success = false, message = "No data received." });

            try
            {
                foreach (var item in values)
                {
                    if (item.RMConsumptionId <= 0)
                        continue; // skip invalid records

                    var existing = _context.TblRMConsumption
                        .FirstOrDefault(x => x.RMConsumptionId == item.RMConsumptionId);

                    if (existing != null)
                    {
                        // Update fields
                        existing.RItemID = item.RItemID;
                        existing.Consumption = item.Consumption;
                        existing.EntryDate = DateTime.Now;
                        existing.SessionYear = DateTime.Now.Year.ToString();
                        existing.UserId = item.UserId;

                        _context.TblRMConsumption.Update(existing);
                    }
                }

                _context.SaveChanges();

                return Ok("Record Updated.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error updating records.", error = ex.Message });
            }
        }



    }
}
