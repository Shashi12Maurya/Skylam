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
    public class InvoiceNotifyController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public InvoiceNotifyController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<InvoiceNotifyDetails> InvoiceNotifyGet()
        {
            return _context.InvoiceNotifyDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult InvoiceNotifyGet(int id)
        {
            try
            {
                return Ok(_context.InvoiceNotifyDetails.Where(x => x.InvoiceNotifyId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetInvoiceNotifyList")]
        public IActionResult GetInvoiceNotifyList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.InvoiceNotifyDetails.OrderByDescending(x => x.InvoiceNotifyId));
                else
                    return Ok(_context.InvoiceNotifyDetails
                        .Where(x => x.InvoiceNotifyName.Contains(search))
                        .OrderByDescending(x => x.InvoiceNotifyId));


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
                var existingPT = _context.InvoiceNotifyDetails.Where(x => x.InvoiceNotifyName == value).FirstOrDefault<InvoiceNotifyDetails>();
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
        public IActionResult Post([FromBody] InvoiceNotifyDetails value)
        {
            try
            {
                long InvoicePTId = 0;
                var lastInvoicePTId = _context.InvoiceNotifyDetails.OrderBy(x => x.InvoiceNotifyId).LastOrDefault();
                InvoicePTId = (lastInvoicePTId == null ? 0 : lastInvoicePTId.InvoiceNotifyId) + 1;
                value.InvoiceNotifyId = InvoicePTId;
                _context.InvoiceNotifyDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] InvoiceNotifyDetails value)
        {
            try
            {
                var existingInvoicePT = _context.InvoiceNotifyDetails.Where(x => x.InvoiceNotifyId == value.InvoiceNotifyId).FirstOrDefault<InvoiceNotifyDetails>();
                if (existingInvoicePT == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingInvoicePT.InvoiceNotifyName = value.InvoiceNotifyName;
                existingInvoicePT.InvoiceNotifyAddress = value.InvoiceNotifyAddress;
                _context.InvoiceNotifyDetails.Update(existingInvoicePT);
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
                var existingInvoicePT = _context.InvoiceNotifyDetails.Where(x => x.InvoiceNotifyId == id).FirstOrDefault<InvoiceNotifyDetails>();
                if (existingInvoicePT != null)
                {
                    _context.InvoiceNotifyDetails.Remove(existingInvoicePT);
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

        [Route("GetListInvoiceNotify")]
        public IActionResult GetListInvoiceNotify()
        {
            try
            {
                object InvoiceNotify;
                InvoiceNotify = _context.InvoiceNotifyDetails
                                    .OrderBy(c => c.InvoiceNotifyId)
                                    .Select(x => new { Id = x.InvoiceNotifyId, Value = x.InvoiceNotifyName }).ToList();
                return Ok(InvoiceNotify);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
