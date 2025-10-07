using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class BrandController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly ProductBrandWebhookService _webhookService;

        public BrandController(IMemoryCache memoryCache, DBContext context, ProductBrandWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<BrandDetails> Get()
        {
            return _context.BrandDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.BrandDetails.Where(x => x.BrandId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerList")]
        public IActionResult GetBuyerList()
        {
            try
            {
                object Buyers;
                Buyers = _context.BuyerDetails
                                        .OrderBy(c => c.BuyerCode)
                                        .Select(x => new { Id = x.BuyerId, Value = x.BuyerCode }).ToList();
                return Ok(Buyers);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBrandList")]
        public IActionResult GetBrandList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewBrandDetails.OrderByDescending(x => x.BrandId));
                else
                    return Ok(_context.ViewBrandDetails
                        .Where(x => x.BrandName.Contains(search))
                        .OrderByDescending(x => x.BrandId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBrandId")]
        public IActionResult GetNewBrandId()
        {
            try
            {
                long BrandId = 0;
                var lastBrand = _context.BrandDetails.OrderBy(x => x.BrandId).LastOrDefault();
                BrandId = (lastBrand == null ? 0 : lastBrand.BrandId) + 1;
                return Ok(BrandId);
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
                var existingState = _context.BrandDetails.Where(x => x.BrandName == value).FirstOrDefault<BrandDetails>();
                if (existingState != null)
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
        //public IActionResult Post([FromBody] BrandDetails value)
        public async Task<IActionResult> Post([FromBody] BrandDetails value)
        {
            try
            {
                _context.BrandDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendProductBrandToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        //public IActionResult Put([FromBody] BrandDetails value)
        public async Task<IActionResult> Put([FromBody] BrandDetails value)
        {
            try
            {
                var existingBrand = _context.BrandDetails.Where(x => x.BrandId == value.BrandId).FirstOrDefault<BrandDetails>();
                if (existingBrand == null)
                {
                    return Ok("Not Found");
                }
                existingBrand.BrandName = value.BrandName;
                existingBrand.BrandDesc = value.BrandDesc;
                existingBrand.BuyerId = value.BuyerId;
                _context.BrandDetails.Update(existingBrand);
                _context.SaveChanges();
                var result = await _webhookService.UpdateProductBrandToAllFactoriesAsync(existingBrand);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
                //return Ok("Record Updated");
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
                var existingBrand = _context.BrandDetails.Where(x => x.BrandId == id).FirstOrDefault<BrandDetails>();
                if (existingBrand != null)
                {
                    _context.BrandDetails.Remove(existingBrand);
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

        [HttpGet]
        [Route("GetBrand")]
        public IActionResult GetBrand()
        {
            try
            {
                object brand;
                brand = _context.BrandDetails
                                        .OrderBy(c => c.BrandName)
                                        .Select(x => new { Id = x.BrandId, Value = x.BrandName }).ToList();
                return Ok(brand);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
