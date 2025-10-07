using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API
{
    [Route("api/[controller]")]
    public class ProductSubCategoryController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        private readonly ProductSubCategoryWebhookService _webhookService;
        public ProductSubCategoryController(IMemoryCache memoryCache, DBContext context, ProductSubCategoryWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        [HttpGet]
        public IQueryable<ProductSubCategoryDetails> Get()
        {
            return _context.ProductSubCategoryDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductCategory")]
        public IActionResult ProductCategoryList()
        {
            try
            {
                object categories;
                categories = _context.ProductCategoryDetails
                                    .OrderBy(c => c.ProductCategoryName)
                                    .Select(x => new { Id = x.ProductCategoryID, Value = x.ProductCategoryName }).ToList();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductSubCategoryList")]
        public IActionResult GetProductSubCategoryList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewProduct.OrderByDescending(x => x.ProductSubCategoryID));
                else
                    return Ok(_context.ViewProduct
                        .Where(x => x.ProductCategoryName.Contains(search) || x.ProductSubCategoryName.Contains(search) || x.ProductShortCode.Contains(search))
                        .OrderByDescending(x => x.ProductSubCategoryID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductSubCategoryId")]
        public IActionResult GetNewProductSubCategoryId()
        {
            try
            {
                long SubCategoryID = 0;
                var lastSubCategory = _context.ProductSubCategoryDetails.OrderBy(x => x.ProductSubCategoryID).LastOrDefault();
                SubCategoryID = (lastSubCategory == null ? 0 : lastSubCategory.ProductSubCategoryID) + 1;
                return Ok(SubCategoryID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        //public IActionResult Post([FromBody] ProductSubCategoryDetails value)
        public async Task<IActionResult> Post([FromBody] ProductSubCategoryDetails value)
        {
            try
            {
                _context.ProductSubCategoryDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendProductSubCategoryToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        //public IActionResult Put([FromBody] ProductSubCategoryDetails value)
        public async Task<IActionResult> Put([FromBody] ProductSubCategoryDetails value)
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
                //add archi
                existingProSubCategory.DispatchWithQR = value.DispatchWithQR;
                existingProSubCategory.QRPrefix = value.QRPrefix;
                existingProSubCategory.CouponValue = value.CouponValue;
                _context.ProductSubCategoryDetails.Update(existingProSubCategory);
                _context.SaveChanges();
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateProductSubCategoryToAllFactoriesAsync(existingProSubCategory);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingProSubCategory = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryName == value).FirstOrDefault<ProductSubCategoryDetails>();
                if (existingProSubCategory != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingProduct = _context.ProductDetails.Where(x => x.BelongTo == id).FirstOrDefault<ProductDetails>();
                if (existingProduct == null)
                {
                    var existingProSubCategory = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == id).FirstOrDefault<ProductSubCategoryDetails>();
                    if (existingProSubCategory != null)
                    {
                        _context.ProductSubCategoryDetails.Remove(existingProSubCategory);
                        _context.SaveChanges();
                        return Ok("Record Deleted");
                    }
                    else
                    {
                        return Ok("Not Found");
                    }
                }
                else
                {
                    return Ok("Already Exits In Product");
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProSubCategoryList/{pcategoryId}")]
        public IActionResult GetProSubCategoryList(long pcategoryId)
        {
            try
            {
                object subcategories;
                subcategories = _context.ProductSubCategoryDetails
                                    .Where(x => x.ProductCategoryID == pcategoryId)
                                    .OrderBy(c => c.ProductShortCode)
                                    .Select(x => new { Id = x.ProductSubCategoryID, Value = x.ProductSubCategoryName }).ToList();
                return Ok(subcategories);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("MPost")]
        public IActionResult MPost([FromBody] ProductSubCategoryDetails value)
        {
            try
            {
                var obj1 = _context.MultiLevelSubCategory.Where(x => x.ID == value.Belongto).FirstOrDefault();
                if (obj1 == null)
                    return Ok("Not Found");
                if (obj1.Belongto == 0)
                {
                    value.ProductCategoryID = obj1.CategoryID;
                    value.CatLevel = obj1.CatLevel + 1;
                }
                else
                {
                    var obj = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == value.Belongto).FirstOrDefault();
                    if (obj == null)
                        return Ok("Not Found");
                    value.ProductCategoryID = obj.ProductCategoryID;
                    value.CatLevel = obj.CatLevel + 1;
                }

                _context.ProductSubCategoryDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("MPut")]
        public IActionResult MPut([FromBody] ProductSubCategoryDetails value)
        {
            try
            {
                var existingProSubCategory = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == value.ProductSubCategoryID).FirstOrDefault<ProductSubCategoryDetails>();
                if (existingProSubCategory == null)
                    return Ok("Not Found");

                var obj1 = _context.MultiLevelSubCategory.Where(x => x.ID == value.Belongto).FirstOrDefault();
                if (obj1 == null)
                    return Ok("Not Found");

                if (obj1.Belongto == 0)
                {
                    value.ProductCategoryID = obj1.CategoryID;
                    value.CatLevel = obj1.CatLevel + 1;
                }
                else
                {
                    var obj = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == value.Belongto).FirstOrDefault();
                    if (obj == null)
                        return Ok("Not Found");
                    value.ProductCategoryID = obj.ProductCategoryID;
                    value.CatLevel = obj.CatLevel + 1;
                }

                existingProSubCategory.ProductSubCategoryName = value.ProductSubCategoryName;
                existingProSubCategory.Description = value.Description;
                existingProSubCategory.ProductCategoryID = value.ProductCategoryID;
                existingProSubCategory.ProductShortCode = value.ProductShortCode;
                existingProSubCategory.ProductStartWith = value.ProductStartWith;
                existingProSubCategory.Belongto = value.Belongto;
                existingProSubCategory.CatLevel = value.CatLevel;
                existingProSubCategory.Online_Transfer = value.Online_Transfer;
                existingProSubCategory.SubCatImagePath = value.SubCatImagePath;
                _context.ProductSubCategoryDetails.Update(existingProSubCategory);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetAllProSubCategoryList")]
        public IActionResult GetAllProSubCategoryList()
        {
            try
            {
                object ProCategory;
                ProCategory = _context.ProductSubCategoryDetails
                                    .OrderBy(c => c.ProductSubCategoryName)
                                    .Select(x => new { Id = x.ProductSubCategoryID, Value = x.ProductSubCategoryName }).ToList();
                return Ok(ProCategory);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
