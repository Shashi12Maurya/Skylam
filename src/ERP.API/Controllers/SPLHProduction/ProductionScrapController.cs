using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductionScrapController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ProductionScrapController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] TblProductionScrap value)
        {
            try
            {
             
                _context.TblProductionScrap.Add(value);
                _context.SaveChanges();
                return Ok("Records Saved Successfully");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] TblProductionScrap value)
        {
            try
            {
                var existingHSN = _context.TblProductionScrap.Where(x => x.ProductionScrapId == value.ProductionScrapId).FirstOrDefault<TblProductionScrap>();
                if (existingHSN == null)
                {
                    return Ok("Not Found");
                }
                existingHSN.ShiftId = value.ShiftId;
                existingHSN.RItem_ID = value.RItem_ID;
                existingHSN.ProductionScrapDate = value.ProductionScrapDate;
                existingHSN.Weight = value.Weight;
                existingHSN.PressMasterId = value.PressMasterId;
                existingHSN.Remark = value.Remark;
                _context.TblProductionScrap.Update(existingHSN);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("ProductionScrapList")]
        public IActionResult ProductionScrapList([FromBody] ScrapProcessSearch _osearch)
        {
            try
            {

                IQueryable<ViewProductionScrapList> query = _context.ViewProductionScrapList;

                if (_osearch.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _osearch.ShiftId);
                if (_osearch.PressMasterId > 0)
                    query = query.Where(x => x.PressMasterId == _osearch.PressMasterId);

                if (_osearch.RItem_ID > 0)
                    query = query.Where(x => x.RItem_ID == _osearch.RItem_ID);
                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.ProductionScrapDate >= (_osearch.DateFrom) && x.ProductionScrapDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.ProductionScrapDate == (_osearch.DateFrom));

                query = query.OrderByDescending(x => x.ProductionScrapId);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("NewProductionScrapID")]
        public IActionResult NewProductionScrapID()
        {
            try
            {
                long FolderProductionId = 0;
                var lastproduction = _context.TblProductionScrap.OrderBy(x => x.ProductionScrapId).LastOrDefault();
                FolderProductionId = (lastproduction == null ? 0 : lastproduction.ProductionScrapId) + 1;
                return Ok(FolderProductionId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(long id)
        {
            try
            {
                var existingMaster = _context.TblProductionScrap.Where(x => x.ProductionScrapId == id).FirstOrDefault();
                if (existingMaster != null)
                {
                    _context.TblProductionScrap.RemoveRange(existingMaster);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
          [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ViewProductionScrapList.Where(x => x.ProductionScrapId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetRMScrapList")]
        public IActionResult GetRMScrapList()
        {
            try
            {
                var ProductL = _context.ViewRMList
     .Where(p => p.CategoryName == "Scrap")
     .OrderBy(c => c.Code)
     .Select(x => new { Id = x.RitemId, Value = x.Code })
     .ToList();

                return Ok(ProductL);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}