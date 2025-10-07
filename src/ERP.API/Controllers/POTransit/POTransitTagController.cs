using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ERP.API.Controllers.POTransit
{
    [Route("api/[controller]")]
    public class POTransitTagController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;

        public POTransitTagController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
        }
        public IQueryable<TblPOTransitTag> Get()
        {
            return _context.TblPOTransitTag.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {
                return Ok(_context.TblPOTransitTag.Where(x => x.POTransitTagId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("Get")]
        public IActionResult Get(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.TblPOTransitTag
                        .OrderByDescending(x => x.POTransitTagId));
                else
                    return Ok(_context.TblPOTransitTag
                        .Where(x => x.POTransitTagName.Contains(search) || x.Remark.Contains(search))
                        .OrderByDescending(x => x.POTransitTagId));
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
                var existing = _context.TblPOTransitTag.Where(x => x.POTransitTagName == value).FirstOrDefault<TblPOTransitTag>();
                if (existing != null)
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
        public IActionResult Post([FromBody] TblPOTransitTag value)
        {
            try
            {
                int POTransitTagId = 0;
                var lastReview = _context.TblPOTransitTag.OrderBy(x => x.POTransitTagId).LastOrDefault();
                POTransitTagId = (lastReview == null ? 0 : lastReview.POTransitTagId) + 1;
                value.POTransitTagId = POTransitTagId;
                _context.TblPOTransitTag.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] TblPOTransitTag value)
        {
            try
            {
                var existing = _context.TblPOTransitTag.Where(x => x.POTransitTagId == value.POTransitTagId).FirstOrDefault();
                if (existing == null)
                {
                    return Ok("Not Found");
                }
                existing.POTransitTagName = value.POTransitTagName;
                existing.Remark = value.Remark;
                _context.TblPOTransitTag.Update(existing);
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
                APIPostResponse _apiresponse = new APIPostResponse();
                _apiresponse.Status = 0;

                if (_apiresponse.Status == 0)
                {
                    var existing = _context.TblPOTransitTag.Where(x => x.POTransitTagId == id).FirstOrDefault();
                    if (existing != null)
                    {
                        _context.TblPOTransitTag.Remove(existing);
                        _context.SaveChanges();
                        _apiresponse.DocId = existing.POTransitTagId;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "POTransitTag";
                        _apiresponse.Status = 200;
                        _apiresponse.Message = "Record Deleted";
                    }
                    else
                    {
                        _apiresponse.DocId = existing.POTransitTagId;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "POTransitTag";
                        _apiresponse.Status = 400;
                        _apiresponse.Message = "Not Found";
                    }
                }
                return Ok(_apiresponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

      
    }
}
