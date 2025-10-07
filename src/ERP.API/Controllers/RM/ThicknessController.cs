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
    public class ThicknessController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        private readonly ThicknessWebhookService _webhookService;
        public ThicknessController(IMemoryCache memoryCache, DBContext context, ThicknessWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        [HttpGet]
        public IQueryable<ThicknessDetails> Get()
        {
            return _context.ThicknessDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ThicknessDetails.Where(x => x.Thid == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetThicknessList")]
        public IActionResult GetThicknessList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ThicknessDetails.OrderByDescending(x => x.Thid));
                else
                    return Ok(_context.ThicknessDetails
                        .Where(x => x.Thname.Contains(search))
                        .OrderByDescending(x => x.Thid));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewThicknessId")]
        public IActionResult GetNewThicknessId()
        {
            try
            {
                long id = 0;
                var lastThickness = _context.ThicknessDetails.OrderBy(x => x.Thid).LastOrDefault();
                id = (lastThickness == null ? 0 : lastThickness.Thid) + 1;
                return Ok(id);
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
                var existingThickness = _context.ThicknessDetails.Where(x => x.Thname == value).FirstOrDefault<ThicknessDetails>();
                if (existingThickness != null)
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
        //public IActionResult Post([FromBody] ThicknessDetails value)
        public async Task<IActionResult> Post([FromBody] ThicknessDetails value)
        {
            try
            {
                _context.ThicknessDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendThicknessToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        //public IActionResult Put([FromBody] ThicknessDetails value)
        public async Task<IActionResult> Put([FromBody] ThicknessDetails value)

        {
            try
            {
                var existingThickness = _context.ThicknessDetails.Find(value.Thid);
                if (existingThickness == null)
                {
                    return Ok("Not Found");
                }
                existingThickness.Thname = value.Thname;
                existingThickness.Thdesc = value.Thdesc;
                existingThickness.ThicknessDisplayLevel = value.ThicknessDisplayLevel;
                _context.ThicknessDetails.Update(existingThickness);
                _context.SaveChanges();
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateThicknessToAllFactoriesAsync(existingThickness);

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
                var existingThickness = _context.ThicknessDetails.Find(id);
                if (existingThickness != null)
                {
                    _context.ThicknessDetails.Remove(existingThickness);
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
        [Route("GetListThickness")]
        public IActionResult GetListThickness()
        {
            try
            {
                var thicknessDetails = _context.ThicknessDetails
                                            .OrderBy(c => c.Thname)
                                            .Select(x => new { Id = x.Thid, Value = x.Thname });
                return Ok(thicknessDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductThicknessList/{productid}")]
        public IActionResult GetProductThicknessList(long productid)
        {
            try
            {
                var thicknessid = _context.ProductDetails.Where(x => x.FitemId == productid).Select(x => x.ThicknessId).ToList();
                var thicknessDetails = _context.ThicknessDetails.Where(x=> thicknessid.Contains(x.Thid))
                                            .OrderBy(c => c.Thname)
                                            .Select(x => new { Id = x.Thid, Value = x.Thname });
                return Ok(thicknessDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


    }
}
