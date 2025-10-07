using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class UserRightController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public UserRightController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetmenuList/{id}")]
        public IActionResult GetmenuList(int id)
        {
            try
            {
                var Existingmodel = _context.MenuDetails
                .Where(x => x.MenuCategoryID == id).OrderBy(x => x.MenuName).ToList();
                return Ok(Existingmodel);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetUserList")]
        public IActionResult GetUserList()
        {
            try
            {
                object record;
                record = _context.UserDetails
                                        .OrderBy(c => c.LoginName)
                                        .Select(x => new { Id = x.UserId, Value = x.LoginName }).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMenuCatList")]
        public IActionResult GetMenuCatList()
        {
            try
            {
                object record;
                record = _context.MenuCategoryDetails
                                        .Where(x => x.MenuCategoryName != "Tools")
                                        .OrderBy(x => x.MenuCategoryID)
                                        .Select(x => new { Id = x.MenuCategoryID, Value = x.MenuCategoryName }).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("SearchMenuList/{id}")]
        public ActionResult SearchMenuList(int id)
        {
            object record;
            record = _context.MenuDetails.Where(x => x.MenuCategoryID == id).OrderBy(x => x.MenuName).ToList();
            return Ok(record);
        }

        [HttpGet]
        [Route("GetNewId")]
        public IActionResult GetNewId()
        {
            try
            {
                long id = 0;
                var record = _context.UserRights.OrderBy(x => x.UserRightsId).LastOrDefault();
                id = (record == null ? 0 : record.UserRightsId) + 1;
                return Ok(id);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult PostUserMenu([FromBody] List<UserRights> value)
        {
            try
            {


                foreach (var recordM in value.ToList())
                {
                    var record = _context.UserRights.Where(x => x.UserId == recordM.UserId && x.MenuId == recordM.MenuId).FirstOrDefault();
                    if (record != null)
                    {
                        _context.UserRights.Remove(record);
                    }
                }
                _context.UserRights.AddRange(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("RemoveMenu")]
        public IActionResult RemoveMenu([FromBody] List<UserRights> value)
        {
            try
            {
                foreach (var recordM in value.ToList())
                {
                    var record = _context.UserRights.Where(x => x.UserId == recordM.UserId && x.MenuId == recordM.MenuId).FirstOrDefault();
                    if (record != null)
                    {
                        _context.UserRights.Remove(record);
                        _context.SaveChanges();
                    }

                }
                return Ok("Removed Assigned Menu");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //Priti
        [HttpGet]
        [Route("GetViewMenuList/{id}")]
        public IQueryable<ViewUserRights> GetViewMenuList(int id)
        {
            return _context.ViewUserRights.Where(x => x.UserId == id).OrderBy(x => x.MenuCategoryID).ThenBy(x => x.MenuName).AsQueryable();
        }

        [HttpGet]
        [Route("GetCatList/{id}")]
        public IActionResult GetCatList(int id)
        {
            try
            {
                object record;
                record = _context.ViewUserRights.Where(x => x.UserId == id)
                                        .OrderBy(x => x.MenuCategoryID)
                                        .Select(x => new { Id = x.MenuCategoryID, Value = x.MenuCategoryName }).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMenuUserList/{id}")]
        public IActionResult GetMenuUserList(long id)
        {
            try
            {
                object record;
                record = _context.MenuDetails
                                        .Where(x => x.MenuName != "Tools" && x.MenuCategoryID == id)
                                        .OrderBy(x => x.MenuName)
                                        .Select(x => new { Id = x.MenuID, Value = x.MenuName }).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewMenuUserList/{id}")]
        public IActionResult GetViewMenuUserList(int id)
        {
            try
            {
                object record;
                record = _context.ViewUserRights.Where(x => x.MenuID == id)
                                        .OrderBy(x => x.MenuName)
                                        .ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteMenuUserList/{id}/{userid}")]
        public IActionResult DeleteMenuUserList(int id, int userid)
        {
            try
            {
                var record = _context.UserRights.Where(x => x.MenuId == id && x.UserId == userid).FirstOrDefault<UserRights>();
                if (record != null)
                {
                    _context.UserRights.Remove(record);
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
