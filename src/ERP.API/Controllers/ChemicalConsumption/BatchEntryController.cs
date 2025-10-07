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
    public class BatchEntryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public BatchEntryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetShiftList")]
        public IActionResult GetShiftList()
        {
            try
            {
                object Shift;
                Shift = _context.ShiftDetails
                                    .OrderBy(c => c.ShiftName)
                                    .Select(x => new { Id = x.ShiftId, Value = x.ShiftName }).ToList();
                return Ok(Shift);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetUserList")]
        public IActionResult GetUserList()
        {
            try
            {
                object userList;
                userList = _context.UserDetails.OrderBy(x => x.UserName)
                                         .Select(x => new { Id = x.UserId, Value = x.UserName }).ToList();
                return Ok(userList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBatchCompositionDetails/{compositiontypeid}")]
        public IActionResult GetBatchCompositionDetails(int compositiontypeid)
        {
            try
            {
                return Ok(_context.CH_ViewBatchComposition.Where(x=>x.CompositionTypeId == compositiontypeid).OrderBy(x => x.CompositionChildId).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("BatchNo")]
        public IActionResult BatchNo()
        {
            try
            {
                string DisplayString = NewNo();
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private string NewNo()
        {
            try
            {
                string sort_session = API.Helper.Create_Sort_Session();
                string session = API.Helper.Create_Session();
                long Serial = 0;
                var FirstRecord = _context.CH_BatchMaster.OrderBy(x => x.BatchMasterId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "Batch").FirstOrDefault();
                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.CH_BatchMaster.Where(x => x.SessionYear == session).OrderBy(x => x.BatchSNo).LastOrDefault();
                    Serial = (LastRecord == null ? 1000 : LastRecord.BatchSNo) + 1;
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

        private long NewBatchSNo()
        {
            string session = API.Helper.Create_Session();
            long SerialNo = 0;
            var FirstRecord = _context.CH_BatchMaster.OrderBy(x => x.BatchMasterId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "Batch").FirstOrDefault();
                SerialNo = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.CH_BatchMaster.Where(x => x.SessionYear == session).OrderBy(x => x.BatchSNo).LastOrDefault();
                SerialNo = (LastRecord == null ? 0 : LastRecord.BatchSNo) + 1;
            }
            return SerialNo;
        }

        [HttpGet]
        [Route("GetBatchNoList")]
        public IActionResult GetBatchNoList()
        {
            try
            {
                object batchno;
                batchno = _context.CH_BatchMaster.OrderBy(x => x.BatchNo)
                                         .Select(x => new { Id = x.BatchMasterId, Value = x.BatchNo }).ToList();
                return Ok(batchno);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBatchLotNo")]
        public IActionResult GetNewBatchLotNo()
        {
            try
            {
                long BatchLotNo = NewBatchLotNo();
                return Ok(BatchLotNo);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        public long NewBatchLotNo()
        {
            long BatchLotNo = 0;
            DateTime CurrDate = DateTime.Now.Date;
            var Hour = DateTime.Now.Hour;
            if (DateTime.Now.Hour < 8)
                CurrDate = DateTime.Now.Date.AddDays(-1);
            var lastPlan = _context.CH_BatchMaster
               .Where(x => x.BatchLotDate == CurrDate.Date )
               .OrderByDescending(x => x.BatchLotNo)
               .FirstOrDefault();
            BatchLotNo = (lastPlan?.BatchLotNo ?? 0) + 1;
            return BatchLotNo;
        }

        [HttpPost]
        public IActionResult Post([FromBody] CH_BatchMaster value)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                if (value != null)
                {                   
                    //Master Table Entry
                    long BatchMasterId = 0;
                    var lastBatchEntry = _context.CH_BatchMaster.OrderBy(x => x.BatchMasterId).LastOrDefault();
                    BatchMasterId = (lastBatchEntry == null ? 0 : lastBatchEntry.BatchMasterId) + 1;
                    value.BatchSNo = NewBatchSNo();
                    value.BatchNo = NewNo();
                    value.BatchLotNo = NewBatchLotNo();
                    if (DateTime.Now.Hour < 8)
                        value.BatchLotDate = DateTime.Now.Date.AddDays(-1);
                    else
                        value.BatchLotDate = DateTime.Now.Date;

                    //Child Table Entry
                    long BatchChildId = 0;
                    var lastBatchChildEntry = _context.CH_BatchChild.OrderBy(x => x.BatchChildId).LastOrDefault();
                    BatchChildId = (lastBatchChildEntry == null ? 0 : lastBatchChildEntry.BatchChildId) + 1;
                    value.BatchMasterId = BatchMasterId;
                    foreach (CH_BatchChild onerecord in value.CH_BatchChild)
                    {
                        onerecord.BatchChildId = BatchChildId;
                        onerecord.BatchMasterId = BatchMasterId;
                        BatchChildId++;
                    }
                    //Save Record
                    _context.CH_BatchMaster.Add(value);
                    _oAPIPostResponse.DocId = BatchMasterId;
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 200;
                    _oAPIPostResponse.Message = "Record Saved Successfully!";
                    _context.SaveChanges();
                }
                else
                {
                    _oAPIPostResponse.DocId = 0;
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 404;
                    _oAPIPostResponse.Message = "Record Not Saved!";
                }
                return Ok(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500,message = "API failed to get record from server. Try again." });
            }
        }

        [HttpPost]
        [Route("BatchEntryMasterList")]
        public IActionResult BatchEntryMasterList([FromBody] CH_BatchEntrySearch _search)
        {
            try
            {
                IQueryable<CH_ViewBatchMasterList> query = _context.CH_ViewBatchMasterList;

                if (_search.BatchMasterId > 0)
                    query = query.Where(x => x.BatchMasterId == _search.BatchMasterId);

                if (_search.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _search.ShiftId);

                if (_search.CompositionTypeId > 0)
                    query = query.Where(x => x.CompositionTypeId == _search.CompositionTypeId);

                if (_search.SupervisorId > 0)
                    query = query.Where(x => x.SupervisorId == _search.SupervisorId);

                if (_search.HelperId > 0)
                    query = query.Where(x => x.HelperId == _search.HelperId);

                if (_search.BatchLotNo > 0)
                    query = query.Where(x => x.BatchLotNo == _search.BatchLotNo);

                if (_search.PressId > 0)
                    query = query.Where(x => x.PressId == _search.PressId);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.BatchDate >= (_search.DateFrom) && x.BatchDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.BatchDate == (_search.DateFrom));

                query = query.OrderByDescending(x => x.BatchMasterId);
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
        [HttpGet]
        [Route("GetBatchDetails/{batchmasterid}")]
        public IActionResult GetBatchDetails(int batchmasterid)
        {
            try
            {
                return Ok(_context.CH_ViewBatchDetails.Where(x => x.BatchMasterId == batchmasterid).OrderBy(x => x.BatchChildId).ToList());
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
                var existingBatch = _context.CH_BatchMaster.Where(x => x.BatchMasterId == id).Include(x=>x.CH_BatchChild).FirstOrDefault<CH_BatchMaster>();
                if (existingBatch != null)
                {
                    _context.CH_BatchMaster.Remove(existingBatch);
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
        [Route("GetBatchReport")]
        public IActionResult GetBatchReport([FromBody] CH_BatchEntrySearch _search)
        {
            try
            {
                //IQueryable<CH_ViewBatchReport> query = _context.CH_ViewBatchReport;
                IQueryable<CH_ViewBatchDetails> query = _context.CH_ViewBatchDetails;
                if (_search.BatchMasterId > 0)
                    query = query.Where(x => x.BatchMasterId == _search.BatchMasterId);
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

        [HttpGet]
        [Route("GetSupervisorList")]
        public IActionResult GetSupervisorList()
        {
            try
            {
                object deptts;
                deptts = _context.ViewWorker.Where(x => x.WorkerProfileName == "Supervisor")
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


        [HttpGet]
        [Route("GetHelperList")]
        public IActionResult GetHelperList()
        {
            try
            {
                object deptts;
                deptts = _context.ViewWorker.Where(x => x.WorkerProfileName == "Helper")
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
