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
    public class TaxController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public TaxController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<TaxDetails> Get()
        {
            return _context.TaxDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.TaxDetails.Where(x => x.TaxId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("FillTax")]
        public IActionResult FillTax()
        {
            try
            {
                object tax;
                tax = _context.TaxDetails
                                        .OrderBy(c => c.TaxFullName)
                                        .Select(x => new { Id = x.TaxId, Value = x.TaxFullName }).ToList();
                return Ok(tax);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetTaxList")]
        public IActionResult GetTaxList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.TaxDetails.OrderByDescending(x => x.TaxId));
                else
                    return Ok(_context.TaxDetails
                        .Where(x => x.TaxName.Contains(search) || x.TaxFullName.Contains(search))
                        .OrderByDescending(x => x.TaxId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewTaxId")]
        public IActionResult GetNewTaxId()
        {
            try
            {
                long TaxId = 0;
                var lastTax = _context.TaxDetails.OrderBy(x => x.TaxId).LastOrDefault();
                TaxId = (lastTax == null ? 0 : lastTax.TaxId) + 1;
                return Ok(TaxId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetTaxRate/{id}")]
        public IActionResult GetTaxRate(int id)
        {
            try
            {
                // Find the tax details for the given TaxId
                var tax = _context.TaxDetails
                            .Where(x => x.TaxId == id) // Ensure you're getting the latest one
                            .FirstOrDefault();
                double taxRate = tax?.TaxPer ?? 0;
                return Ok(taxRate);
            }
            catch (Exception ex)
            {
                // Return the exception message for error handling
                return Ok(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingTax = _context.TaxDetails.Where(x => x.TaxFullName == value).FirstOrDefault<TaxDetails>();
                if (existingTax != null)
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
        public IActionResult Post([FromBody] TaxDetails value)
        {
            try
            {
                _context.TaxDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] TaxDetails value)
        {
            try
            {
                var existingTax = _context.TaxDetails.Where(x => x.TaxId == value.TaxId).FirstOrDefault<TaxDetails>();
                if (existingTax == null)
                {
                    return Ok("Not Found");
                }
                existingTax.TaxName = value.TaxName;
                existingTax.TaxFullName = value.TaxFullName;
                existingTax.TaxPer = value.TaxPer;
                _context.TaxDetails.Update(existingTax);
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
                var existingTax = _context.TaxDetails.Where(x => x.TaxId == id).FirstOrDefault<TaxDetails>();
                if (existingTax != null)
                {
                    _context.TaxDetails.Remove(existingTax);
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
    }
}
