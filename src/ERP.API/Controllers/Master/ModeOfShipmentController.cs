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
    public class ModeOfShipmentController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ModeOfShipmentController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ModeOfShipmentDetails.Where(x => x.ModeOfShipmentID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] ModeOfShipmentDetails value)
        {
            try
            {
                long ModeOfShipmentID = 0;
                var lastModeOfShipment = _context.ModeOfShipmentDetails.OrderBy(x => x.ModeOfShipmentID).LastOrDefault();
                ModeOfShipmentID = (lastModeOfShipment == null ? 0 : lastModeOfShipment.ModeOfShipmentID) + 1;

                value.ModeOfShipmentID = ModeOfShipmentID;
                _context.ModeOfShipmentDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetModeOfShipmentList")]
        public IActionResult GetModeOfShipmentList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ModeOfShipmentDetails.OrderByDescending(x => x.ModeOfShipmentID));
                else
                    return Ok(_context.ModeOfShipmentDetails
                        .Where(x => x.ModeOfShipment.Contains(search) || x.Remark.Contains(search))
                        .OrderByDescending(x => x.ModeOfShipmentID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutModeOfShipment")]
        public IActionResult PutModeOfShipment([FromBody] ModeOfShipmentDetails value)
        {
            try
            {
                var existing = _context.ModeOfShipmentDetails.Where(x => x.ModeOfShipmentID == value.ModeOfShipmentID).FirstOrDefault<ModeOfShipmentDetails>();
                if (existing == null)
                {
                    return Ok("Not Found");
                }
                existing.ModeOfShipmentID = value.ModeOfShipmentID;
                existing.ModeOfShipment = value.ModeOfShipment;
                existing.Remark = value.Remark;
                _context.ModeOfShipmentDetails.Update(existing);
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
        public IActionResult Delete(long id)
        {
            try
            {
                var existing = _context.ModeOfShipmentDetails.Where(x => x.ModeOfShipmentID == id).FirstOrDefault<ModeOfShipmentDetails>();
                if (existing != null)
                {
                    _context.ModeOfShipmentDetails.Remove(existing);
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
                var existing = _context.ModeOfShipmentDetails.Where(x => x.ModeOfShipment == value).FirstOrDefault<ModeOfShipmentDetails>();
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
        [Route("FillModeOfShipment")]
        public IActionResult FillModeOfShipment()
        {
            try
            {
                object fobcif;
                fobcif = _context.ModeOfShipmentDetails
                                    .OrderBy(c => c.ModeOfShipment)
                                    .Select(x => new { Id = x.ModeOfShipmentID, Value = x.ModeOfShipment }).ToList();
                return Ok(fobcif);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
