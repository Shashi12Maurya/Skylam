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
    public class AllowedIPController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public AllowedIPController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        public IQueryable<BankDetails> Get()
        {
            return _context.BankDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{AllowedIPId}")]
        public IActionResult Get(int AllowedIPId)
        {
            try
            {
                return Ok(_context.AllowedIPDetails.Where(x => x.AllowedIPId == AllowedIPId).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetAllowedIPList")]
        public IActionResult GetAllowedIPList()
        {
            try
            {
                return Ok(_context.AllowedIPDetails.OrderBy(x => x.AllowedIPId).ToList());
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
                var existingState = _context.AllowedIPDetails.Where(x => x.IP == value).FirstOrDefault<AllowedIPDetails>();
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

        [HttpGet]
        [Route("GetNewAllowedIPId")]
        public IActionResult GetNewAllowedIPId()
        {
            try
            {
                int BankId = 0;
                var lastBank = _context.AllowedIPDetails.OrderBy(x => x.AllowedIPId).LastOrDefault();
                BankId = (lastBank == null ? 0 : lastBank.AllowedIPId) + 1;
                return Ok(BankId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] AllowedIPDetails value)
        {
            try
            {
                _context.AllowedIPDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] AllowedIPDetails value)
        {
            try
            {
                var existingBank = _context.AllowedIPDetails.Where(x => x.AllowedIPId == value.AllowedIPId).FirstOrDefault<AllowedIPDetails>();
                if (existingBank == null)
                {
                    return Ok("Not Found");
                }
                existingBank.IP = value.IP;
                existingBank.IPProvider = value.IPProvider;
                existingBank.Remark = value.Remark;
                existingBank.SessionYear = value.SessionYear;
                existingBank.UserId = value.UserId;
                _context.AllowedIPDetails.Update(existingBank);
                _context.SaveChanges();
                return Ok("Record Updated");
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
                var existingBank = _context.AllowedIPDetails.Where(x => x.AllowedIPId == id).FirstOrDefault<AllowedIPDetails>();
                if (existingBank != null)
                {
                    _context.AllowedIPDetails.Remove(existingBank);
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
        [Route("GetBankNameList")]
        public IActionResult GetBankNameList()
        {
            try
            {
                object bank;
                bank = _context.BankDetails
                                        .OrderBy(c => c.BankName)
                                        .Select(x => new { Id = x.BankId, Value = x.BankName }).ToList();
                return Ok(bank);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
