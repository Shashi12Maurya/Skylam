using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.ProductUnit
{
    [Route("api/[controller]")]
    public class ProductUnitForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductUnitForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductUnitDetails value)
        {
            try
            {
                _context.ProductUnitDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductUnit")]
        public IActionResult UpdateProductUnit([FromBody] ProductUnitDetails value)
        {
            try
            {
                var existingUnit = _context.ProductUnitDetails.Where(x => x.ProductUID == value.ProductUID).FirstOrDefault();
                if (existingUnit == null)
                {
                    return Ok("Not Found");
                }
                existingUnit.ProductUSName = value.ProductUSName;
                existingUnit.ProductUName = value.ProductUName;
                existingUnit.ProductUDesc = value.ProductUDesc;
                _context.ProductUnitDetails.Update(existingUnit);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
