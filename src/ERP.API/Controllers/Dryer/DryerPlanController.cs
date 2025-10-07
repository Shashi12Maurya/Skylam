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
    public class DryerPlanController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public DryerPlanController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpGet]
        [Route("GetDryerType")]
        public IActionResult GetDryerType()
        {
            try
            {
                var tissueorbarrier = _context.TblDryerType
                                             .OrderBy(c => c.DryerTypeId)
                                             .Select(x => new { Id = x.DryerTypeId, Value = x.DryerType }).ToList();
                return Ok(tissueorbarrier);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetDryerPlanNo")]
        public IActionResult GetDryerPlanNo([FromBody] TblDryerPlanMaster _oTblDryerPlanMaster)
        {
            TblDryerPlanMaster _TblDryerPlanMaster = new TblDryerPlanMaster();
            _TblDryerPlanMaster = NewDryerEntryNo(_oTblDryerPlanMaster);
            return Ok(_TblDryerPlanMaster);
        }

        public TblDryerPlanMaster NewDryerEntryNo(TblDryerPlanMaster _oTblDryerPlanMaster)
        {

            TblDryerPlanMaster _lastTblDryerPlanMaster = new TblDryerPlanMaster();

            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oTblDryerPlanMaster.DryerPlanDate));

                int SerialNo = 0;
                TblDryerPlanMaster lastOrderSerial = _context.TblDryerPlanMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                SerialNo = (lastOrderSerial == null ? 0 : lastOrderSerial.SNo) + 1;

                String DryerPlanNo = "DP/" + session + "/";

                switch (3)
                {
                    case 3:
                        DryerPlanNo += string.Format("{0:000}", SerialNo);
                        break;
                    default:
                }
                _lastTblDryerPlanMaster.DryerPlanNo = DryerPlanNo;
                _lastTblDryerPlanMaster.SNo = SerialNo;
                _lastTblDryerPlanMaster.SessionYear = session;

            }
            catch (Exception ex)
            {

            }
            return _lastTblDryerPlanMaster;
        }

        [HttpPost]
        [Route("DryerPlan")]
        public IActionResult DryerPlan([FromBody] DryerSearch _search)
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
        [Route("GetRCList")]
        public IActionResult GetRCList()
        {
            try
            {
                var tissueorbarrier = _context.TblRC
                                             .OrderBy(c => c.RCName)
                                             .Select(x => new { Id = x.RCId, Value = x.RCName }).ToList();
                return Ok(tissueorbarrier);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        public long GetNewDryerPlanMasterId()
        {

            long DryerPlanMasterId = 0;
            var last = _context.TblDryerPlanMaster.OrderBy(x => x.DryerPlanMasterId).LastOrDefault();
            DryerPlanMasterId = (last == null ? 0 : last.DryerPlanMasterId) + 1;
            return DryerPlanMasterId;
        }


        public long GetNewDryerPlanChildIdId()
        {
            long DryerPlanChildId = 0;
            var lastRecipeChild = _context.TblDryerPlanChild.OrderBy(x => x.DryerPlanChildId).LastOrDefault();
            DryerPlanChildId = (lastRecipeChild == null ? 0 : lastRecipeChild.DryerPlanChildId) + 1;
            return DryerPlanChildId;
        }

        [HttpPost]
        public IActionResult Post([FromBody] TblDryerPlanMaster value)
        {
            try
            {
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                long DryerPlanMasterId = GetNewDryerPlanMasterId();
                value.DryerPlanMasterId = DryerPlanMasterId;
                List<TblDryerPlanChild> newChildEntries = new List<TblDryerPlanChild>();
                long DryerPlanChildId = GetNewDryerPlanChildIdId();
                TblDryerPlanMaster _OTblDryerPlanMaster = NewDryerEntryNo(value);
                value.SNo = _OTblDryerPlanMaster.SNo;
                value.SessionYear = _OTblDryerPlanMaster.SessionYear;
                value.DryerPlanNo = _OTblDryerPlanMaster.DryerPlanNo;

                foreach (var childItem in value.TblDryerPlanChild)
                {

                    TblDryerPlanChild _oTblDryerPlanChild = new TblDryerPlanChild
                    {
                        DryerPlanChildId = DryerPlanChildId,
                        DryerPlanMasterId = DryerPlanMasterId,
                        MasterCode = childItem.MasterCode,
                        NoOfSheets = childItem.NoOfSheets,
                        Remarks = childItem.Remarks,
                        OrderID = childItem.OrderID,
                        ItemID = childItem.ItemID,
                        RCId = childItem.RCId,

                    };
                    DryerPlanChildId++;
                    newChildEntries.Add(_oTblDryerPlanChild);
                }
                value.TblDryerPlanChild = newChildEntries;
                _context.TblDryerPlanMaster.Add(value);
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
        [Route("DryerPlanList")]
        public IActionResult DryerPlanList([FromBody] DryerSearch _search)
        {
            try
            {
                IQueryable<ViewDryerPlanMasterList> query = _context.ViewDryerPlanMasterList;
                if (_search.DryerTypeId > 0)
                    query = query.Where(x => x.DryerTypeId == _search.DryerTypeId);

                if (_search.UserId > 0)
                    query = query.Where(x => x.UserID == _search.UserId);

                if (!string.IsNullOrEmpty(_search.DryerPlanNo))
                    query = query.Where(x => x.DryerPlanNo.Contains(_search.DryerPlanNo));

                //if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                //    query = query.Where(x => x.MasterCode == _search.MasterCode);

                if (_search.ChkDryerPlanDateFromInt == 1 && _search.ChkDryerPlanDateToInt == 1)
                    query = query.Where(x => x.EntryDate.Date >= (_search.DryerPlanDateFrom) && x.EntryDate.Date <= _search.DryerPlanDateTo);
                if (_search.ChkDryerPlanDateFromInt == 1 && _search.ChkDryerPlanDateToInt == 0)
                    query = query.Where(x => x.DryerPlanDate.Date == (_search.DryerPlanDateFrom));


                query = query.OrderByDescending(x => x.DryerPlanNo);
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
                var existing = _context.TblDryerPlanMaster
                       .Where(x => x.DryerPlanMasterId == id)
                       .Include(x => x.TblDryerPlanChild)
                       .SingleOrDefault();
                if (existing != null)
                {
                    _context.TblDryerPlanMaster.Remove(existing);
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
        [Route("DryerPlanDetailsList/{dryerPlanMasterId}")]
        public IActionResult DryerPlanDetailsList(long dryerPlanMasterId)
        {
            try
            {
                return Ok(_context.ViewDryerPlanDetails.Where(x => x.DryerPlanMasterId == dryerPlanMasterId).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetDryerPlanDetailsForPrint/{id}")]
        public IActionResult GetDryerPlanDetailsForPrint(long id)
        {
            try
            {
                return Ok((_context.ViewDryerPlanPrint.Where(x => x.DryerPlanMasterId == id)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
