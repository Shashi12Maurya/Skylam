using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace ERP.API
{
    //[Authorize]
    //[ApiController]
    [Route("api/[controller]")]
    public class WorkerController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        private readonly IConfiguration _configuration;

        public WorkerController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<WorkerDetails> Get()
        {
            return _context.WorkerDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.WorkerDetails.Where(x => x.WorkerID == id).FirstOrDefault());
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
                var existingWorker = _context.WorkerDetails.Where(x => x.WorkerName == value).FirstOrDefault();
                if (existingWorker != null)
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
        public IActionResult Post([FromBody] WorkerDetails value)
        {
            try
            {
                int WorkerId = 0;
                var lastWorker = _context.WorkerDetails.OrderBy(x => x.WorkerID).LastOrDefault();
                WorkerId = (lastWorker == null ? 0 : lastWorker.WorkerID) + 1;
                value.WorkerID = WorkerId;
                _context.WorkerDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetWProfileList")]
        public IActionResult GetWProfileList()
        {
            try
            {
                object deptts;
                deptts = _context.WorkerProfile
                                .OrderBy(x => x.WorkerProfileID)
                                .Select(x => new { Id = x.WorkerProfileID, Value = x.WorkerProfileName })
                                .ToList();
                return Ok(deptts);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] WorkerDetails value)
        {
            try
            {
                var existingWorker = _context.WorkerDetails.Where(x => x.WorkerID == value.WorkerID).FirstOrDefault();
                if (existingWorker == null)
                {
                    return Ok("Not Found");
                }
                existingWorker.WorkerName = value.WorkerName;
                existingWorker.Remark = value.Remark;
                existingWorker.WorkerProfileID = value.WorkerProfileID;
                existingWorker.ContractorID = value.ContractorID;
                existingWorker.Active = value.Active;
                _context.WorkerDetails.Update(existingWorker);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("Delete/{id}")]
        //public IActionResult Delete(int id)
        //{
        //    try
        //    {
        //        var existingWorker = _context.WorkerDetails.Where(x => x.WorkerID == id).FirstOrDefault();
        //        if (existingWorker != null)
        //        {
        //            _context.WorkerDetails.Remove(existingWorker);
        //            _context.SaveChanges();
        //            return Ok("Record Deleted");
        //        }
        //        else
        //        {
        //            return Ok("Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetWorkerList")]
        public IActionResult GetWorkerList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewWorker.OrderByDescending(x => x.WorkerID));
                else
                    return Ok(_context.ViewWorker
                        .Where(x => x.WorkerName.Contains(search) || x.WorkerProfileName.Contains(search))
                        .OrderByDescending(x => x.WorkerProfileName));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetWorkerNameList")]
        public IActionResult GetWorkerNameList()
        {
            try
            {
                object deptts;
                deptts = _context.WorkerDetails
                                .OrderBy(x => x.WorkerName)
                                .Select(x => new { Id = x.WorkerID, Value = x.WorkerName })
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

