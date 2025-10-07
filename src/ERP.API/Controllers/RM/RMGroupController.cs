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
    public class RMGroupController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public RMGroupController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<RMGroupDetails> Get()
        {
            return _context.RMGroupDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.RMGroupDetails.Where(x => x.RMGroupId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRMGroupList")]
        public IActionResult GetGroupList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.RMGroupDetails.OrderByDescending(x => x.RMGroupId));
                else
                    return Ok(_context.RMGroupDetails.Where(x => x.RMGroupName.Contains(search)).OrderByDescending(x => x.RMGroupId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewRMGroupId")]
        public IActionResult GetNewRMGroupId()
        {
            try
            {
                long RMGroupId = 0;
                var lastRMGroup = _context.RMGroupDetails.OrderBy(x => x.RMGroupId).LastOrDefault();
                RMGroupId = (lastRMGroup == null ? 0 : lastRMGroup.RMGroupId) + 1;
                return Ok(RMGroupId);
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
                var existingGroup = _context.RMGroupDetails.Where(x => x.RMGroupName == value).FirstOrDefault<RMGroupDetails>();
                if (existingGroup != null)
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
        public IActionResult Post([FromBody] RMGroupDetails value)
        {
            try
            {
                _context.RMGroupDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] RMGroupDetails value)
        {
            try
            {
                var existingGroup = _context.RMGroupDetails.Where(x => x.RMGroupId == value.RMGroupId).FirstOrDefault<RMGroupDetails>();
                if (existingGroup == null)
                {
                    return Ok("Not Found");
                }
                existingGroup.RMGroupName = value.RMGroupName;
                existingGroup.RMGroupDesc = value.RMGroupDesc;
                existingGroup.InventryValuation = value.InventryValuation;
                _context.RMGroupDetails.Update(existingGroup);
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
                var existingGroup = _context.RMGroupDetails.Where(x => x.RMGroupId == id).FirstOrDefault<RMGroupDetails>();
                if (existingGroup != null)
                {
                    _context.RMGroupDetails.Remove(existingGroup);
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
        [Route("RMGroupList")]
        public IActionResult RMGroupList()
        {
            try
            {
                object Group;
                Group = _context.RMGroupDetails
                                    .OrderBy(c => c.RMGroupName)
                                    .Select(x => new { Id = x.RMGroupId, Value = x.RMGroupName }).ToList();
                return Ok(Group);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
