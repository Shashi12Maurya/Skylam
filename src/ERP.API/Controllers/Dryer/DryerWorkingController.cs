using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;

namespace ERP.Api
{
	[Route("api/[controller]")]
	public class DryerWorkingController : ControllerBase
	{
		DBContext _context;
		IMemoryCache _memoryCache;

		public DryerWorkingController(IMemoryCache memoryCache, DBContext context)
		{
			_memoryCache = memoryCache;
			_context = context;
			_context.Database.SetCommandTimeout(360);
		}
        [HttpGet]
        [Route("DryerPlanNOList")]
        public IActionResult DryerPlanNOList()
        {
            try
            {
                object PlanoList;
                //PlanoList = _context.ViewDryerPlanForDryerEntry.Where(x=> x.BalForDryerEntry > 0)
                //                                .OrderBy(c => c.DryerPlanNo)
                //                                .Select(x => new { Id = x.DryerPlanMasterId, Value = x.DryerPlanNo }).ToList();
                PlanoList = _context.ViewDryerPlanForDryerEntryChild.Where(x => x.BalForDryerEntryChild > 0).Select(x => new { Id = x.DryerPlanMasterId, Value = x.DryerPlanNo }).Distinct();
                return Ok(PlanoList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetDryerDailyEntryNo")]
        public IActionResult GetDryerDailyEntryNo([FromBody] TblDryerDailyEntryMaster _oTblDryerDailyEntryMaster)
        {
            TblDryerDailyEntryMaster _TblDryerDailyEntryMaster = new TblDryerDailyEntryMaster();
            _TblDryerDailyEntryMaster = NewDryerEntryNo(_oTblDryerDailyEntryMaster);
            return Ok(_TblDryerDailyEntryMaster);
        }

        public TblDryerDailyEntryMaster NewDryerEntryNo(TblDryerDailyEntryMaster _oTblDryerDailyEntryMaster)
        {
            TblDryerDailyEntryMaster _lastTblDryerDailyEntryMaster = new TblDryerDailyEntryMaster();

            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oTblDryerDailyEntryMaster.DryerDailyEnteryDate));

                int SerialNo = 0;
                TblDryerDailyEntryMaster lastOrderSerial = _context.TblDryerDailyEntryMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                SerialNo = (lastOrderSerial == null ? 0 : lastOrderSerial.SNo) + 1;

                String DryerEnteryNo = "DR/" + session + "/";

                switch (3)
                {
                    case 3:
                        DryerEnteryNo += string.Format("{0:000}", SerialNo);
                        break;
                    default:
                }
                _lastTblDryerDailyEntryMaster.DryerEnteryNo = DryerEnteryNo;
                _lastTblDryerDailyEntryMaster.SNo = SerialNo;
                _lastTblDryerDailyEntryMaster.SessionYear = session;

            }
            catch (Exception ex)
            {

            }
            return _lastTblDryerDailyEntryMaster;
        }
        [HttpGet]
        [Route("DryerPlanDetails/{dryerPlanMasterId}")]
        public IActionResult DryerPlanDetails(long dryerPlanMasterId)
        {
            try
            {
                //var PlanId = _context.TblDryerDailyEntryChild.Select(x => x.DryerPlanChildId).ToList();
                var result = _context.ViewDryerPlanForDryerEntryChild.Where(x => x.DryerPlanMasterId == dryerPlanMasterId && x.BalForDryerEntryChild > 0).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        public long GetDryerDailyEnteryMasterId()
        {

            long DryerDailyEnteryMasterId = 0;
            var last = _context.TblDryerDailyEntryMaster.OrderBy(x => x.DryerDailyEnteryMasterId).LastOrDefault();
            DryerDailyEnteryMasterId = (last == null ? 0 : last.DryerDailyEnteryMasterId) + 1;
            return DryerDailyEnteryMasterId;
        }


        public long GetDryerDailyEnteryChildId()
        {
            long DryerDailyEnteryChildId = 0;
            var lastRecipeChild = _context.TblDryerDailyEntryChild.OrderBy(x => x.DryerDailyEnteryChildId).LastOrDefault();
            DryerDailyEnteryChildId = (lastRecipeChild == null ? 0 : lastRecipeChild.DryerDailyEnteryChildId) + 1;
            return DryerDailyEnteryChildId;
        }

        [HttpPost]
        public IActionResult Post([FromBody] TblDryerDailyEntryMaster value)
        {
            try
            {
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                long DryerDailyEnteryMasterId = GetDryerDailyEnteryMasterId();
                value.DryerDailyEnteryMasterId = DryerDailyEnteryMasterId;
                List<TblDryerDailyEntryChild> newChildEntries = new List<TblDryerDailyEntryChild>();
                long DryerDailyEnteryChildId = GetDryerDailyEnteryChildId();
                TblDryerDailyEntryMaster _OTblDryerDailyEntryMaster = NewDryerEntryNo(value);
                value.SNo = _OTblDryerDailyEntryMaster.SNo;
                value.SessionYear = _OTblDryerDailyEntryMaster.SessionYear;
                value.DryerEnteryNo = _OTblDryerDailyEntryMaster.DryerEnteryNo;

                foreach (var childItem in value.TblDryerDailyEntryChild)
                {

                    TblDryerDailyEntryChild _oTblDryerDailyEnteryChild = new TblDryerDailyEntryChild
                    {
                        DryerDailyEnteryChildId = DryerDailyEnteryChildId,
                        DryerDailyEnteryMasterId = DryerDailyEnteryMasterId,
                        MasterCode = childItem.MasterCode,
                        NoOfSheets = childItem.NoOfSheets,
                        Remarks = childItem.Remarks,
                        OrderID = childItem.OrderID,
                        ItemID = childItem.ItemID,
                        DryerPlanChildId = childItem.DryerPlanChildId,
                        Roll = childItem.Roll,
                        RackID = childItem.RackID,
                        RCId = childItem.RCId,
                    };
                    DryerDailyEnteryChildId++;
                    newChildEntries.Add(_oTblDryerDailyEnteryChild);
                }
                value.TblDryerDailyEntryChild = newChildEntries;
                _context.TblDryerDailyEntryMaster.Add(value);
                _context.SaveChanges();
                _OAPIPostResponse.Message = "Record Save successfully!!";
                _OAPIPostResponse.Status = 200;
                return Ok(_OAPIPostResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("DryerDailyEntryList")]
        public IActionResult DryerDailyEntryList([FromBody] DryerDailySearch _osearch)
        {
            try
            {
                IQueryable<ViewDryerDailyEntryMasterList> query = _context.ViewDryerDailyEntryMasterList;

                if (!string.IsNullOrEmpty(_osearch.DryerEnteryNo))
                    query = query.Where(x => x.DryerEnteryNo.Contains(_osearch.DryerEnteryNo));
                if (!string.IsNullOrEmpty(_osearch.DryerPlanNo))
                    query = query.Where(x => x.DryerPlanNo.Contains(_osearch.DryerPlanNo));

                if (_osearch.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _osearch.ShiftId);

                if (_osearch.DryerTypeId > 0)
                    query = query.Where(x => x.DryerTypeId == _osearch.DryerTypeId);

                if (_osearch.ChkDryerDailyEnteryDateFromInt == 1 && _osearch.ChkDryerDailyEnteryDateToInt == 1)
                    query = query.Where(x => x.DryerDailyEnteryDate.Date >= (_osearch.DryerDailyEnteryDateFrom) && x.DryerDailyEnteryDate.Date <= _osearch.DryerDailyEnteryDateTo);
                if (_osearch.ChkDryerDailyEnteryDateFromInt == 1 && _osearch.ChkDryerDailyEnteryDateToInt == 0)
                    query = query.Where(x => x.DryerDailyEnteryDate.Date == (_osearch.DryerDailyEnteryDateFrom));

                query = query.OrderByDescending(x => x.SNo).ThenBy(x => x.DryerDailyEnteryDate);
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
        [Route("DryerEntryDetailsList/{dryerDailyEnteryMasterId}")]
        public IActionResult DryerEntryDetailsList(long dryerDailyEnteryMasterId)
        {
            try
            {
                return Ok(_context.ViewDryerDailyEntryDetails.Where(x => x.DryerDailyEnteryMasterId == dryerDailyEnteryMasterId).ToList());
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
                var existing = _context.TblDryerDailyEntryMaster
                       .Where(x => x.DryerDailyEnteryMasterId == id)
                       .Include(x => x.TblDryerDailyEntryChild)
                       .SingleOrDefault();
                if (existing != null)
                {
                    _context.TblDryerDailyEntryMaster.Remove(existing);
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
        [HttpPost]
        [Route("AcRoomStockList")]
        public IActionResult AcRoomStockList([FromBody] DryerDailySearch _osearch)
        {
            try
            {
                //IQueryable<ViewACRoomStock> query = _context.ViewACRoomStock.Where(x => x.ACRoomStock > 0);
                IQueryable<ViewACRoomStock> query = _context.ViewACRoomStock;

                if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode == _osearch.MasterCode);

                query = query.OrderByDescending(x => x.MasterCode);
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


        [HttpPost]
        [Route("DryerDailyMasterCodeList")]
        public IActionResult DryerDailyMasterCodeList([FromBody] DryerDailySearch _osearch)
        {
            try
            {
                IQueryable<ViewDryerDailyEntryDetails> query = _context.ViewDryerDailyEntryDetails;

                if (!string.IsNullOrEmpty(_osearch.DryerEnteryNo))
                    query = query.Where(x => x.DryerEnteryNo.Contains(_osearch.DryerEnteryNo));
                if (!string.IsNullOrEmpty(_osearch.DryerPlanNo))
                    query = query.Where(x => x.DryerPlanNo.Contains(_osearch.DryerPlanNo));

                if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode == _osearch.MasterCode);

                if (_osearch.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _osearch.ShiftId);
                if (_osearch.ChkDryerDailyEnteryDateFromInt == 1 && _osearch.ChkDryerDailyEnteryDateToInt == 1)
                    query = query.Where(x => x.DryerDailyEnteryDate.Date >= (_osearch.DryerDailyEnteryDateFrom) && x.DryerDailyEnteryDate.Date <= _osearch.DryerDailyEnteryDateTo);
                if (_osearch.ChkDryerDailyEnteryDateFromInt == 1 && _osearch.ChkDryerDailyEnteryDateToInt == 0)
                    query = query.Where(x => x.DryerDailyEnteryDate.Date == (_osearch.DryerDailyEnteryDateFrom));

                query = query.OrderByDescending(x => x.SNo).ThenBy(x => x.DryerDailyEnteryDate);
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
    }
}
