using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.API
{
    //[Authorize]
    //[ApiController]
    [Route("api/[controller]")]
    public class ExtraIssueReasonController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ExtraIssueReasonController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<TblExtraIssueReason> Get()
        {
            return _context.TblExtraIssueReason.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.TblExtraIssueReason.Where(x => x.ExtraIssueReasonId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetExtraIssueReasonList")]
        public IActionResult GetExtraIssueReasonList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.TblExtraIssueReason.OrderByDescending(x => x.ExtraIssueReasonId));
                else
                    return Ok(_context.TblExtraIssueReason
                        .Where(x => x.ExtraIssueReasonName.Contains(search))
                        .OrderByDescending(x => x.ExtraIssueReasonId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewExtraIssueReasonId")]
        public IActionResult GetNewExtraIssueReasonId()
        {
            try
            {
                long ExtraIssueReasonId = 0;
                var lastExtraIssueReason = _context.TblExtraIssueReason.OrderBy(x => x.ExtraIssueReasonId).LastOrDefault();
                ExtraIssueReasonId = (lastExtraIssueReason == null ? 0 : lastExtraIssueReason.ExtraIssueReasonId) + 1;
                return Ok(ExtraIssueReasonId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] TblExtraIssueReason value)
        {
            try
            {
                int ExtraIssueReasonId = 0;
                var lastExtraIssueReason = _context.TblExtraIssueReason.OrderBy(x => x.ExtraIssueReasonId).LastOrDefault();
                ExtraIssueReasonId = (lastExtraIssueReason == null ? 0 : lastExtraIssueReason.ExtraIssueReasonId) + 1;
                value.ExtraIssueReasonId = ExtraIssueReasonId;
                _context.TblExtraIssueReason.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] TblExtraIssueReason value)
        {
            try
            {
                var existingExtraIssueReason = _context.TblExtraIssueReason.Where(x => x.ExtraIssueReasonId == value.ExtraIssueReasonId).FirstOrDefault();
                if (existingExtraIssueReason == null)
                {
                    return Ok("Not Found");
                }
                existingExtraIssueReason.ExtraIssueReasonName = value.ExtraIssueReasonName;
                _context.TblExtraIssueReason.Update(existingExtraIssueReason);
                _context.SaveChanges();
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
                var existingExtraIssueReason = _context.TblExtraIssueReason.Where(x => x.ExtraIssueReasonId == id).FirstOrDefault();
                if (existingExtraIssueReason != null)
                {
                    _context.TblExtraIssueReason.Remove(existingExtraIssueReason);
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

        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingWax = _context.TblExtraIssueReason.Where(x => x.ExtraIssueReasonName == value).FirstOrDefault();
                if (existingWax != null)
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
        [Route("GetExtraIssueReason")]
        public IActionResult GetExtraIssueReason()
        {
            try
            {
                object deptts;
                deptts = _context.TblExtraIssueReason
                                .OrderBy(x => x.ExtraIssueReasonName)
                                .Select(x => new { Id = x.ExtraIssueReasonId, Value = x.ExtraIssueReasonName })
                                .ToList();
                return Ok(deptts);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
