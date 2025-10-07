using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.Api
{
    //hift API Change on 24/Oct/2021 for Git
    //Line 2 Add after Line First
    [Route("api/[controller]")]
    public class ShiftController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ShiftController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ShiftDetails> Get()
        {
            return _context.ShiftDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ShiftDetails.Where(x => x.ShiftId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetShiftList")]
        public IActionResult GetShiftList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ShiftDetails.OrderByDescending(x => x.ShiftId));
                else
                    return Ok(_context.ShiftDetails
                        .Where(x => x.ShiftName.Contains(search) || x.ShiftName.Contains(search))
                        .OrderByDescending(x => x.ShiftId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewShiftId")]
        public IActionResult GetNewShiftId()
        {
            try
            {
                long ShiftId = 0;
                var lastShift = _context.ShiftDetails.OrderBy(x => x.ShiftId).LastOrDefault();
                ShiftId = (lastShift == null ? 0 : lastShift.ShiftId) + 1;
                return Ok(ShiftId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingThread = _context.ShiftDetails.Where(x => x.ShiftName == value).FirstOrDefault<ShiftDetails>();
                if (existingThread != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] ShiftDetails value)
        {
            try
            {
                _context.ShiftDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] ShiftDetails value)
        {
            try
            {
                var existingShift = _context.ShiftDetails.Where(x => x.ShiftId == value.ShiftId).FirstOrDefault<ShiftDetails>();
                if (existingShift == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingShift.ShiftName = value.ShiftName;
                existingShift.Remark = value.Remark;
                _context.ShiftDetails.Update(existingShift);
                _context.SaveChanges();
                //return new NoContentResult();
                //return Ok("1");
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingShift = _context.ShiftDetails.Where(x => x.ShiftId == id).FirstOrDefault<ShiftDetails>();
                if (existingShift != null)
                {
                    _context.ShiftDetails.Remove(existingShift);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("ShiftList")]
        public IActionResult ShiftList()
        {
            try
            {
                object Shift;
                Shift = _context.ShiftDetails
                                    .OrderBy(c => c.ShiftName)
                                    .Select(x => new { Id = x.ShiftId, Value = x.ShiftName }).ToList();

                return Ok(Shift);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
