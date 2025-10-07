using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductColorController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        private readonly ProductColorWebhookService _webhookService;
        public ProductColorController(IMemoryCache memoryCache, DBContext context, ProductColorWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;

        }

        public IQueryable<ProductColorDetails> Get()
        {
            return _context.ProductColorDetails.AsQueryable().OrderBy(x => x.ProductColorName);
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ProductColorDetails.Where(x => x.ProductColorID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetProductColorList")]
        public IActionResult GetProductColorList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                {
                    return Ok(_context.ProductColorDetails.OrderBy(x => x.ProductColorName));
                }
                else
                {
                    return Ok(_context.ProductColorDetails
                        .Where(x => x.ProductColorName.Contains(search))
                        .OrderBy(x => x.ProductColorName));
                }
                    
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewProductColorId")]
        public IActionResult GetNewProductColorId()
        {
            try
            {
                long colorid = 0;
                var lastcolor = _context.ProductColorDetails.OrderBy(x => x.ProductColorID).LastOrDefault();
                colorid = (lastcolor == null ? 0 : lastcolor.ProductColorID) + 1;
                return Ok(colorid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        //public IActionResult Post([FromBody] ProductColorDetails value)
        public async Task<IActionResult> Post([FromBody] ProductColorDetails value)
        {
            try
            {
                _context.ProductColorDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendProductColorToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        //public IActionResult Put([FromBody] ProductColorDetails value)
        public async Task<IActionResult> Put([FromBody] ProductColorDetails value)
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
                //return Ok("Record Updated");
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateProductColorToAllFactoriesAsync(existingColor);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
                //return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingColor = _context.ProductColorDetails.Where(x => x.ProductColorID == id).FirstOrDefault<ProductColorDetails>();
                if (existingColor != null)
                {
                    _context.ProductColorDetails.Remove(existingColor);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingColor = _context.ProductColorDetails.Where(x => x.ProductColorName == value).FirstOrDefault<ProductColorDetails>();
                if (existingColor != null)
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

        [Route("ProductColorList")]
        public IActionResult ColorList()
        {
            try
            {
                object Color;
                Color = _context.ProductColorDetails
                                    .OrderBy(c => c.ProductColorName)
                                    .Select(x => new { Id = x.ProductColorID, Value = x.ProductColorName }).ToList();
                return Ok(Color);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

      
    }
}
