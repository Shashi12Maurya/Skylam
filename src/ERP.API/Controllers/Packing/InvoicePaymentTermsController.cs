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
    public class InvoicePaymentTermsController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public InvoicePaymentTermsController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<InvoicePaymentTermsDetails> InvoicePaymentTermsGet()
        {
            return _context.InvoicePaymentTermsDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult InvoicePaymentTermsGet(int id)
        {
            try
            {
                return Ok(_context.InvoicePaymentTermsDetails.Where(x => x.InvoicePaymentTermsId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetInvoicePaymentTermsList")]
        public IActionResult GetInvoicePaymentTermsList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.InvoicePaymentTermsDetails.OrderByDescending(x => x.InvoicePaymentTermsId));
                else
                    return Ok(_context.InvoicePaymentTermsDetails
                        .Where(x => x.InvoicePaymentTermsName.Contains(search))
                        .OrderByDescending(x => x.InvoicePaymentTermsId));

                //return Ok(_context.POPaymentTerms
                //    .Where(x => x.PT.Contains(search) || x.Usname.Contains(search))
                //    .OrderByDescending(x => x.Uid));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("GetNewPOPTId")]
        //public IActionResult GetNewInvoicePaymentTermsId()
        //{
        //    try
        //    {
        //        long PTId = 0;
        //        var lastPT = _context.InvoicePaymentTermsDetails.OrderBy(x => x.PTId).LastOrDefault();
        //        PTId = (lastPT == null ? 0 : lastPT.PTId) + 1;
        //        return Ok(PTId);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingPT = _context.InvoicePaymentTermsDetails.Where(x => x.InvoicePaymentTermsName == value).FirstOrDefault<InvoicePaymentTermsDetails>();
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
        public IActionResult Post([FromBody] InvoicePaymentTermsDetails value)
        {
            try
            {
                long InvoicePTId = 0;
                var lastInvoicePTId = _context.InvoicePaymentTermsDetails.OrderBy(x => x.InvoicePaymentTermsId).LastOrDefault();
                InvoicePTId = (lastInvoicePTId == null ? 0 : lastInvoicePTId.InvoicePaymentTermsId) + 1;
                value.InvoicePaymentTermsId = InvoicePTId;
                _context.InvoicePaymentTermsDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] InvoicePaymentTermsDetails value)
        {
            try
            {
                var existingInvoicePT = _context.InvoicePaymentTermsDetails.Where(x => x.InvoicePaymentTermsId == value.InvoicePaymentTermsId).FirstOrDefault<InvoicePaymentTermsDetails>();
                if (existingInvoicePT == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingInvoicePT.InvoicePaymentTermsName = value.InvoicePaymentTermsName;
                existingInvoicePT.InvoicePaymentTermsDesc = value.InvoicePaymentTermsDesc;
                _context.InvoicePaymentTermsDetails.Update(existingInvoicePT);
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
                var existingInvoicePT = _context.InvoicePaymentTermsDetails.Where(x => x.InvoicePaymentTermsId == id).FirstOrDefault<InvoicePaymentTermsDetails>();
                if (existingInvoicePT != null)
                {
                    _context.InvoicePaymentTermsDetails.Remove(existingInvoicePT);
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

        [Route("GetInvoicePaymentTermsForList")]
        public IActionResult GetInvoicePaymentTermsForList()
        {
            try
            {
                object InvoicePaymentTerms;
                InvoicePaymentTerms = _context.InvoicePaymentTermsDetails
                                    .OrderBy(c => c.InvoicePaymentTermsName)
                                    .Select(x => new { Id = x.InvoicePaymentTermsId, Value = x.InvoicePaymentTermsName }).ToList();
                return Ok(InvoicePaymentTerms);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
