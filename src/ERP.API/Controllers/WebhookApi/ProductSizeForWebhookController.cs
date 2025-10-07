using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.ProductSize
{
    [Route("api/[controller]")]
    public class ProductSizeForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductSizeForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductSizeDetails value)
        {
            try
            {
                _context.ProductSizeDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductSize")]
        public IActionResult UpdateProductSize([FromBody] ProductSizeDetails value)
        {
            try
            {
                var existingProductSize = _context.ProductSizeDetails.Find(value.ProductSizeId);
                if (existingProductSize == null)
                {
                    return Ok("Not Found");
                }
                existingProductSize.ProductSizeName = value.ProductSizeName;
                existingProductSize.ProductSizeDesc = value.ProductSizeDesc;
                existingProductSize.Online_Transfer = value.Online_Transfer;
                _context.ProductSizeDetails.Update(existingProductSize);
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
