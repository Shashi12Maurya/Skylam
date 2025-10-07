using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API
{
    [Route("api/[controller]")]
    public class FinishMetalController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        private readonly FinishWebhookService _webhookService;
        public FinishMetalController(IMemoryCache memoryCache, DBContext context, FinishWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        [HttpGet]
        public IQueryable<FinishMetalDetails> Get()
        {
            return _context.FinishMetalDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ViewFinishMetalDetails.Where(x => x.MFID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetFinishMetalList")]
        public IActionResult GetFinishMetalList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewFinishMetalDetails.OrderByDescending(x => x.MFID));
                else
                    return Ok(_context.ViewFinishMetalDetails
                        .Where(x => x.MFName.Contains(search))
                        .OrderByDescending(x => x.MFID));

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewFinishMetalId")]
        public IActionResult GetNewFinishMetalId()
        {
            try
            {
                long Mfid = 0;
                var lastrecord = _context.FinishMetalDetails.OrderBy(x => x.Mfid).LastOrDefault();
                Mfid = (lastrecord == null ? 0 : lastrecord.Mfid) + 1;
                return Ok(Mfid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        //public IActionResult Post([FromBody] FinishMetalDetails value)
        public async Task<IActionResult> Post([FromBody] FinishMetalDetails value)
        {
            try
            {
                _context.FinishMetalDetails.Add(value);
                _context.SaveChanges();
                //return Ok("Record Save");
                var result = await _webhookService.SendFinishToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        //public IActionResult Put([FromBody] FinishMetalDetails value)
        public async Task<IActionResult> Put([FromBody] FinishMetalDetails value)

        {
            try
            {
                var existingFinish = _context.FinishMetalDetails.Find(value.Mfid);
                if (existingFinish == null)
                {
                    return Ok("Not Found");
                }
                existingFinish.Mfname = value.Mfname;
                existingFinish.Description = value.Description;
                existingFinish.Texture = value.Texture;
                existingFinish.FinishDisplayLevel = value.FinishDisplayLevel;
                existingFinish.MasterFinishId = value.MasterFinishId;
                _context.FinishMetalDetails.Update(existingFinish);
                _context.SaveChanges();
                //return Ok("Record Updated");
                var result = await _webhookService.UpdateFinishToAllFactoriesAsync(existingFinish);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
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
                var existingFinish = _context.FinishMetalDetails.Where(x => x.Mfname == value).FirstOrDefault<FinishMetalDetails>();
                if (existingFinish != null)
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

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingFinish = _context.FinishMetalDetails.Find(id);
                if (existingFinish != null)
                {
                    _context.FinishMetalDetails.Remove(existingFinish);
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
        [Route("FinishMetalList")]
        public IActionResult FinishMetalList()
        {
            try
            {
                object Finish;
                Finish = _context.FinishMetalDetails
                                    .OrderBy(c => c.Mfid)
                                    .Select(x => new { Id = x.Mfid, Value = x.Mfname }).ToList();
                return Ok(Finish);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMasterFinishList")]
        public IActionResult GetMasterFinishList()
        {
            try
            {
                var masterfinish = _context.TblMasterFinish
                                      .OrderBy(c => c.MasterFinishName)
                                      .Select(x => new { Id = x.MasterFinishId, Value = x.MasterFinishName })
                                      .ToList();
                return Ok(masterfinish);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }
        [HttpGet]
        [Route("ProductFinishMetalList/{productid}")]
        public IActionResult ProductFinishMetalList(long productid)
        {
            try
            {
                var finishid = _context.ProductDetails.Where(x => x.FitemId == productid).Select(x => x.FinishId).ToList();
                object Finish;
                Finish = _context.FinishMetalDetails.Where(x=> finishid.Contains(x.Mfid))
                                    .OrderBy(c => c.Mfid)
                                    .Select(x => new { Id = x.Mfid, Value = x.Mfname }).ToList();
                return Ok(Finish);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMasterFinish")]
        public IActionResult GetMasterFinish()
        {
            try
            {
                object masterfinish;
                masterfinish = _context.TblMasterFinish
                                .OrderBy(x => x.MasterFinishName)
                                .Select(x => new { Id = x.MasterFinishId, Value = x.MasterFinishName })
                                .ToList();
                return Ok(masterfinish);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
