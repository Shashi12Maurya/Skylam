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
    public class POTrackingController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;

        public POTrackingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
        }
        public IQueryable<TblPOTracking> Get()
        {
            return _context.TblPOTracking.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {
                return Ok(_context.TblPOTracking.Where(x => x.POTrackingId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("Get")]
        //public IActionResult Get(string search)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(search))
        //            return Ok(_context.TblPOTracking
        //                .OrderByDescending(x => x.POTrackingId));
        //        else
        //            return Ok(_context.TblPOTracking
        //                .Where(x => x.POTrackingName.Contains(search) || x.Remark.Contains(search))
        //                .OrderByDescending(x => x.POTrackingId));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}



        [HttpPost]
        public IActionResult Post([FromBody] TblPOTracking value)
        {
            try
            {
                long POTrackingId = 0;
                var lastReview = _context.TblPOTracking.OrderBy(x => x.POTrackingId).LastOrDefault();
                POTrackingId = (lastReview == null ? 0 : lastReview.POTrackingId) + 1;
                value.POTrackingId = POTrackingId;
                _context.TblPOTracking.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] TblPOTracking value)
        {
            try
            {
                var existing = _context.TblPOTracking.Where(x => x.POTrackingId == value.POTrackingId).FirstOrDefault();
                if (existing == null)
                {
                    return Ok("Not Found");
                }
                existing.SupplierId = value.SupplierId;
                existing.POId = value.POId;
                existing.POTransitTagId = value.POTransitTagId;
                existing.Remark = value.Remark;
                existing.POTrackingDate = value.POTrackingDate;
                _context.TblPOTracking.Update(existing);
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
                    var existing = _context.TblPOTracking.Where(x => x.POTrackingId == id).FirstOrDefault();
                    if (existing != null)
                    {
                        _context.TblPOTracking.Remove(existing);
                        _context.SaveChanges();
                        _apiresponse.DocId = existing.POTrackingId;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "POTracking";
                        _apiresponse.Status = 200;
                        _apiresponse.Message = "Record Deleted";
                    }
                    else
                    {
                        _apiresponse.DocId = existing.POTrackingId;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "POTracking";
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
        [HttpGet]
        [Route("GetPONoList/{suppid}")]
        public IActionResult GetPONoList(long suppid)
        {
            try
            {
                object PoNoList;
                if (suppid > 0)
                {
                    PoNoList = _context.ViewRunningPOList.Where(x => x.Sid == suppid)
                                       .OrderBy(x => x.Pono)
                                       .Select(x => new { Id = x.Poid, Value = x.Pono }).ToList();
                }
                else
                {
                    PoNoList = _context.ViewRunningPOList
                                       .OrderBy(x => x.Pono)
                                       .Select(x => new { Id = x.Poid, Value = x.Pono }).ToList();
                }
                return Ok(PoNoList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPOTransitTagList/{poid}")]
        public IActionResult GetPOTransitTagList(int poid)
        {
            try
            {
                object POTransitTagList;
                if (poid > 0)
                {
                    var existingPOTransitTagId = _context.TblPOTracking.Where(x => x.POId == poid).Select(x => x.POTransitTagId).ToList();

                    POTransitTagList = _context.TblPOTransitTag.Where(x => !existingPOTransitTagId.Contains(x.POTransitTagId))
                                             .OrderBy(x => x.POTransitTagName)
                                             .Select(x => new { Id = x.POTransitTagId, Value = x.POTransitTagName }).ToList();
                }
                else
                {
                    POTransitTagList = _context.TblPOTransitTag.OrderBy(x => x.POTransitTagName)
                                                                 .Select(x => new { Id = x.POTransitTagId, Value = x.POTransitTagName }).ToList();
                }
            
                return Ok(POTransitTagList);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetPOTrackingList")]
        public IActionResult GetPOTrackingList([FromBody] POSearch _search)
        {
            try
            {
                IQueryable<ViewPOTracking> query = _context.ViewPOTracking;
                if (_search.POID > 0)
                    query = query.Where(x => x.POId == _search.POID);
                if (_search.SupplierId > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierId);
                if (_search.POTransitTagId > 0)
                    query = query.Where(x => x.POTransitTagId == _search.POTransitTagId);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt== 1)
                    query = query.Where(x => x.POTrackingDate >= (_search.DateFrom) && x.POTrackingDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.POTrackingDate == (_search.DateFrom));
                query = query.OrderByDescending(x => x.PONO).ThenByDescending(x => x.POTrackingId);
                return Ok(query);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPOTransitTagListForEdit/{poid}/{id}")]
        public IActionResult GetPOTransitTagListForEdit(int poid,int id)
        {
            try
            {
                object POTransitTagList;
                if (poid > 0)
                {
                    var existingPOTransitTagId = _context.TblPOTracking.Where(x => x.POId == poid && x.POTransitTagId != id).Select(x => x.POTransitTagId).ToList();

                    POTransitTagList = _context.TblPOTransitTag.Where(x => !existingPOTransitTagId.Contains(x.POTransitTagId))
                                             .OrderBy(x => x.POTransitTagName)
                                             .Select(x => new { Id = x.POTransitTagId, Value = x.POTransitTagName }).ToList();
                }
                else
                {
                    POTransitTagList = _context.TblPOTransitTag.OrderBy(x => x.POTransitTagName)
                                                                 .Select(x => new { Id = x.POTransitTagId, Value = x.POTransitTagName }).ToList();
                }

                return Ok(POTransitTagList);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
