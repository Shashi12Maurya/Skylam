using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.ProductSubCategory
{
    [Route("api/[controller]")]
    public class ProductSubCategoryForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductSubCategoryForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductSubCategoryDetails value)
        {
            try
            {
                _context.ProductSubCategoryDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductSubCategory")]
        public IActionResult UpdateProductSubCategory([FromBody] ProductSubCategoryDetails value)
        {
            try
            {
                var existingProSubCategory = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == value.ProductSubCategoryID).FirstOrDefault<ProductSubCategoryDetails>();
                if (existingProSubCategory == null)
                    return Ok("Not Found");

                existingProSubCategory.ProductSubCategoryName = value.ProductSubCategoryName;
                existingProSubCategory.Description = value.Description;
                existingProSubCategory.ProductCategoryID = value.ProductCategoryID;
                existingProSubCategory.ProductShortCode = value.ProductShortCode;
                existingProSubCategory.ProductStartWith = value.ProductStartWith;
                existingProSubCategory.Belongto = value.Belongto;
                existingProSubCategory.CatLevel = value.CatLevel;
                existingProSubCategory.Online_Transfer = value.Online_Transfer;
                existingProSubCategory.SubCatImagePath = value.SubCatImagePath;
                existingProSubCategory.DispatchWithQR = value.DispatchWithQR;
                existingProSubCategory.QRPrefix = value.QRPrefix;
                _context.ProductSubCategoryDetails.Update(existingProSubCategory);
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
