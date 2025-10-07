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
    public class SheetsPerBatchMappingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public SheetsPerBatchMappingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpGet]
        [Route("GetGSMList")]
        public IActionResult GetGSMList()
        {
            try
            {
                object GSMs;
                GSMs = _context.GSMDetails
                                        .OrderBy(c => c.GSMName)
                                        .Select(x => new { Id = x.GSMId, Value = x.GSMName }).ToList();
                return Ok(GSMs);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] CH_SheetsPerBatchMapping value)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                var CheckDuplicate= _context.CH_SheetsPerBatchMapping.Where(x=>x.CompositionTypeId == value.CompositionTypeId && x.GSMId == value.GSMId).OrderBy(x => x.BatchMappingId).FirstOrDefault();
                if(CheckDuplicate != null)
                {
                    _oAPIPostResponse.DocId = 0;
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 409;
                    _oAPIPostResponse.Message = "Already Exist!";
                }
                else
                {
                    long BatchMappingId = 0;
                    var lastBatchMapping = _context.CH_SheetsPerBatchMapping.OrderBy(x => x.BatchMappingId).LastOrDefault();
                    BatchMappingId = (lastBatchMapping == null ? 0 : lastBatchMapping.BatchMappingId) + 1;
                    value.BatchMappingId = BatchMappingId;
                    _context.CH_SheetsPerBatchMapping.Add(value);
                    _oAPIPostResponse.DocId = BatchMappingId;
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 200;
                    _oAPIPostResponse.Message = "Record Save Successfully!";
                    _context.SaveChanges();
                }
                return Ok(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("SheetsPerBatchMappingList")]
        public IActionResult SheetsPerBatchMappingList()
        {
            try
            {
                return Ok(_context.CH_ViewSheetsPerBatchMapping.OrderByDescending(x=>x.BatchMappingId).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{BatchMappingId}")]
        public IActionResult Delete(long BatchMappingId)
        {
            try
            {
                var existingbatchmapping = _context.CH_SheetsPerBatchMapping.Where(x => x.BatchMappingId == BatchMappingId).FirstOrDefault();
                if (existingbatchmapping != null)
                {
                    _context.CH_SheetsPerBatchMapping.Remove(existingbatchmapping);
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
