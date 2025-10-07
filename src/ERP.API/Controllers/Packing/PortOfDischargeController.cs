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
    public class PortOfDischargeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public PortOfDischargeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<PortOfDischargeDetails> PortOfDischargeGet()
        {
            return _context.PortOfDischargeDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult PortOfDischargeGet(int id)
        {
            try
            {
                return Ok(_context.PortOfDischargeDetails.Where(x => x.PortOfDischargeId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetPortOfDischargeList")]
        public IActionResult GetPortOfDischargeList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.PortOfDischargeDetails.OrderByDescending(x => x.PortOfDischargeId));
                else
                    return Ok(_context.PortOfDischargeDetails
                        .Where(x => x.PortOfDischargeName.Contains(search))
                        .OrderByDescending(x => x.PortOfDischargeId));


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
                var existingPT = _context.PortOfDischargeDetails.Where(x => x.PortOfDischargeName == value).FirstOrDefault<PortOfDischargeDetails>();
                if (existingPT != null)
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
        public IActionResult Post([FromBody] PortOfDischargeDetails value)
        {
            try
            {
                long PortOfDischargeId = 0;
                var lastPortOfDischargeId = _context.PortOfDischargeDetails.OrderBy(x => x.PortOfDischargeId).LastOrDefault();
                PortOfDischargeId = (lastPortOfDischargeId == null ? 0 : lastPortOfDischargeId.PortOfDischargeId) + 1;
                value.PortOfDischargeId = PortOfDischargeId;
                _context.PortOfDischargeDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] PortOfDischargeDetails value)
        {
            try
            {
                var existingPortOfDischarge = _context.PortOfDischargeDetails.Where(x => x.PortOfDischargeId == value.PortOfDischargeId).FirstOrDefault<PortOfDischargeDetails>();
                if (existingPortOfDischarge == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingPortOfDischarge.PortOfDischargeName = value.PortOfDischargeName;
                existingPortOfDischarge.PortOfDischargeDesc = value.PortOfDischargeDesc;
                _context.PortOfDischargeDetails.Update(existingPortOfDischarge);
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
                var existingPortOfDischarge = _context.PortOfDischargeDetails.Where(x => x.PortOfDischargeId == id).FirstOrDefault<PortOfDischargeDetails>();
                if (existingPortOfDischarge != null)
                {
                    _context.PortOfDischargeDetails.Remove(existingPortOfDischarge);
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

        [Route("GetListPortOfDischarge")]
        public IActionResult GetListPortOfDischarge()
        {
            try
            {
                object PortOfDischarge;
                PortOfDischarge = _context.PortOfDischargeDetails
                                    .OrderBy(c => c.PortOfDischargeId)
                                    .Select(x => new { Id = x.PortOfDischargeId, Value = x.PortOfDischargeName }).ToList();
                return Ok(PortOfDischarge);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
