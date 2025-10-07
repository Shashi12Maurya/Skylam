using ERP.API;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api
{
//add line for test Giton 18.08.2025
    [Route("api/[controller]")]
    public class UnitController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public UnitController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<UnitDetails> Get()
        {
            return _context.UnitDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.UnitDetails.Where(x => x.Uid == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetUnitList")]
        public IActionResult GetUnitList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.UnitDetails.OrderByDescending(x => x.Uid));
                else
                    return Ok(_context.UnitDetails
                        .Where(x => x.Uname.Contains(search) || x.Usname.Contains(search))
                        .OrderByDescending(x => x.Uid));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewUnitId")]
        public IActionResult GetNewUnitId()
        {
            try
            {
                long UnitId = 0;
                var lastUnit = _context.UnitDetails.OrderBy(x => x.Uid).LastOrDefault();
                UnitId = (lastUnit == null ? 0 : lastUnit.Uid) + 1;
                return Ok(UnitId);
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
                var existingThread = _context.UnitDetails.Where(x => x.Uname == value).FirstOrDefault<UnitDetails>();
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
        public IActionResult Post([FromBody] UnitDetails value)
        {
            try
            {
                _context.UnitDetails.Add(value);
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
        public IActionResult Put([FromBody] UnitDetails value)
        {
            try
            {
                var existingUnit = _context.UnitDetails.Where(x => x.Uid == value.Uid).FirstOrDefault<UnitDetails>();
                if (existingUnit == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingUnit.Usname = value.Usname;
                existingUnit.Uname = value.Uname;
                existingUnit.Udesc = value.Udesc;
                _context.UnitDetails.Update(existingUnit);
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
                var existingUnit = _context.UnitDetails.Where(x => x.Uid == id).FirstOrDefault<UnitDetails>();
                if (existingUnit != null)
                {
                    _context.UnitDetails.Remove(existingUnit);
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
        [Route("UnitList")]
        public IActionResult UnitList()
        {
            try
            {
                object unit;
                unit = _context.UnitDetails
                                    .OrderBy(c => c.Usname)
                                    .Select(x => new { Id = x.Uid, Value = x.Usname }).ToList();

                return Ok(unit);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
