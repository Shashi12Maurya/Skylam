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
    public class PressMasterController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public PressMasterController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<TblPressMaster> Get()
        {
            return _context.TblPressMaster.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.TblPressMaster.Where(x => x.PressMasterId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPressMasterList")]
        public IActionResult GetPressMasterList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.TblPressMaster.OrderByDescending(x => x.PressMasterId));
                else
                    return Ok(_context.TblPressMaster
                        .Where(x => x.PressName.Contains(search))
                        .OrderByDescending(x => x.PressMasterId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

		public long GetNewPressMasterId()
		{

			long PressMasterId = 0;
			var last = _context.TblPressMaster.OrderBy(x => x.PressMasterId).LastOrDefault();
            PressMasterId = (last == null ? 0 : last.PressMasterId) + 1;
			return PressMasterId;

		}
		[HttpPost]
        public IActionResult Post([FromBody] TblPressMaster value)
        {
            try
            {
				long PressMasterId = GetNewPressMasterId();
				value.PressMasterId = PressMasterId;
				_context.TblPressMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] TblPressMaster value)
        {
            try
            {
                var existing = _context.TblPressMaster.Where(x => x.PressMasterId == value.PressMasterId).FirstOrDefault<TblPressMaster>();
                if (existing == null)
                {
                    return Ok("Not Found");
                }

                existing.PressName = value.PressName;
				
                _context.TblPressMaster.Update(existing);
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
                var existing = _context.TblPressMaster.Where(x => x.PressMasterId == id).FirstOrDefault<TblPressMaster>();
                if (existing != null)
                {
                    _context.TblPressMaster.Remove(existing);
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
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existing = _context.TblPressMaster.Where(x => x.PressName == value).FirstOrDefault<TblPressMaster>();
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
        [Route("GetPressList")]
        public IActionResult GetPressList()
        {
            try
            {
                object pressmasterlist;
                pressmasterlist = _context.TblPressMaster
                                .OrderBy(x => x.PressName)
                                .Select(x => new { Id = x.PressMasterId, Value = x.PressName })
                                .ToList();
                return Ok(pressmasterlist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
