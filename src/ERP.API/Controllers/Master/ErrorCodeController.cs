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
    public class ErrorCodeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ErrorCodeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ErrorCodeDetails> Get()
        {
            return _context.ErrorCodeDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ErrorCodeDetails.Where(x => x.ErrorCodeId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetErrorCodeList")]
        public IActionResult GetErrorCodeList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ErrorCodeDetails.OrderByDescending(x => x.ErrorCodeId));
                else
                    return Ok(_context.ErrorCodeDetails
						.Where(x => x.ErrorCode.Contains(search) || x.Description.Contains(search))
                        .OrderByDescending(x => x.ErrorCodeId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

		public long GetNewErrorCodeId()
		{

			long ErrorCodeId = 0;
			var last = _context.ErrorCodeDetails.OrderBy(x => x.ErrorCodeId).LastOrDefault();
			ErrorCodeId = (last == null ? 0 : last.ErrorCodeId) + 1;
			return ErrorCodeId;

		}
		[HttpPost]
        public IActionResult Post([FromBody] ErrorCodeDetails value)
        {
            try
            {
				long ErrorCodeId = GetNewErrorCodeId();
				value.ErrorCodeId = ErrorCodeId;
				_context.ErrorCodeDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] ErrorCodeDetails value)
        {
            try
            {
                var existingErrorCode = _context.ErrorCodeDetails.Where(x => x.ErrorCodeId == value.ErrorCodeId).FirstOrDefault<ErrorCodeDetails>();
                if (existingErrorCode == null)
                {
                    return Ok("Not Found");
                }
				
				existingErrorCode.ErrorCode = value.ErrorCode;
				existingErrorCode.Description = value.Description;
                _context.ErrorCodeDetails.Update(existingErrorCode);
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
                var existingDepartment = _context.ErrorCodeDetails.Where(x => x.ErrorCodeId == id).FirstOrDefault<ErrorCodeDetails>();
                if (existingDepartment != null)
                {
                    _context.ErrorCodeDetails.Remove(existingDepartment);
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
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingWax = _context.ErrorCodeDetails.Where(x => x.ErrorCode == value).FirstOrDefault<ErrorCodeDetails>();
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
        [Route("ErrorCodeList")]
        public IActionResult ErrorCodeList()
        {
            try
            {
                var errorcode = _context.ErrorCodeDetails.OrderBy(x => x.ErrorCode)
                    .Select(x => new { id = x.ErrorCodeId, value = x.ErrorCode +" @ "+ x.Description}).ToList();
                return Ok(errorcode);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpGet]
        [Route("GetErrorCode")]
        public IActionResult GetErrorCode()
        {
            try
            {
                var errorcode = _context.ErrorCodeDetails.OrderBy(x => x.ErrorCode)
                    .Select(x => new { id = x.ErrorCodeId, value = x.ErrorCode  }).ToList();
                return Ok(errorcode);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
