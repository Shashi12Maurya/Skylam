using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class TankDippingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public TankDippingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("CompositionTypeList")]
        public IQueryable<CH_CompositionType> CompositionTypeList()
        {
            return _context.CH_CompositionType.OrderBy(x => x.CompositionTypeId).AsQueryable();
        }
        [HttpGet]
        [Route("GetTankDippingDetails")]
        public IActionResult GetTankDippingDetails()
        {
            try
            {
                var currDate = DateTime.Now.Date;
                var CurrDateData = _context.CH_ViewTankDipping.Where(x => x.TankDippingDate == currDate).OrderBy(x => x.TankDippingId).ToList();
                return Ok(CurrDateData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        public long GetNewTankDippingId()
        {

            long TankDippingId = 0;
            var lastTankDippingId = _context.CH_TankDipping.OrderBy(x => x.TankDippingId).LastOrDefault();
            TankDippingId = (lastTankDippingId == null ? 0 : lastTankDippingId.TankDippingId) + 1;
            return TankDippingId;
        }

        [HttpPost]
        public IActionResult Post([FromBody] List<CH_TankDipping> tankDippings)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                //DateTime today = DateTime.Now.Date;
                DateTime today = tankDippings.FirstOrDefault().TankDippingDate;
                var existingRecords = _context.CH_TankDipping.Where(x => x.TankDippingDate == today).ToList();

                // Separate new records and updates
                var newRecords = new List<CH_TankDipping>();
                var recordsToUpdate = new List<CH_TankDipping>();
                if (tankDippings.Count() > 0)
                {
                    long TankDippingId= GetNewTankDippingId();
                    foreach (var record in tankDippings)
                    {
                        var existingRecord = existingRecords.FirstOrDefault(x => x.CompositionTypeId == record.CompositionTypeId);
                        if (existingRecord != null)
                        {
                            // Update existing record
                            existingRecord.Opening = record.Opening;
                            recordsToUpdate.Add(existingRecord);
                            _oAPIPostResponse.Status = 201;
                            _oAPIPostResponse.Message = "Records Updated Successfully.";
                        }
                        else
                        {
                            // Assign a new ID to the new record
                            record.TankDippingId = TankDippingId;// GetNewTankDippingId();
                            record.TankDippingDate = today;
                            newRecords.Add(record);
                            TankDippingId++;
                            _oAPIPostResponse.Status = 200;
                            _oAPIPostResponse.Message = "Records Save Successfully.";
                        }
                    }
                    if (newRecords.Any())
                    {
                        _context.CH_TankDipping.AddRange(newRecords);
                    }

                    if (recordsToUpdate.Any())
                    {
                        _context.CH_TankDipping.UpdateRange(recordsToUpdate);
                    }
                    _context.SaveChanges();
                }
                else
                {
                    _oAPIPostResponse.Status = 404;
                    _oAPIPostResponse.Message = "Records Not Saved.";
                }
                return Ok(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("TankDippingList")]
        public IActionResult TankDippingList([FromBody] CH_TankDippingSearch _search)
        {
            try
            {
                IQueryable<CH_ViewTankDipping> query = _context.CH_ViewTankDipping;

                if (_search.CompositionTypeId > 0)
                    query = query.Where(x => x.CompositionTypeId == _search.CompositionTypeId);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.TankDippingDate >= (_search.DateFrom) && x.TankDippingDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.TankDippingDate == (_search.DateFrom));

                query = query.OrderByDescending(x => x.TankDippingDate);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize);
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetDippingReport")]
        public IActionResult GetDippingReport([FromBody] CH_TankDippingSearch _search)
        {
            try
            {
                IQueryable<CH_ViewDippingReport> query = _context.CH_ViewDippingReport;
                if (_search.CompositionTypeId > 0)
                    query = query.Where(x => x.CompositionTypeId == _search.CompositionTypeId);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.BatchDate >= _search.DateFrom && x.BatchDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.BatchDate == (_search.DateFrom));
                query = query.OrderBy(x => x.BatchDate);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingTankDipping = _context.CH_TankDipping.Where(x => x.TankDippingId == id).FirstOrDefault<CH_TankDipping>();
                if (existingTankDipping != null)
                {
                    _context.CH_TankDipping.Remove(existingTankDipping);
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

