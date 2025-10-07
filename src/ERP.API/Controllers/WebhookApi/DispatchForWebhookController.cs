using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.Dispatch
{
    [Route("api/[controller]")]
    public class DispatchForWebhookController : ControllerBase
    {
        DBContext _context;
        public DispatchForWebhookController( DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("DispatchMaster")]
        public IActionResult Post([FromBody] DispatchMaster value)
        {
            try
            {
                var existingOrder = _context.DispatchMaster.Include(o => o.DispatchChild).FirstOrDefault(o => o.DispatchMasterId == value.DispatchMasterId);

                if (existingOrder != null)
                {
                    _context.DispatchChild.RemoveRange(existingOrder.DispatchChild);
                    _context.DispatchMaster.Remove(existingOrder);
                    _context.SaveChanges();
                }

                _context.DispatchMaster.Add(value);
                _context.SaveChanges();

                return Ok(new { StatusCode = "200", message = "Record Saved", orderid = value.DispatchMasterId });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


    }
}
