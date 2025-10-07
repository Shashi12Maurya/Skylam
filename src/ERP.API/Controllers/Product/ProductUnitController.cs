using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace ERP.API
{
    //[Authorize]
    //[ApiController]
    [Route("api/[controller]")]
    public class ProductUnitController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly ProductUnitWebhookService _webhookService;
        public ProductUnitController(IMemoryCache memoryCache, DBContext context, ProductUnitWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;

        }

        // GET api/values
        [HttpGet]
        public IQueryable<ProductUnitDetails> Get()
        {
            return _context.ProductUnitDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ProductUnitDetails.Where(x => x.ProductUID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }



        [Route("GetProductUnitList")]
        public IActionResult GetProductUnitList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ProductUnitDetails.OrderByDescending(x => x.ProductUID));
                else
                    return Ok(_context.ProductUnitDetails
                        .Where(x => x.ProductUName.Contains(search) || x.ProductUSName.Contains(search))
                        .OrderByDescending(x => x.ProductUID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewProductUnitId")]
        public IActionResult GetNewProductUnitId()
        {
            try
            {
                long UnitId = 0;
                var lastUnit = _context.ProductUnitDetails.OrderBy(x => x.ProductUID).LastOrDefault();
                UnitId = (lastUnit == null ? 0 : lastUnit.ProductUID) + 1;
                return Ok(UnitId);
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
                var existingThread = _context.ProductUnitDetails.Where(x => x.ProductUName == value).FirstOrDefault();
                if (existingThread != null)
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
        //public IActionResult Post([FromBody] ProductUnitDetails value)
        public async Task<IActionResult> Post([FromBody] ProductUnitDetails value)
        {
            try
            {
                _context.ProductUnitDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                //return Ok("Record Save");
                var result = await _webhookService.SendProductUnitToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //public IActionResult Put([FromBody] ProductUnitDetails value)
        public async Task<IActionResult> Put([FromBody] ProductUnitDetails value)
        {
            try
            {
                var existingUnit = _context.ProductUnitDetails.Where(x => x.ProductUID == value.ProductUID).FirstOrDefault();
                if (existingUnit == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingUnit.ProductUSName = value.ProductUSName;
                existingUnit.ProductUName = value.ProductUName;
                existingUnit.ProductUDesc = value.ProductUDesc;
                _context.ProductUnitDetails.Update(existingUnit);
                _context.SaveChanges();
                //return new NoContentResult();
                //return Ok("1");
                //return Ok("Record Updated");
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateProductUnitToAllFactoriesAsync(existingUnit);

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
                var existingUnit = _context.ProductUnitDetails.Where(x => x.ProductUID == id).FirstOrDefault();
                if (existingUnit != null)
                {
                    _context.ProductUnitDetails.Remove(existingUnit);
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

        
        [Route("ProductUnitList")]
        public IActionResult ProductUnitList()
        {
            try
            {
                object unit;
                unit = _context.ProductUnitDetails
                                    .OrderBy(c => c.ProductUName)
                                    .Select(x => new { Id = x.ProductUID, Value = x.ProductUName }).ToList();
                return Ok(unit);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
