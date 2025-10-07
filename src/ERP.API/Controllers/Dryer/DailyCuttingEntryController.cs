using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class DailyCuttingEntryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public DailyCuttingEntryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
       

        [HttpPost]
        [Route("GetCuttingEntryNo")]
        public IActionResult GetCuttingEntryNo([FromBody] TblDailyCuttingEntryMaster _oTblDailyCuttingEntryMaster)
        {
            TblDailyCuttingEntryMaster _TblDailyCuttingEntryMaster = new TblDailyCuttingEntryMaster();
            _TblDailyCuttingEntryMaster = NewCuttingEntryNo(_oTblDailyCuttingEntryMaster);
            return Ok(_TblDailyCuttingEntryMaster);
        }

        public TblDailyCuttingEntryMaster NewCuttingEntryNo(TblDailyCuttingEntryMaster _oTblDailyCuttingEntryMaster)
        {

            TblDailyCuttingEntryMaster _lastTblDailyCuttingEntryMaster = new TblDailyCuttingEntryMaster();

            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oTblDailyCuttingEntryMaster.DailyCuttingEntryDate));

                int SerialNo = 0;
                TblDailyCuttingEntryMaster lastOrderSerial = _context.TblDailyCuttingEntryMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                SerialNo = (lastOrderSerial == null ? 0 : lastOrderSerial.SNo) + 1;

                String CuttingPlanNo = "C/" + session + "/";

                switch (3)
                {
                    case 3:
						CuttingPlanNo += string.Format("{0:000}", SerialNo);
                        break;
                    default:
                }
				_lastTblDailyCuttingEntryMaster.CuttingEntryNo = CuttingPlanNo;
				_lastTblDailyCuttingEntryMaster.SNo = SerialNo;
				_lastTblDailyCuttingEntryMaster.SessionYear = session;

            }
            catch (Exception ex)
            {

            }
            return _lastTblDailyCuttingEntryMaster;
        }

        [HttpPost]
        [Route("DailyCuttingEntry")]
        public IActionResult DailyCuttingEntry([FromBody] DryerSearch _search)
        {
            try
            {
                IQueryable<ViewOrderForDryerPlan> query = _context.ViewOrderForDryerPlan;
                if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode == _search.MasterCode);
                query = query.OrderBy(x => x.MasterCode);
                return Ok(query);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetNewDailyPlanMasterId")]
        public long GetNewDailyPlanMasterId()
        {

            long CuttingPlanMasterId = 0;
            var last = _context.TblDailyCuttingEntryMaster.OrderBy(x => x.DailyCuttingEntryMasterId).LastOrDefault();
			CuttingPlanMasterId = (last == null ? 0 : last.DailyCuttingEntryMasterId) + 1;
            return CuttingPlanMasterId;
        }

        [HttpGet]
        [Route("GetNewDailyPlanChildId")]
        public long GetNewDailyPlanChildId()
        {
            long PlanChildId = 0;
            var lastRecipeChild = _context.TblDailyCuttingEntryChild.OrderBy(x => x.DailyCuttingEntryChildId).LastOrDefault();
          PlanChildId = (lastRecipeChild == null ? 0 : lastRecipeChild.DailyCuttingEntryChildId) + 1;
            return PlanChildId;
        }
        [HttpPost]
        public IActionResult Post([FromBody] TblDailyCuttingEntryMaster value)
        {
            try
            {
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                TblDailyCuttingEntryMaster _oTblCDPlanMaster = NewCuttingEntryNo(value);
                value.SNo = _oTblCDPlanMaster.SNo;
                value.SessionYear = _oTblCDPlanMaster.SessionYear;
                value.CuttingEntryNo = _oTblCDPlanMaster.CuttingEntryNo;
                _context.TblDailyCuttingEntryMaster.Add(value);
                _context.SaveChanges();
                _OAPIPostResponse.Message = "Record Save";
                _OAPIPostResponse.Status = 200;
                return Ok(_OAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("DailyCuttingEntryMasterList")]
        public IActionResult DailyCuttingEntryMasterList([FromBody] DryerSearch _search)
        {
            try
            {
                IQueryable<ViewDailyCuttingPlanMasterList> query = _context.ViewDailyCuttingPlanMasterList;
                if (_search.ShiftId> 0)
                    query = query.Where(x => x.ShiftId == _search.ShiftId);

                if (_search.KraftPaperCuttingPlanMasterId > 0)
                    query = query.Where(x => x.KraftPaperCuttingPlanMasterId == _search.KraftPaperCuttingPlanMasterId);

                if (!string.IsNullOrEmpty(_search.CuttingEntryNo))
                    query = query.Where(x => x.CuttingEntryNo.Contains(_search.CuttingEntryNo));

                if (!string.IsNullOrEmpty(_search.KraftPaperCuttingPlanNo))
                    query = query.Where(x => x.KraftPaperCuttingPlanNo == _search.KraftPaperCuttingPlanNo);

                if (_search.ChkDailyCuttingEntryDateFromInt == 1 && _search.ChkDailyCuttingEntryDateToInt == 1)
                    query = query.Where(x => x.DailyCuttingEntryDate.Date >= (_search.DailyCuttingPlanDate) && x.DailyCuttingEntryDate.Date <= _search.DailyCuttingEntryDateTo);
                if (_search.ChkDailyCuttingEntryDateFromInt == 1 && _search.ChkDailyCuttingEntryDateToInt == 0)
                    query = query.Where(x => x.DailyCuttingEntryDate.Date == (_search.DailyCuttingEntryDateFrom));


                query = query.OrderByDescending(x => x.DailyCuttingEntryMasterId);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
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
                var existing = _context.TblDailyCuttingEntryMaster
                       .Where(x => x.DailyCuttingEntryMasterId == id)
                       .Include(x => x.TblDailyCuttingEntryChild)
                       .SingleOrDefault();
                if (existing != null)
                {
                    _context.TblDailyCuttingEntryMaster.Remove(existing);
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
        [Route("GetKraftPaperCuttingChild/{KraftPaperCuttingPlanMasterId}")]
        public IActionResult GetKraftPaperCuttingChild(long KraftPaperCuttingPlanMasterId)
        {
            try
            {
                return Ok(_context.ViewKraftPaperCuttingChild.Where(x => x.KraftPaperCuttingPlanMasterId == KraftPaperCuttingPlanMasterId).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("DailyEntryDetailsList/{dailyCuttingEntryMasterId}")]
        public IActionResult DailyEntryDetailsList(long dailyCuttingEntryMasterId)
        {
            try
            {
                var result = _context.ViewDailyCuttingPlanList
                                     .Where(x => x.DailyCuttingEntryMasterId == dailyCuttingEntryMasterId)
                                     .ToList();

                if (result == null || result.Count == 0)
                {
                    return NotFound($"No records found for DailyCuttingEntryMasterId: {dailyCuttingEntryMasterId}");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Use StatusCode 500 for server error
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost]
        [Route("DailyCuttingEntryDetailsList")]
        public IActionResult DailyCuttingEntryDetailsList([FromBody] DryerSearch _search)
        {
            try
            {
                IQueryable<ViewDailyCuttingPlanList> query = _context.ViewDailyCuttingPlanList;
                if (_search.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _search.ShiftId);
                if (_search.KraftPaperId > 0)
                    query = query.Where(x => x.KraftPaperId == _search.KraftPaperId);

                if (_search.KraftPaperCuttingPlanMasterId > 0)
                    query = query.Where(x => x.KraftPaperCuttingPlanMasterId == _search.KraftPaperCuttingPlanMasterId);

                if (!string.IsNullOrEmpty(_search.CuttingEntryNo))
                    query = query.Where(x => x.CuttingEntryNo.Contains(_search.CuttingEntryNo));

                if (!string.IsNullOrEmpty(_search.RoleBatchNo))
                    query = query.Where(x => x.RoleBatchNo.Contains(_search.RoleBatchNo));
                if (!string.IsNullOrEmpty(_search.KraftPaperCuttingPlanNo))
                    query = query.Where(x => x.KraftPaperCuttingPlanNo == _search.KraftPaperCuttingPlanNo);

                if (_search.ChkDailyCuttingEntryDateFromInt == 1 && _search.ChkDailyCuttingEntryDateToInt == 1)
                    query = query.Where(x => x.DailyCuttingEntryDate.Date >= (_search.DailyCuttingPlanDate) && x.DailyCuttingEntryDate.Date <= _search.DailyCuttingEntryDateTo);
                if (_search.ChkDailyCuttingEntryDateFromInt == 1 && _search.ChkDailyCuttingEntryDateToInt == 0)
                    query = query.Where(x => x.DailyCuttingEntryDate.Date == (_search.DailyCuttingEntryDateFrom));


                query = query.OrderByDescending(x => x.DailyCuttingEntryMasterId);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckRoleBatchNo")]
       
        public IActionResult CheckRoleBatchNo(string value)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    var exists = _context.TblDailyCuttingEntryChild
                                         .Any(x => x.RoleBatchNo == value.Trim());

                    return Ok(exists ? 1 : 0); // Return integer 1 or 0
                }

                return Ok(0); // treat blank as not existing
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }


    }
}
