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
    public class InvoiceDeliveryTermsController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public InvoiceDeliveryTermsController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<InvoiceDeliveryTermsDetails> InvoiceDeliveryTermsGet()
        {
            return _context.InvoiceDeliveryTermsDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult InvoiceDeliveryTermsGet(int id)
        {
            try
            {
                return Ok(_context.InvoiceDeliveryTermsDetails.Where(x => x.InvoiceDeliveryTermsId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetInvoiceDeliveryTermsList")]
        public IActionResult GetInvoiceDeliveryTermsList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.InvoiceDeliveryTermsDetails.OrderByDescending(x => x.InvoiceDeliveryTermsId));
                else
                    return Ok(_context.InvoiceDeliveryTermsDetails
                        .Where(x => x.InvoiceDeliveryTermsName.Contains(search))
                        .OrderByDescending(x => x.InvoiceDeliveryTermsId));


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
                var existingPT = _context.InvoiceDeliveryTermsDetails.Where(x => x.InvoiceDeliveryTermsName == value).FirstOrDefault<InvoiceDeliveryTermsDetails>();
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
        public IActionResult Post([FromBody] InvoiceDeliveryTermsDetails value)
        {
            try
            {
                long InvoicePTId = 0;
                var lastInvoicePTId = _context.InvoiceDeliveryTermsDetails.OrderBy(x => x.InvoiceDeliveryTermsId).LastOrDefault();
                InvoicePTId = (lastInvoicePTId == null ? 0 : lastInvoicePTId.InvoiceDeliveryTermsId) + 1;
                value.InvoiceDeliveryTermsId = InvoicePTId;
                _context.InvoiceDeliveryTermsDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] InvoiceDeliveryTermsDetails value)
        {
            try
            {
                var existingInvoicePT = _context.InvoiceDeliveryTermsDetails.Where(x => x.InvoiceDeliveryTermsId == value.InvoiceDeliveryTermsId).FirstOrDefault<InvoiceDeliveryTermsDetails>();
                if (existingInvoicePT == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingInvoicePT.InvoiceDeliveryTermsName = value.InvoiceDeliveryTermsName;
                existingInvoicePT.InvoiceDeliveryTermsDesc = value.InvoiceDeliveryTermsDesc;
                _context.InvoiceDeliveryTermsDetails.Update(existingInvoicePT);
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
                var existingInvoicePT = _context.InvoiceDeliveryTermsDetails.Where(x => x.InvoiceDeliveryTermsId == id).FirstOrDefault<InvoiceDeliveryTermsDetails>();
                if (existingInvoicePT != null)
                {
                    _context.InvoiceDeliveryTermsDetails.Remove(existingInvoicePT);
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

        [Route("GetInvoiceDeliveryTermsForList")]
        public IActionResult GetInvoiceDeliveryTermsForList()
        {
            try
            {
                object InvoiceDeliveryTerms;
                InvoiceDeliveryTerms = _context.InvoiceDeliveryTermsDetails
                                    .OrderBy(c => c.InvoiceDeliveryTermsName)
                                    .Select(x => new { Id = x.InvoiceDeliveryTermsId, Value = x.InvoiceDeliveryTermsName }).ToList();
                return Ok(InvoiceDeliveryTerms);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
