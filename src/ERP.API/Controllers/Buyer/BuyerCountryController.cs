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
    public class BuyerCountryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly BuyerCountryWebhookService _webhookService;
        public BuyerCountryController(IMemoryCache memoryCache, DBContext context, BuyerCountryWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<BuyerCountryDetails> Get()
        {
            return _context.BuyerCountryDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.BuyerCountryDetails.Where(x => x.BuyerCountryId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerCountryList")]
        public IActionResult GetBuyerCountryList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.BuyerCountryDetails.OrderByDescending(x => x.BuyerCountryId));
                else
                    return Ok(_context.BuyerCountryDetails
                        .Where(x => x.BuyerCountryName.Contains(search))
                        .OrderByDescending(x => x.BuyerCountryId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBuyerCountryId")]
        public IActionResult GetNewBuyerCountryId()
        {
            try
            {
                long BuyerCountryId = 0;
                var lastCountry = _context.BuyerCountryDetails.OrderBy(x => x.BuyerCountryId).LastOrDefault();
                BuyerCountryId = (lastCountry == null ? 0 : lastCountry.BuyerCountryId) + 1;
                return Ok(BuyerCountryId);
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
                var existingCountry = _context.BuyerCountryDetails.Where(x => x.BuyerCountryName == value).FirstOrDefault<BuyerCountryDetails>();
                if (existingCountry != null)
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
        //public IActionResult Post([FromBody] BuyerCountryDetails value)
        //{
        //    try
        //    {
        //        _context.BuyerCountryDetails.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        //public IActionResult Post([FromBody] ProductCategoryDetails value)
        public async Task<IActionResult> Post([FromBody] BuyerCountryDetails value)
        {
            try
            {
                _context.BuyerCountryDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendBuyerCountryToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        //public IActionResult Put([FromBody] BuyerCountryDetails value)
        public async Task<IActionResult> Put([FromBody] BuyerCountryDetails value)
        {
            try
            {
                var existingCountry = _context.BuyerCountryDetails.Where(x => x.BuyerCountryId == value.BuyerCountryId).FirstOrDefault<BuyerCountryDetails>();
                if (existingCountry == null)
                {
                    return Ok("Not Found");
                }
                existingCountry.BuyerCountryName = value.BuyerCountryName;
                _context.BuyerCountryDetails.Update(existingCountry);
                _context.SaveChanges();
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateBuyerCountryToAllFactoriesAsync(existingCountry);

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
                var existingCountry = _context.BuyerCountryDetails.Where(x => x.BuyerCountryId == id).FirstOrDefault<BuyerCountryDetails>();
                if (existingCountry != null)
                {
                    _context.BuyerCountryDetails.Remove(existingCountry);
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
