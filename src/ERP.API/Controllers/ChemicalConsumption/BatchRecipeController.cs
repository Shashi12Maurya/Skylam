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
    public class BatchRecipeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public BatchRecipeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetBatchCompositionDetails/{compositiontypeid}")]
        public IActionResult GetBatchCompositionDetails(int compositiontypeid)
        {
            try
            {
                return Ok(_context.CH_ViewBatchComposition.Where(x => x.CompositionTypeId == compositiontypeid).ToList());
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
            try {
                var existingBank = _context.CH_BatchCompositionChild.Where(x => x.CompositionChildId == id).FirstOrDefault<CH_BatchCompositionChild>();
                if (existingBank != null)
                {
                    _context.CH_BatchCompositionChild.Remove(existingBank);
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
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("GetNewChildId")]
        public IActionResult GetNewChildId()
        {
            try
            {
                long orderid = 0;
                var lastOrder = _context.CH_BatchCompositionChild.OrderBy(x => x.CompositionChildId).LastOrDefault();
                orderid = (lastOrder == null ? 0 : lastOrder.CompositionChildId) + 1;
                return Ok(orderid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        public IActionResult Post([FromBody] CH_BatchCompositionChild value)
        {
            try
            {
                _context.CH_BatchCompositionChild.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpPut]
        [Route("BatchRecipeUpdate")]
        public IActionResult Put([FromBody] CH_BatchCompositionChild value)
        {
            try
            {
                var existingCity = _context.CH_BatchCompositionChild.Where(x => x.CompositionChildId == value.CompositionChildId).FirstOrDefault<CH_BatchCompositionChild>();
                if (existingCity == null)
                {
                    return Ok("Not Found");
                }
                existingCity.RItemId = value.RItemId;
                existingCity.QtyOrBatch = value.QtyOrBatch;
                existingCity.CompositionMasterId = value.CompositionMasterId;
                _context.CH_BatchCompositionChild.Update(existingCity);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("MasterData")]
        public IActionResult Post([FromBody] CH_BatchCompositionMaster value)
        {
            try
            {
                _context.CH_BatchCompositionMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
