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
    public class KraftPaperCuttingPlanController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public KraftPaperCuttingPlanController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        //[HttpPost]
        //[Route("GetKraftPlanNo")]
        //public IActionResult GetKraftPlanNo([FromBody] TblKraftPaperCuttingPlanMaster _oTblKraftPaperCuttingPlanMaster)
        //{
        //    TblKraftPaperCuttingPlanMaster _TblKraftPaperCuttingPlanMaster = new TblKraftPaperCuttingPlanMaster();
        //    _TblKraftPaperCuttingPlanMaster = NewKraftPaperCuttingPlanNo(_oTblKraftPaperCuttingPlanMaster);
        //    return Ok(_TblKraftPaperCuttingPlanMaster);
        //}

        //public TblKraftPaperCuttingPlanMaster NewKraftPaperCuttingPlanNo(TblKraftPaperCuttingPlanMaster _oTblKraftPaperCuttingPlanMaster)
        //{

        //    TblKraftPaperCuttingPlanMaster _lastTblKraftPaperCuttingPlanMaster = new TblKraftPaperCuttingPlanMaster();

        //    try
        //    {
        //        string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oTblKraftPaperCuttingPlanMaster.KraftPaperCuttingPlanDate));

        //        int SerialNo = 0;
        //        TblKraftPaperCuttingPlanMaster lastOrderSerial = _context.TblKraftPaperCuttingPlanMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
        //        SerialNo = (lastOrderSerial == null ? 0 : lastOrderSerial.SNo) + 1;

        //        String DryerPlanNo = "K/" + session + "/";

        //        switch (3)
        //        {
        //            case 3:
        //                DryerPlanNo += string.Format("{0:000}", SerialNo);
        //                break;
        //            default:
        //        }
        //        _lastTblKraftPaperCuttingPlanMaster.KraftPaperCuttingPlanNo = DryerPlanNo;
        //        _lastTblKraftPaperCuttingPlanMaster.SNo = SerialNo;
        //        _lastTblKraftPaperCuttingPlanMaster.SessionYear = session;

        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return _lastTblKraftPaperCuttingPlanMaster;
        //}


        //[HttpPost]
        //public IActionResult Post([FromBody] TblKraftPaperCuttingPlanMaster value)
        //{
        //    try
        //    {
        //        APIPostResponse _OAPIPostResponse = new APIPostResponse();
        //        TblKraftPaperCuttingPlanMaster _oTblKPCPlanMaster = NewKraftPaperCuttingPlanNo(value);
        //        value.SNo = _oTblKPCPlanMaster.SNo;
        //        value.SessionYear = _oTblKPCPlanMaster.SessionYear;
        //        value.KraftPaperCuttingPlanNo = _oTblKPCPlanMaster.KraftPaperCuttingPlanNo;
        //        _context.TblKraftPaperCuttingPlanMaster.Add(value);
        //        _context.SaveChanges();
        //        _OAPIPostResponse.Message = "Record Save";
        //        _OAPIPostResponse.Status = 200;
        //        return Ok(_OAPIPostResponse);
        //       }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpGet]
        [Route("GetKraftPlanNo")]
        public IActionResult GetKraftPlanNo()
        {
            try
            {
                string DisplayString = NewKraftPaperCuttingPlanNo();
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        private string NewKraftPaperCuttingPlanNo()
        {
            try
            {
                string sort_session = API.Helper.Create_Sort_Session();
                string session = API.Helper.Create_Session();
                long Serial = 0;
                var FirstRecord = _context.TblKraftPaperCuttingPlanMaster.OrderBy(x => x.KraftPaperCuttingPlanMasterId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "KraftPaperCuttingPlan").FirstOrDefault();
                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.TblKraftPaperCuttingPlanMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                    Serial = (LastRecord == null ? 0 : LastRecord.SNo) + 1;
                }
                String DisplayString = FormSettings.Prefix + "/" + sort_session + "/";

                switch (FormSettings.NoOfDigits)
                {
                    case 3:
                        DisplayString += string.Format("{0:000}", Serial);
                        break;
                    case 4:
                        DisplayString += string.Format("{0:0000}", Serial);
                        break;
                    case 5:
                        DisplayString += string.Format("{0:00000}", Serial);
                        break;
                    default:
                        break;
                }
                return DisplayString;
            }
            catch (Exception ex)
            {
                return ("Error:" + ex);
            }
        }


        private int NewSNo()
        {
            string session = API.Helper.Create_Session();
            int SerialNo = 0;
            var FirstRecord = _context.TblKraftPaperCuttingPlanMaster.OrderBy(x => x.KraftPaperCuttingPlanMasterId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "KraftPaperCuttingPlan").FirstOrDefault();
                SerialNo = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.TblKraftPaperCuttingPlanMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                SerialNo = (LastRecord == null ? 0 : LastRecord.SNo) + 1;
            }
            return SerialNo;
        }

        [HttpPost]
        public IActionResult Post([FromBody] TblKraftPaperCuttingPlanMaster value)
        {
            try
            {
                if (value == null)
                {
                    return BadRequest("Invalid data received.");
                }

                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                value.SNo = NewSNo();
                _context.TblKraftPaperCuttingPlanMaster.Add(value);
                _context.SaveChanges();
                _OAPIPostResponse.Message = "Record Saved Successfully";
                _OAPIPostResponse.Status = 200;

                return Ok(_OAPIPostResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error occurred while saving.",
                    Details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
        [Route("NewPlanMasterID")]
        public IActionResult NewPlanMasterID()
        {
            try
            {
                long orderid = 0;
                var lastOrder = _context.TblKraftPaperCuttingPlanMaster.OrderBy(x => x.KraftPaperCuttingPlanMasterId).LastOrDefault();
                orderid = (lastOrder == null ? 0 : lastOrder.KraftPaperCuttingPlanMasterId) + 1;
                return Ok(orderid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewPlanChildID")]
        public IActionResult NewPlanChildID()
        {
            try
            {
                long OrderChildID = 0;
                var lastOrderChild = _context.TblKraftPaperCuttingPlanChild.OrderBy(x => x.KraftPaperCuttingPlanChildId).LastOrDefault();
                OrderChildID = (lastOrderChild == null ? 0 : lastOrderChild.KraftPaperCuttingPlanChildId) + 1;
                return Ok(OrderChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("KraftPaperCuttingPlanList")]
        public IActionResult KraftPaperCuttingPlanList([FromBody] DryerSearch _search)
        {
            try
            {
                IQueryable<ViewKraftPaperCuttingPlanMaster> query = _context.ViewKraftPaperCuttingPlanMaster;
                if (_search.DryerTypeId > 0)
                    query = query.Where(x => x.DryerTypeId == _search.DryerTypeId);

                if (!string.IsNullOrEmpty(_search.KraftPaperCuttingPlanNo))
                    query = query.Where(x => x.KraftPaperCuttingPlanNo.Contains(_search.KraftPaperCuttingPlanNo));
                if (_search.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _search.ShiftId);
                if (_search.ChkKraftPaperCuttingPlanDateFromInt == 1 && _search.ChkKraftPaperCuttingPlanDateToInt == 1)
                    query = query.Where(x => x.EntryDate.Date >= (_search.KraftPaperCuttingPlanDateFrom) && x.EntryDate.Date <= _search.KraftPaperCuttingPlanDateTo);
                if (_search.ChkKraftPaperCuttingPlanDateFromInt == 1 && _search.ChkKraftPaperCuttingPlanDateToInt == 0)
                    query = query.Where(x => x.KraftPaperCuttingPlanDate.Date == (_search.KraftPaperCuttingPlanDateFrom));


                query = query.OrderByDescending(x => x.KraftPaperCuttingPlanNo);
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
                // Check if used in DailyCuttingEntry
                bool isUsed = _context.TblDailyCuttingEntryMaster
                    .Any(x => x.KraftPaperCuttingPlanMasterId == id);

                if (isUsed)
                {
                    return BadRequest("Cannot delete: Record is used in Daily Cutting Entry");
                }

                var existing = _context.TblKraftPaperCuttingPlanMaster
                       .Where(x => x.KraftPaperCuttingPlanMasterId == id)
                       .Include(x => x.TblKraftPaperCuttingPlanChild)
                       .SingleOrDefault();

                if (existing != null)
                {
                    _context.TblKraftPaperCuttingPlanMaster.Remove(existing);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return NotFound("Not Found");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("KPCuttingPlanDetailsList/{kraftPaperCuttingPlanMasterId}")]
        public IActionResult KPCuttingPlanDetailsList(long kraftPaperCuttingPlanMasterId)
        {
            try
            {
                return Ok(_context.ViewKraftPaperCuttingPlanDetails.Where(x => x.KraftPaperCuttingPlanMasterId == kraftPaperCuttingPlanMasterId).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

       
        [HttpGet]
        [Route("GetKraftPaperCuttingPlanList")]
        public IActionResult GetKraftPaperCuttingPlanList()
        {
            try
            {
                var kpcuttingplanno = _context.TblKraftPaperCuttingPlanMaster
                                             .OrderBy(c => c.KraftPaperCuttingPlanNo)
                                             .Select(x => new { Id = x.KraftPaperCuttingPlanMasterId, Value = x.KraftPaperCuttingPlanNo }).ToList();
                return Ok(kpcuttingplanno);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetKraftPaperCuttingPlanNoList")]
        public IActionResult GetKraftPaperCuttingPlanNoList()
        {
            try
            {
                var usedPlanIds = _context.TblDailyCuttingEntryMaster.Select(e => e.KraftPaperCuttingPlanMasterId).Distinct().ToList();

                
                var planList = _context.TblKraftPaperCuttingPlanMaster
                                       .Where(x => !usedPlanIds.Contains(x.KraftPaperCuttingPlanMasterId))
                                       .OrderBy(c => c.KraftPaperCuttingPlanNo).
                                       Select(x => new { Id = x.KraftPaperCuttingPlanMasterId,Value = x.KraftPaperCuttingPlanNo }) .ToList();

                return Ok(planList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }


    }
}
