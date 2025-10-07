using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using ERP.API;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductTaxController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly ProductTaxWebhookService _webhookService;
        public ProductTaxController(IMemoryCache memoryCache, DBContext context, ProductTaxWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ProductTaxDetails> Get()
        {
            return _context.ProductTaxDetails.AsQueryable();   
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ProductTaxDetails.Where(x => x.ProductTaxId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [Route("FillProductTax")]
        public IActionResult FillProductTax()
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

        [Route("GetProductTaxList")]
        public IActionResult GetProductTaxList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ProductTaxDetails.OrderByDescending(x => x.ProductTaxId));
                else
                    return Ok(_context.ProductTaxDetails
                        .Where(x => x.ProductTaxName.Contains(search) || x.ProductTaxFullName.Contains(search))
                        .OrderByDescending(x => x.ProductTaxId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewProductTaxId")]
        public IActionResult GetNewProductTaxId()
        {
            try
            {
                long TaxId = 0;
                var lastTax = _context.ProductTaxDetails.OrderBy(x => x.ProductTaxId).LastOrDefault();
                TaxId = (lastTax == null ? 0 : lastTax.ProductTaxId) + 1;
                return Ok(TaxId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetProductTaxRate/{id}")]
        public IActionResult GetProductTaxRate(int id)
        {
            try
            {
                double taxrate = 0;
                var Tax = _context.ProductTaxDetails.Where(x => x.ProductTaxId == id).OrderBy(x=>x.ProductTaxId).LastOrDefault();
                taxrate = (Tax == null ? 0 : Tax.ProductTaxPer);
                return Ok(taxrate);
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
                var existingTax = _context.ProductTaxDetails.Where(x => x.ProductTaxFullName == value).FirstOrDefault<ProductTaxDetails>();
                if (existingTax != null)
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

        //[HttpPost]
        //public IActionResult Post([FromBody] ProductTaxDetails value)
        //{
        //    try
        //    {
        //        _context.ProductTaxDetails.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProductTaxDetails value)
        {
            try
            {
                _context.ProductTaxDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendProductTaxToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        //public IActionResult Put([FromBody] ProductTaxDetails value)
        public async Task<IActionResult> Put([FromBody] ProductTaxDetails value)
        {
            try
            {
                var existingTax = _context.ProductTaxDetails.Where(x => x.ProductTaxId == value.ProductTaxId).FirstOrDefault<ProductTaxDetails>();
                if (existingTax == null)
                {
                    return Ok("Not Found");
                }
                existingTax.ProductTaxName = value.ProductTaxName;
                existingTax.ProductTaxFullName = value.ProductTaxFullName;
                existingTax.ProductTaxPer = value.ProductTaxPer;
                _context.ProductTaxDetails.Update(existingTax);
                _context.SaveChanges();
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateProductTaxToAllFactoriesAsync(existingTax);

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
                var existingTax = _context.ProductTaxDetails.Where(x => x.ProductTaxId == id).FirstOrDefault<ProductTaxDetails>();
                if (existingTax != null)
                {
                    _context.ProductTaxDetails.Remove(existingTax);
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
