    using System.Linq;
    using Microsoft.AspNetCore.Mvc;
    using ERP.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Caching.Memory;
    using System;
    using ERP.Domain.Entities;
using System.Threading.Tasks;

namespace ERP.Api   
{
    [Route("api/[controller]")]
    public class ProductHSNController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly ProductHSNWebhookService _webhookService;
        public ProductHSNController(IMemoryCache memoryCache, DBContext context, ProductHSNWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;

        }

        [HttpGet]
        public IQueryable<ViewProductHSNDetails> Get()
        {
            return _context.ViewProductHSNDetails.AsQueryable(); 
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ViewProductHSNDetails.Where(x => x.ProductHSNId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetProductTaxList")]
        public IActionResult GetProductTaxList()
        {
            try
            {
                object tax;
                tax = _context.ProductTaxDetails
                                        .OrderBy(c => c.ProductTaxFullName)
                                        .Select(x => new { Id = x.ProductTaxId, Value = x.ProductTaxFullName }).ToList();
                return Ok(tax);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("ProductHSNList")]
        public IActionResult ProductHSNList()
        {
            try
            {
                object tax;
                tax = _context.ProductHSNDetails
                                        .OrderBy(c => c.ProductHSNCode)
                                        .Select(x => new { Id = x.ProductHSNId, Value = x.ProductHSNCode }).ToList();
                return Ok(tax);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetProductHSNList")]
        public IActionResult GetProductHSNList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewProductHSNDetails.OrderByDescending(x => x.ProductHSNId));
                else
                    return Ok(_context.ViewProductHSNDetails
                        .Where(x => x.ProductTaxName.Contains(search) || x.ProductTaxFullName.Contains(search) || x.ProductHSNCode.Contains(search) || x.Remark.Contains(search))
                        .OrderByDescending(x => x.ProductHSNId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewProductHSNId")]
        public IActionResult GetNewProductHSNId()
        {
            try
            {
                long HSNMapId = 0;
                var lastHSNMap = _context.ProductHSNDetails.OrderBy(x => x.ProductHSNId).LastOrDefault();
                HSNMapId = (lastHSNMap == null ? 0 : lastHSNMap.ProductHSNId) + 1;
                return Ok(HSNMapId);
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
                var existingHSN = _context.ProductHSNDetails.Where(x => x.ProductHSNCode == value).FirstOrDefault<ProductHSNDetails>();
                if (existingHSN != null)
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

        [HttpPost]
        //public IActionResult Post([FromBody] ProductHSNDetails value)
        public async Task<IActionResult> Post([FromBody] ProductHSNDetails value)
        {
            try
            {
                _context.ProductHSNDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                //return Ok("Record Save");
                var result = await _webhookService.SendProductHSNToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        //public IActionResult Put([FromBody] ProductHSNDetails value)
        public async Task<IActionResult> Put([FromBody] ProductHSNDetails value)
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
                existingHSN.Remark  = value.Remark;
                _context.ProductHSNDetails.Update(existingHSN);
                _context.SaveChanges();
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateProductHSNToAllFactoriesAsync(existingHSN);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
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
                var existingHSN = _context.ProductHSNDetails.Where(x => x.ProductHSNId == id).FirstOrDefault<ProductHSNDetails>();
                if (existingHSN != null)
                {
                    _context.ProductHSNDetails.Remove(existingHSN);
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

        
    }
}
