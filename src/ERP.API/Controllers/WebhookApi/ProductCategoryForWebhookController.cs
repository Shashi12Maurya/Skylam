using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.ProductCategory
{
    [Route("api/[controller]")]
    public class ProductCategoryForWebhookController : ControllerBase
    {
        DBContext _context;
        public ProductCategoryForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductCategoryDetails value)
        {
            try
            {
                _context.ProductCategoryDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateProductCategory")]
        public IActionResult UpdateProductCategory([FromBody] ProductCategoryDetails value)
        {
            try
            {
                var existingProductCategory = _context.ProductCategoryDetails.Find(value.ProductCategoryID);
                if (existingProductCategory == null)
                {
                    return Ok("Not Found");
                }
                existingProductCategory.ProductCategoryName = value.ProductCategoryName;
                existingProductCategory.ProductShortCode = value.ProductShortCode;
                existingProductCategory.ProductStartWith = value.ProductStartWith;
                existingProductCategory.Description = value.Description;
                existingProductCategory.BackgroundImagePath = value.BackgroundImagePath;
                existingProductCategory.CategoryImagePath = value.CategoryImagePath;
                existingProductCategory.PDFCatelogPath = value.PDFCatelogPath;
                existingProductCategory.Position = value.Position;
                existingProductCategory.PDFCatelogStatus = value.PDFCatelogStatus;
                existingProductCategory.Active = value.Active;
                existingProductCategory.ShowInMenu = value.ShowInMenu;
                existingProductCategory.Online_Transfer = value.Online_Transfer;
                existingProductCategory.IsPromotionalItem = value.IsPromotionalItem;
                _context.ProductCategoryDetails.Update(existingProductCategory);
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
