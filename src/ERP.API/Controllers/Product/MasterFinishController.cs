using ERP.API;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api

{
    //Unit API Change on 24/Oct/2021 for Git
    //Line 2 Add after Line First
    [Route("api/[controller]")]
    public class MasterFinishController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly MasterFinishWebhookService _webhookService;
        public MasterFinishController(IMemoryCache memoryCache, DBContext context, MasterFinishWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<TblMasterFinish> Get()
        {
            return _context.TblMasterFinish.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.TblMasterFinish.Where(x => x.MasterFinishId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMasterFinishList")]
        public IActionResult GetMasterFinishList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.TblMasterFinish.OrderByDescending(x => x.MasterFinishId));
                else
                    return Ok(_context.TblMasterFinish
                        .Where(x => x.MasterFinishName.Contains(search))
                        .OrderByDescending(x => x.MasterFinishId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewMasterFinishId")]
        public IActionResult GetNewMasterFinishId()
        {
            try
            {
                long UnitId = 0;
                var lastUnit = _context.TblMasterFinish.OrderBy(x => x.MasterFinishId).LastOrDefault();
                UnitId = (lastUnit == null ? 0 : lastUnit.MasterFinishId) + 1;
                return Ok(UnitId);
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
                var existingThread = _context.TblMasterFinish.Where(x => x.MasterFinishName == value).FirstOrDefault<TblMasterFinish>();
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

        //[HttpPost]
        //public IActionResult Post([FromBody] TblMasterFinish value)
        //{
        //    try
        //    {
        //        _context.TblMasterFinish.Add(value);
        //        _context.SaveChanges();
        //        //return Ok("1");
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TblMasterFinish value)
        {
            try
            {
                _context.TblMasterFinish.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendMasterFinishToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        //public IActionResult Put([FromBody] TblMasterFinish value)
        public async Task<IActionResult> Put([FromBody] TblMasterFinish value)
        {
            try
            {
                var existingMasterFinish = _context.TblMasterFinish.Where(x => x.MasterFinishId == value.MasterFinishId).FirstOrDefault<TblMasterFinish>();
                if (existingMasterFinish == null)
                {
                    //return NotFound();
                    //return Ok("0");
                    return Ok("Not Found");
                }
                existingMasterFinish.MasterFinishName = value.MasterFinishName;
                existingMasterFinish.PRDPackFinishName = value.PRDPackFinishName;
                _context.TblMasterFinish.Update(existingMasterFinish);
                _context.SaveChanges();
                //return new NoContentResult();
                //return Ok("1");
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateMasterFinishToAllFactoriesAsync(existingMasterFinish);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpDelete]
        //[Route("Delete/{id}")]
        //public IActionResult Delete(int id)
        //{
        //    try
        //    {
        //        var existingUnit = _context.TblMasterFinish.Where(x => x.MasterFinishId == id).FirstOrDefault<TblMasterFinish>();
        //        if (existingUnit != null)
        //        {
        //            _context.TblMasterFinish.Remove(existingUnit);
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
        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var relatedRecord = _context.FinishMetalDetails
                    .Where(x => x.MasterFinishId == id)
                    .FirstOrDefault();

                if (relatedRecord != null)
                {
                    return Ok("Can not delete record as it is related to Finish Metal.");
                }
                var existingUnit = _context.TblMasterFinish.Where(x => x.MasterFinishId == id).FirstOrDefault<TblMasterFinish>();
                if (existingUnit != null)
                {
                    _context.TblMasterFinish.Remove(existingUnit);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return NotFound("Record Not Found");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("MasterFinishList")]
        public IActionResult MasterFinishList()
        {
            try
            {
                object unit;
                unit = _context.TblMasterFinish
                                    .OrderBy(c => c.MasterFinishName)
                                    .Select(x => new { Id = x.MasterFinishId, Value = x.MasterFinishName }).ToList();

                return Ok(unit);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
