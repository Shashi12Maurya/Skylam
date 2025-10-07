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
    public class PortOfLoadingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public PortOfLoadingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<PortOfLoadingDetails> PortOfLoadingGet()
        {
            return _context.PortOfLoadingDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult PortOfLoadingGet(int id)
        {
            try
            {
                return Ok(_context.PortOfLoadingDetails.Where(x => x.PortOfLoadingId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetPortOfLoadingList")]
        public IActionResult GetPortOfLoadingList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.PortOfLoadingDetails.OrderByDescending(x => x.PortOfLoadingId));
                else
                    return Ok(_context.PortOfLoadingDetails
                        .Where(x => x.PortOfLoadingName.Contains(search))
                        .OrderByDescending(x => x.PortOfLoadingId));


            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingPortOfLoading = _context.PortOfLoadingDetails.Where(x => x.PortOfLoadingName == value).FirstOrDefault<PortOfLoadingDetails>();
                if (existingPortOfLoading != null)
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
        public IActionResult Post([FromBody] PortOfLoadingDetails value)
        {
            try
            {
                long PortOfLoadingId = 0;
                var lastPortOfLoadingId = _context.PortOfLoadingDetails.OrderBy(x => x.PortOfLoadingId).LastOrDefault();
                PortOfLoadingId = (lastPortOfLoadingId == null ? 0 : lastPortOfLoadingId.PortOfLoadingId) + 1;
                value.PortOfLoadingId = PortOfLoadingId;
                _context.PortOfLoadingDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] PortOfLoadingDetails value)
        {
            try
            {
                var existingPortOfLoading = _context.PortOfLoadingDetails.Where(x => x.PortOfLoadingId == value.PortOfLoadingId).FirstOrDefault<PortOfLoadingDetails>();
                if (existingPortOfLoading == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingPortOfLoading.PortOfLoadingName = value.PortOfLoadingName;
                existingPortOfLoading.PortOfLoadingDesc = value.PortOfLoadingDesc;
                _context.PortOfLoadingDetails.Update(existingPortOfLoading);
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

        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingPortOfLoading = _context.PortOfLoadingDetails.Where(x => x.PortOfLoadingId == id).FirstOrDefault<PortOfLoadingDetails>();
                if (existingPortOfLoading != null)
                {
                    _context.PortOfLoadingDetails.Remove(existingPortOfLoading);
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

        [Route("GetListPortOfLoading")]
        public IActionResult GetListPortOfLoading()
        {
            try
            {
                object PortOfLoading;
                PortOfLoading = _context.PortOfLoadingDetails
                                    .OrderBy(c => c.PortOfLoadingId)
                                    .Select(x => new { Id = x.PortOfLoadingId, Value = x.PortOfLoadingName }).ToList();
                return Ok(PortOfLoading);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
