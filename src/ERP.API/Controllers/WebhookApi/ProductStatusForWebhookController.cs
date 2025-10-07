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
    public class ProductStatusForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductStatusForWebhookController( DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductStatus value)
        {
            try
            {
                _context.ProductStatus.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductStatus")]
        public IActionResult UpdateProductStatus([FromBody] ProductStatus value)
        {
            try
            {
                var existing = _context.ProductStatus.Where(x => x.ProductStatusId == value.ProductStatusId).FirstOrDefault<ProductStatus>();
                if (existing == null)
                {
                    return Ok("Not Found");
                }
                existing.ProductStatusName = value.ProductStatusName;

                existing.Remark = value.Remark;
                _context.ProductStatus.Update(existing);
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
