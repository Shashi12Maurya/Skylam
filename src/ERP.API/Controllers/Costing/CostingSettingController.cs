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
    public class CostingSettingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public CostingSettingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetCostingSettingDetails")]
        public IActionResult GetCostingSettingDetails()
        {
            try
            {
                return Ok(_context.CostingSettingDetails.FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] CostingSettingDetails value)
        {
            try
            {
                _context.CostingSettingDetails.Add(value);
                _context.SaveChanges();
                return Ok("Costing Setting Details Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] CostingSettingDetails value)
        {
            try
            {
                var existingcostingsetting = _context.CostingSettingDetails.Where(x => x.CostingSettingID == value.CostingSettingID).FirstOrDefault<CostingSettingDetails>();
                if (existingcostingsetting == null)
                {
                    return Ok("Not Found");
                }
                existingcostingsetting.SensitiveInformationStatus = value.SensitiveInformationStatus;
                existingcostingsetting.Users = value.Users;
                existingcostingsetting.UserId = value.UserId;
                existingcostingsetting.EntryDate = value.EntryDate;
                _context.CostingSettingDetails.Update(existingcostingsetting);
                _context.SaveChanges();
                return Ok("Costing Setting Details Updated.");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetCostingSenstiveInformationShowStatus/{userid}")]
        public IActionResult GetCostingSenstiveInformationShowStatus(int userid)
        {
            try
            {
                int status = 0;
                var existingcostingsetting = _context.CostingSettingDetails.FirstOrDefault<CostingSettingDetails>();
                string users = existingcostingsetting.Users;
                // Split users separated by a comma followed by space
                String[] userList = users.Split(',');
                foreach (var onrow in userList)
                {
                    if (onrow == userid.ToString())
                    {
                        status = 1;
                    }
                }
                return Ok(status);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
