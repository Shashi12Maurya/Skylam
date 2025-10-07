using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.ProductBrand
{
    [Route("api/[controller]")]
    public class ProductBrandForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductBrandForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] BrandDetails value)
        {
            try
            {
                _context.BrandDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductBrand")]
        public IActionResult UpdateProductBrand([FromBody] BrandDetails value)
        {
            try
            {
                var existingBrand = _context.BrandDetails.Where(x => x.BrandId == value.BrandId).FirstOrDefault<BrandDetails>();
                if (existingBrand == null)
                {
                    return Ok("Not Found");
                }
                existingBrand.BrandName = value.BrandName;
                existingBrand.BrandDesc = value.BrandDesc;
                existingBrand.BuyerId = value.BuyerId;
                _context.BrandDetails.Update(existingBrand);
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
