using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class BuyerIfOtherThenConsigneeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public BuyerIfOtherThenConsigneeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<BuyerIfOtherThenConsigneeDetails> BuyerIfOtherThenConsigneeGet()
        {
            return _context.BuyerIfOtherThenConsigneeDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult BuyerIfOtherThenConsigneeGet(int id)
        {
            try
            {
                return Ok(_context.BuyerIfOtherThenConsigneeDetails.Where(x => x.BuyerIfOtherThenConsigneeId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetBuyerIfOtherThenConsigneeList")]
        public IActionResult GetBuyerIfOtherThenConsigneeList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.BuyerIfOtherThenConsigneeDetails.OrderByDescending(x => x.BuyerIfOtherThenConsigneeId));
                else
                    return Ok(_context.BuyerIfOtherThenConsigneeDetails
                        .Where(x => x.BuyerIfOtherThenConsigneeName.Contains(search))
                        .OrderByDescending(x => x.BuyerIfOtherThenConsigneeId));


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
                var existingPT = _context.BuyerIfOtherThenConsigneeDetails.Where(x => x.BuyerIfOtherThenConsigneeName == value).FirstOrDefault<BuyerIfOtherThenConsigneeDetails>();
                if (existingPT != null)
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
        public IActionResult Post([FromBody] BuyerIfOtherThenConsigneeDetails value)
        {
            try
            {
                long BuyerIfOtherThenConsigneeId = 0;
                var lastBuyerIfOtherThenConsigneeId = _context.BuyerIfOtherThenConsigneeDetails.OrderBy(x => x.BuyerIfOtherThenConsigneeId).LastOrDefault();
                BuyerIfOtherThenConsigneeId = (lastBuyerIfOtherThenConsigneeId == null ? 0 : lastBuyerIfOtherThenConsigneeId.BuyerIfOtherThenConsigneeId) + 1;
                value.BuyerIfOtherThenConsigneeId = BuyerIfOtherThenConsigneeId;
                _context.BuyerIfOtherThenConsigneeDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] BuyerIfOtherThenConsigneeDetails value)
        {
            try
            {
                var existingBuyerIfOtherThenConsignee = _context.BuyerIfOtherThenConsigneeDetails.Where(x => x.BuyerIfOtherThenConsigneeId == value.BuyerIfOtherThenConsigneeId).FirstOrDefault<BuyerIfOtherThenConsigneeDetails>();
                if (existingBuyerIfOtherThenConsignee == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingBuyerIfOtherThenConsignee.BuyerIfOtherThenConsigneeName = value.BuyerIfOtherThenConsigneeName;
                existingBuyerIfOtherThenConsignee.BuyerIfOtherThenConsigneeAddress = value.BuyerIfOtherThenConsigneeAddress;
                _context.BuyerIfOtherThenConsigneeDetails.Update(existingBuyerIfOtherThenConsignee);
                _context.SaveChanges();
                //return new NoContentResult();
                //return Ok("1");
                return Ok("Record Updated");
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
                var existingBuyerIfOtherThenConsignee = _context.BuyerIfOtherThenConsigneeDetails.Where(x => x.BuyerIfOtherThenConsigneeId == id).FirstOrDefault<BuyerIfOtherThenConsigneeDetails>();
                if (existingBuyerIfOtherThenConsignee != null)
                {
                    _context.BuyerIfOtherThenConsigneeDetails.Remove(existingBuyerIfOtherThenConsignee);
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

        [Route("GetListBuyerIfOtherThenConsignee")]
        public IActionResult GetListBuyerIfOtherThenConsignee()
        {
            try
            {
                object BuyerIfOtherThenConsignee;
                BuyerIfOtherThenConsignee = _context.BuyerIfOtherThenConsigneeDetails
                                    .OrderBy(c => c.BuyerIfOtherThenConsigneeId)
                                    .Select(x => new { Id = x.BuyerIfOtherThenConsigneeId, Value = x.BuyerIfOtherThenConsigneeName }).ToList();
                return Ok(BuyerIfOtherThenConsignee);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
