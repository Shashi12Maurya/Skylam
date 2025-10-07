using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class RMLeadTimeSetUpController : ControllerBase
    {
        private readonly DBContext _context;
        private readonly IMemoryCache _memoryCache;

        public RMLeadTimeSetUpController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET: api/RMLeadTimeSetUp
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.TblRMLeadTimeSetUp.AsNoTracking();
            return Ok(list);
        }

        // GET: api/RMLeadTimeSetUp/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(long id)
        {
            var item = _context.TblRMLeadTimeSetUp.Find(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // GET: api/RMLeadTimeSetUp/list?search=...
        [HttpGet("list")]
        public IActionResult Search([FromQuery] string search)
        {
            var query = _context.TblRMLeadTimeSetUp.AsQueryable();
            //if (!string.IsNullOrWhiteSpace(search))
            //    query = query.Where(x => (x.CategoryId.HasValue && x.Category.CategoryName.Contains(search))
            //                           || (x.RMId.HasValue && x.RawMaterial.Name.Contains(search)));
            return Ok(query.OrderByDescending(x => x.RMLeadTimeSetupId));
        }

        // POST: api/RMLeadTimeSetUp
        //[HttpPost]
        //public IActionResult Post([FromBody] List<TblRMLeadTimeSetUp> values)
        //{
        //    if (values == null || values.Count == 0)
        //        return BadRequest("No data provided");

        //    foreach (var val in values)
        //    {
        //        val.RMLeadTimeSetupId = 0;
        //        // Ensure only one scope is set
        //        if (val.CategoryId.HasValue && val.RMId.HasValue)
        //            return BadRequest("Each record must specify either CategoryId or RMId, not both.");

        //        // If category-level, clear RMId
        //        if (val.CategoryId.HasValue)
        //            val.RMId = null;
        //        // If RM-level, clear CategoryId
        //        else if (val.RMId.HasValue)
        //            val.CategoryId = null;
        //        else
        //            return BadRequest("Each record must specify CategoryId or RMId.");

        //        val.CreatedOn = DateTime.Now;
        //        _context.TblRMLeadTimeSetUp.Add(val);
        //    }
        //    _context.SaveChanges();
        //    return Ok("Lead time setup saved");
        //}
        [HttpPost]
        public IActionResult Post([FromBody] List<TblRMLeadTimeSetUp> values)
        {
            if (values == null || values.Count == 0)
                return BadRequest("No data provided");

            foreach (var val in values)
            {
                // Ensure valid scope
                if (val.CategoryId.HasValue && val.RMId.HasValue)
                    return BadRequest("Each record must specify either CategoryId or RMId, not both.");

                if (!val.CategoryId.HasValue && !val.RMId.HasValue)
                    return BadRequest("Each record must specify CategoryId or RMId.");

                // Check for existing record based on scope
                TblRMLeadTimeSetUp existing = null;

                if (val.RMId.HasValue)
                {
                    existing = _context.TblRMLeadTimeSetUp.FirstOrDefault(x => x.RMId == val.RMId);
                }
                else if (val.CategoryId.HasValue)
                {
                    existing = _context.TblRMLeadTimeSetUp.FirstOrDefault(x => x.CategoryId == val.CategoryId);
                }

                if (existing != null)
                {
                    // Update existing
                    existing.LeadTimeDays = val.LeadTimeDays;
                    existing.BufferDays = val.BufferDays;
                    existing.CreatedOn = DateTime.Now;
                    _context.TblRMLeadTimeSetUp.Update(existing);
                }
                else
                {
                    // Insert new
                    val.RMLeadTimeSetupId = 0;
                    val.CreatedOn = DateTime.Now;
                    _context.TblRMLeadTimeSetUp.Add(val);
                }
            }

            _context.SaveChanges();
            return Ok("Lead time setup saved");
        }

        // PUT: api/RMLeadTimeSetUp
        [HttpPut]
        public IActionResult Put([FromBody] TblRMLeadTimeSetUp value)
        {
            var existing = _context.TblRMLeadTimeSetUp.Find(value.RMLeadTimeSetupId);
            if (existing == null) return NotFound();

            existing.LeadTimeDays = value.LeadTimeDays;
            existing.BufferDays = value.BufferDays;
            existing.IsActive = value.IsActive;
            _context.TblRMLeadTimeSetUp.Update(existing);
            _context.SaveChanges();
            return Ok("Record updated");
        }

        // DELETE: api/RMLeadTimeSetUp/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            var existing = _context.TblRMLeadTimeSetUp.Find(id);
            if (existing == null) return NotFound();

            _context.TblRMLeadTimeSetUp.Remove(existing);
            _context.SaveChanges();
            return Ok("Record deleted");
        }

        [HttpGet("GetCategoryWiseLeadTime")]
        public IQueryable<ViewCategoryWiseLeadTimeSetUp> GetCategoryWiseLeadTime()
        {
            return _context.ViewCategoryWiseLeadTimeSetUp.OrderBy(x=>x.CategoryName).AsQueryable();
        }

        [HttpGet("GetRMWiseLeadTimeByCategory/{categoryId}")]
        public IQueryable<ViewRMWiseLeadTimeSetUp> GetRMWiseLeadTimeByCategory(long categoryId)
        {
            return _context.ViewRMWiseLeadTimeSetUp.Where(x=>x.CategoryId == categoryId).OrderBy(x => x.RMName).AsQueryable();
        }
    }
}
