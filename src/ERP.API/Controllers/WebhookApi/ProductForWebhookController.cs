using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class ProductForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductDetails value)
        {
            try
            {
                _context.ProductDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProduct")]
        public IActionResult UpdateProduct([FromBody] ProductDetails value)
        {
            try
            {
                var existingproduct = _context.ProductDetails.Where(x => x.FitemId == value.FitemId).SingleOrDefault();
                if (existingproduct != null)
                {
                    existingproduct.BrandId = value.BrandId;
                    existingproduct.BelongTo = value.BelongTo;                    
                    existingproduct.MasterBelongTo = value.MasterBelongTo;
                    existingproduct.ProductStatusId = value.ProductStatusId;
                    existingproduct.Code = value.Code;
                    existingproduct.Name = value.Name;
                    existingproduct.ItemWeight = value.ItemWeight;                   
                    existingproduct.Unit = value.Unit;
                    existingproduct.UnitId = value.UnitId;
                    existingproduct.ThicknessId = value.ThicknessId;                    
                    existingproduct.ItemCode = value.ItemCode;
                    existingproduct.ShortName = value.ShortName;
                    existingproduct.NumericItemCode = value.NumericItemCode;
                    existingproduct.RitemId = value.RitemId;
                    existingproduct.ProductPremiumTypeId = value.ProductPremiumTypeId;
                    existingproduct.HSNId = value.HSNId;
                    existingproduct.MRP = value.MRP;
                    existingproduct.Minlevel = value.Minlevel;
                    existingproduct.MaxLevel = value.MaxLevel;
                    existingproduct.FinishId = value.FinishId;
                    existingproduct.SizeId = value.SizeId;
                    existingproduct.Color = value.Color;
                    existingproduct.TissueOrBarrierId = value.TissueOrBarrierId;
                    existingproduct.RangeId = value.RangeId;
                    existingproduct.RCId = value.RCId;
                    existingproduct.PhotoPath = value.PhotoPath;
                    _context.ProductDetails.Update(existingproduct);
                    _context.SaveChanges();
                }
                var result = "Record Save";
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
