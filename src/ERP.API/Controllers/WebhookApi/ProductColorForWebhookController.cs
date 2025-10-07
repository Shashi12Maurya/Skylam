using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.ProductColor
{
    [Route("api/[controller]")]
    public class ProductColorForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductColorForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductColorDetails value)
        {
            try
            {
                _context.ProductColorDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductColor")]
        public IActionResult UpdateProductColor([FromBody] ProductColorDetails value)
        {
            try
            {
                var existingColor = _context.ProductColorDetails.Find(value.ProductColorID);
                if (existingColor == null)
                {
                    return Ok("Not Found");
                }
                existingColor.ProductColorName = value.ProductColorName;
                existingColor.Description = value.Description;
                existingColor.Online_Transfer = 0;
                _context.ProductColorDetails.Update(existingColor);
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
