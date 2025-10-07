using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.ProductHSN
{
    [Route("api/[controller]")]
    public class ProductHSNForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductHSNForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductHSNDetails value)
        {
            try
            {
                _context.ProductHSNDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductHSN")]
        public IActionResult UpdateProductHSN([FromBody] ProductHSNDetails value)
        {
            try
            {
                var existingHSN = _context.ProductHSNDetails.Where(x => x.ProductHSNId == value.ProductHSNId).FirstOrDefault<ProductHSNDetails>();
                if (existingHSN == null)
                {
                    return Ok("Not Found");
                }
                existingHSN.ProductTaxId = value.ProductTaxId;
                existingHSN.ProductHSNCode = value.ProductHSNCode;
                existingHSN.Remark = value.Remark;
                _context.ProductHSNDetails.Update(existingHSN);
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
