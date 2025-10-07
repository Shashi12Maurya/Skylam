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
    public class BuyerStateController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly BuyerStateWebhookService _webhookService;
        public BuyerStateController(IMemoryCache memoryCache, DBContext context, BuyerStateWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<BuyerStateDetails> Get()
        {
            return _context.BuyerStateDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.BuyerStateDetails.Where(x => x.BuyerStateId == id).FirstOrDefault());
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
        [Route("GetBuyerStateList")]
        public IActionResult GetBuyerStateList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewBuyerStateDetails.OrderByDescending(x => x.BuyerStateId));
                else
                    return Ok(_context.ViewBuyerStateDetails
                        .Where(x => x.BuyerCountryName.Contains(search) || x.BuyerStateName.Contains(search) || x.BuyerStateCode.Contains(search))
                        .OrderByDescending(x => x.BuyerStateId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBuyerStateId")]
        public IActionResult GetNewBuyerStateId()
        {
            try
            {
                long StateId = 0;
                var lastState = _context.BuyerStateDetails.OrderBy(x => x.BuyerStateId).LastOrDefault();
                StateId = (lastState == null ? 0 : lastState.BuyerStateId) + 1;
                return Ok(StateId);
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
                var existingState = _context.BuyerStateDetails.Where(x => x.BuyerStateName == value).FirstOrDefault<BuyerStateDetails>();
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

        //[HttpPost]
        //public IActionResult Post([FromBody] BuyerStateDetails value)
        //{
        //    try
        //    {
        //        _context.BuyerStateDetails.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] BuyerStateDetails value)
        {
            try
            {
                _context.BuyerStateDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendBuyerStateToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        //[HttpPut]
        //public IActionResult Put([FromBody] BuyerStateDetails value)
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] BuyerStateDetails value)
        {
            try
            {
                var existingState = _context.BuyerStateDetails.Where(x => x.BuyerStateId == value.BuyerStateId).FirstOrDefault<BuyerStateDetails>();
                if (existingState == null)
                {
                    return Ok("Not Found");
                }
                existingState.BuyerStateName = value.BuyerStateName;
                existingState.BuyerStateCode = value.BuyerStateCode;
                existingState.BuyerCountryId = value.BuyerCountryId;
                _context.BuyerStateDetails.Update(existingState);
                _context.SaveChanges();
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateBuyerStateToAllFactoriesAsync(existingState);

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
                var existingState = _context.BuyerStateDetails.Where(x => x.BuyerStateId == id).FirstOrDefault<BuyerStateDetails>();
                if (existingState != null)
                {
                    _context.BuyerStateDetails.Remove(existingState);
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
        [Route("GetListBuyerState")]
        public IActionResult GetListBuyerState()
        {
            try
            {
                object states;
                states = _context.BuyerStateDetails
                                        .OrderBy(c => c.BuyerStateName)
                                        .Select(x => new { Id = x.BuyerStateId, Value = x.BuyerStateName }).ToList();
                return Ok(states);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
