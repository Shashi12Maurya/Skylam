using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;

namespace ERP.Api
{


    [Route("api/[controller]")]
    public class MenuCategoryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public MenuCategoryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<MenuCategoryDetails> Get()
        {
            return _context.MenuCategoryDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.MenuCategoryDetails.Where(x => x.MenuCategoryID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetMenuCategoryList")]
        public IActionResult GetMenuCategoryList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.MenuCategoryDetails.OrderByDescending(x => x.MenuCategoryID));
                else
                    return Ok(_context.MenuCategoryDetails
                        .Where(x => x.MenuCategoryName.Contains(search) || x.MenuCategoryName.Contains(search))
                        .OrderByDescending(x => x.MenuCategoryID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewMenuCategoryId")]
        public IActionResult GetNewMenuCategoryId()
        {
            try
            {
                int MenuCategoryId = 0;
                var lastMenuCategory = _context.MenuCategoryDetails.OrderBy(x => x.MenuCategoryID).LastOrDefault();
                MenuCategoryId = (lastMenuCategory == null ? 0 : lastMenuCategory.MenuCategoryID) + 1;
                return Ok(MenuCategoryId);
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
                var existingThread = _context.MenuCategoryDetails.Where(x => x.MenuCategoryName == value).FirstOrDefault<MenuCategoryDetails>();
                if (existingThread != null)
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
        public IActionResult Post([FromBody] MenuCategoryDetails value)
        {
            try
            {
                _context.MenuCategoryDetails.Add(value);
                _context.SaveChanges();
                //return Ok("1");
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] MenuCategoryDetails value)
        {
            try
            {
                var existingMenuCategory = _context.MenuCategoryDetails.Where(x => x.MenuCategoryID == value.MenuCategoryID).FirstOrDefault<MenuCategoryDetails>();
                if (existingMenuCategory == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingMenuCategory.MenuCategoryName = value.MenuCategoryName;
                existingMenuCategory.DisplayOrder = value.DisplayOrder;
                existingMenuCategory.BgColorCode = value.BgColorCode;
                existingMenuCategory.TextColorCode = value.TextColorCode;


                _context.MenuCategoryDetails.Update(existingMenuCategory);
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
                var existingMenuCategory = _context.MenuCategoryDetails.Where(x => x.MenuCategoryID == id).FirstOrDefault<MenuCategoryDetails>();
                if (existingMenuCategory != null)
                {
                    _context.MenuCategoryDetails.Remove(existingMenuCategory);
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

        [Route("MenuCategoryList")]
        public IActionResult MenuCategoryList()
        {
            try
            {
                object MenuCategory;
                MenuCategory = _context.MenuCategoryDetails
                                    .OrderBy(c => c.MenuCategoryName)
                                    .Select(x => new { Id = x.MenuCategoryID, Value = x.MenuCategoryName }).ToList();

                return Ok(MenuCategory);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
