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
    public class BuyerCityController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly BuyerCityWebhookService _webhookService;
        public BuyerCityController(IMemoryCache memoryCache, DBContext context, BuyerCityWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ViewBuyerCityDetails> Get()
        {
            return _context.ViewBuyerCityDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ViewBuyerCityDetails.Where(x => x.BuyerCityId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerCountryList")]
        public IActionResult GetBuyerCountryList()
        {
            try
            {
                object countries;
                countries = _context.BuyerCountryDetails
                                        .OrderBy(c => c.BuyerCountryName)
                                        .Select(x => new { Id = x.BuyerCountryId, Value = x.BuyerCountryName }).ToList();
                return Ok(countries);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerStateList/{CountryId}")]
        public IActionResult GetBuyerStateList(int Countryid)
        {
            try
            {
                object states;
                states = _context.BuyerStateDetails
                                        .Where(x => x.BuyerCountryId == Countryid)
                                        .OrderBy(c => c.BuyerStateName)
                                        .Select(x => new { Id = x.BuyerStateId, Value = x.BuyerStateName }).ToList();
                return Ok(states);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerCityList")]
        public IActionResult GetBuyerCityList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewBuyerCityDetails.OrderByDescending(x => x.BuyerCityId));
                else
                    return Ok(_context.ViewBuyerCityDetails
                        .Where(x => x.BuyerCountryName.Contains(search) || x.BuyerStateName.Contains(search) || x.BuyerCityName.Contains(search))
                        .OrderByDescending(x => x.BuyerCityId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBuyerCityId")]
        public IActionResult GetNewBuyerCityId()
        {
            try
            {
                long CityId = 0;
                var lastCity = _context.BuyerCityDetails.OrderBy(x => x.BuyerCityId).LastOrDefault();
                CityId = (lastCity == null ? 0 : lastCity.BuyerCityId) + 1;
                return Ok(CityId);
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
                var existingCity = _context.BuyerCityDetails.Where(x => x.BuyerCityName == value).FirstOrDefault<BuyerCityDetails>();
                if (existingCity != null)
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
        //public IActionResult Post([FromBody] BuyerCityDetails value)
        //{
        //    try
        //    {
        //        _context.BuyerCityDetails.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] BuyerCityDetails value)
        {
            try
            {
                _context.BuyerCityDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendBuyerCityToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        //public IActionResult Put([FromBody] BuyerCityDetails value)
        public async Task<IActionResult> Put([FromBody] BuyerCityDetails value)
        {
            try
            {
                var existingCity = _context.BuyerCityDetails.Where(x => x.BuyerCityId == value.BuyerCityId).FirstOrDefault<BuyerCityDetails>();
                if (existingCity == null)
                {
                    return Ok("Not Found");
                }
                existingCity.BuyerCityName = value.BuyerCityName;
                existingCity.BuyerStateId = value.BuyerStateId;
                _context.BuyerCityDetails.Update(existingCity);
                _context.SaveChanges();
                //return Ok("Record Updated");
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateBuyerCityToAllFactoriesAsync(existingCity);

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
                var existingCity = _context.BuyerCityDetails.Where(x => x.BuyerCityId == id).FirstOrDefault<BuyerCityDetails>();
                if (existingCity != null)
                {
                    _context.BuyerCityDetails.Remove(existingCity);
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
        [Route("GetListBuyerCity/{stateid}")]
        public IActionResult GetListBuyerCity(int stateid)
        {
            try
            {
                object cities;
                cities = _context.BuyerCityDetails
                                    .Where(x => x.BuyerStateId == stateid)
                                    .OrderBy(c => c.BuyerCityName)
                                    .Select(x => new { Id = x.BuyerCityId, Value = x.BuyerCityName }).ToList();
                return Ok(cities);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
