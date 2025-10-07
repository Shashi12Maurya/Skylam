using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class UserIPApiController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public UserIPApiController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }


        [HttpGet]
        [Route("GetUserListForIPSetting")]
        public IActionResult GetUserListForIPSetting()
        {
            try
            {
                object userList;
                userList = _context.ViewUserIPSettings.OrderBy(x => x.UserName).ToList();
                return Ok(userList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        [Route("UpdateIPRestriction")]
        public IActionResult UpdateIPRestriction([FromBody] TblUserIPSettings _oTblUserIPSettings)
        {
            try
            {
                if (_oTblUserIPSettings == null || _oTblUserIPSettings.UserId <= 0)
                {
                    return BadRequest(new { success = false, message = "Invalid request data." });
                }

                var userSetting = _context.TblUserIPSettings.FirstOrDefault(u => u.UserId == _oTblUserIPSettings.UserId);

                if (userSetting == null)
                {
                    _context.Add(_oTblUserIPSettings);
                    _context.SaveChanges();
                    return Ok(new { success = true, message = "IP restriction added successfully." });
                }
                else { 
                    userSetting.RequireIPValidation = _oTblUserIPSettings.RequireIPValidation;
                    _context.SaveChanges();
                }
                return Ok(new { success = true, message = "IP restriction updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while updating.", error = ex.Message });
            }
        }


    }
}
