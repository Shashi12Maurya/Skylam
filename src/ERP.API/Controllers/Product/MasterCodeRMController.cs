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
    public class MasterCodeRMController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public MasterCodeRMController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ProductDetails> Get()
        {
            return _context.ProductDetails.AsQueryable();
        }

        [HttpGet]
        [Route("GetMasterCodeList")]
        public IActionResult GetMasterCodeList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewMasterCodeRMList.OrderByDescending(x => x.MasterCode));
                else
                    return Ok(_context.ViewMasterCodeRMList
                        .Where(x => x.MasterCode.Contains(search))
                        .OrderByDescending(x => x.MasterCode));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMasterCodeRMId")]
        public IActionResult GetMasterCodeRMId()
        {
            try
            {
                long MasterCodeRMId = 0;
                var lastMasterCodeRMId = _context.TblMasterCodeRM.OrderBy(x => x.MasterCodeRMId).LastOrDefault();
                MasterCodeRMId = (lastMasterCodeRMId == null ? 0 : lastMasterCodeRMId.MasterCodeRMId) + 1;
                return Ok(MasterCodeRMId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        

        [HttpPost]
        public IActionResult Post([FromBody] TblMasterCodeRM value)
        {
            try
            {
                _context.TblMasterCodeRM.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        public IActionResult Put([FromBody] TblMasterCodeRM value)
        {
            try
            {
                var existingCity = _context.TblMasterCodeRM.Where(x => x.MasterCodeRMId == value.MasterCodeRMId).FirstOrDefault<TblMasterCodeRM>();
                if (existingCity == null)
                {
                    return Ok("Not Found");
                }
                existingCity.MasterCode = value.MasterCode;
                existingCity.RItem_ID = value.RItem_ID;
                _context.TblMasterCodeRM.Update(existingCity);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }



    }
}
