using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using System.Collections.Generic;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class EInvoiceController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public EInvoiceController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [Route("GetInvoiceForGSTZEN/{id}")]
        public IActionResult GetInvoiceForGSTZEN(long id)
        {
            List<ViewForEInvoicePost> record = new List<ViewForEInvoicePost>();
            try
            {
                record = _context.ViewForEInvoicePost.Where(x => x.InvoiceId == id).OrderBy(x => x.SlNo).ToList();
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return Ok(record);
        }

        [HttpPost]
        public IActionResult Post([FromBody]GSTZENResponse obj)
        {
            string result = "Not Save";
            try
            {
                _context.GSTZENResponse.Add(obj);
                _context.SaveChanges();

                INV_DomesticInvoiceMaster _oInvoiceMaster = new INV_DomesticInvoiceMaster();
                _oInvoiceMaster = _context.INV_DomesticInvoiceMaster.Where(x=> x.DomesticInvoiceID == obj.invoiceid).FirstOrDefault();
                _oInvoiceMaster.EInvoiceStatus = 1;
                _context.SaveChanges();

                result = "Record Save";
            }
            catch (Exception ex)
            {
                result = ex.InnerException.Message;
                Console.Write(ex.Message);
            }
            return Ok(result);
        }

    }
}
