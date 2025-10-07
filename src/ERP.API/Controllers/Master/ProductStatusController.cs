using ERP.API;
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
    public class ProductStatusController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly ProductStatusWebhookService _webhookService;
        public ProductStatusController(IMemoryCache memoryCache, DBContext context, ProductStatusWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ProductStatus> Get()
        {
            return _context.ProductStatus.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ProductStatus.Where(x => x.ProductStatusId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductStatusList")]
        public IActionResult GetProductStatusList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ProductStatus.OrderByDescending(x => x.ProductStatusId));
                else
                    return Ok(_context.ProductStatus
                        .Where(x => x.ProductStatusName.Contains(search) || x.Remark.Contains(search))
                        .OrderByDescending(x => x.ProductStatusId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        public int GetNewProductStatusId()
        {

            int ProductStatusId = 0;
            var last = _context.ProductStatus.OrderBy(x => x.ProductStatusId).LastOrDefault();
            ProductStatusId = (last == null ? 0 : last.ProductStatusId) + 1;
            return ProductStatusId;

        }
        [HttpPost]
        //public IActionResult Post([FromBody] ProductStatus value)
        public async Task<IActionResult> Post([FromBody] ProductStatus value)
        {
            try
            {
                
                int ProductStatusId = GetNewProductStatusId();
                value.ProductStatusId = ProductStatusId;
                _context.ProductStatus.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendProductStatusToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        //public IActionResult Put([FromBody] ProductStatus value)
        public async Task<IActionResult> Put([FromBody] ProductStatus value)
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
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateProductStatusToAllFactoriesAsync(existing);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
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
                var existing = _context.ProductStatus.Where(x => x.ProductStatusId == id).FirstOrDefault<ProductStatus>();
                if (existing != null)
                {
                    _context.ProductStatus.Remove(existing);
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
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existing = _context.ProductStatus.Where(x => x.ProductStatusName == value).FirstOrDefault<ProductStatus>();
                if (existing != null)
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

        [HttpGet]
        [Route("GetListProductStatus")]
        public IActionResult GetListProductStatus()
        {
            try
            {
                object deptts;
                deptts = _context.ProductStatus
                                .OrderBy(x => x.ProductStatusName)
                                .Select(x => new { Id = x.ProductStatusId, Value = x.ProductStatusName })
                                .ToList();
                return Ok(deptts);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
