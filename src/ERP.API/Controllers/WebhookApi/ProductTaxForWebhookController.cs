using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.Buyer
{
    [Route("api/[controller]")]
    public class ProductTaxForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductTaxForWebhookController( DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductTaxDetails value)
        {
            try
            {
                _context.ProductTaxDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Put([FromBody] ProductTaxDetails value)
        {
            try
            {
                var existingTax = _context.ProductTaxDetails.Where(x => x.ProductTaxId == value.ProductTaxId).FirstOrDefault<ProductTaxDetails>();
                if (existingTax == null)
                {
                    return Ok("Not Found");
                }
                existingTax.ProductTaxName = value.ProductTaxName;
                existingTax.ProductTaxFullName = value.ProductTaxFullName;
                existingTax.ProductTaxPer = value.ProductTaxPer;
                _context.ProductTaxDetails.Update(existingTax);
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
