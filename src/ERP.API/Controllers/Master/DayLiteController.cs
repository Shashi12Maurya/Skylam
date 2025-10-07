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
    public class DayLiteController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public DayLiteController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<TblDayLite> Get()
        {
            return _context.TblDayLite.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.TblDayLite.Where(x => x.DayLiteId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetDayLiteList")]
        public IActionResult GetDayLiteList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.TblDayLite.OrderByDescending(x => x.DayLiteId));
                else
                    return Ok(_context.TblDayLite
                        .Where(x =>  x.Remark.Contains(search))
                        .OrderByDescending(x => x.DayLiteId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        public long GetNewDayLiteId()
        {

            long DayLiteId = 0;
            var last = _context.TblDayLite.OrderBy(x => x.DayLiteId).LastOrDefault();
            DayLiteId = (last == null ? 0 : last.DayLiteId) + 1;
            return DayLiteId;

        }
        [HttpPost]
        public IActionResult Post([FromBody] TblDayLite value)
        {
            try
            {
                
                long DayLiteId = GetNewDayLiteId();
                value.DayLiteId = DayLiteId;
                _context.TblDayLite.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] TblDayLite value)
        {
            try
            {
                var existing = _context.TblDayLite.Where(x => x.DayLiteId == value.DayLiteId).FirstOrDefault<TblDayLite>();
                if (existing == null)
                {
                    return Ok("Not Found");
                }
                existing.DayLite = value.DayLite;
               
                existing.Remark = value.Remark;
                _context.TblDayLite.Update(existing);
                _context.SaveChanges();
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
                var existing = _context.TblDayLite.Where(x => x.DayLiteId == id).FirstOrDefault<TblDayLite>();
                if (existing != null)
                {
                    _context.TblDayLite.Remove(existing);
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
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(int value)
        {
            try
            {
                var existing = _context.TblDayLite.Where(x => x.DayLite == value).FirstOrDefault<TblDayLite>();
                if (existing != null)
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

        [HttpGet]
        [Route("GetListDayLite")]
        public IActionResult GetListDayLite()
        {
            try
            {
                object deptts;
                deptts = _context.TblDayLite
                                .OrderBy(x => x.DayLite)
                                .Select(x => new { Id = x.DayLiteId, Value = x.DayLiteId })
                                .ToList();
                return Ok(deptts);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
