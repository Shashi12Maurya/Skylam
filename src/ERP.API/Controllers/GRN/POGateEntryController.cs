using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class POGateEntryController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        private object _configuration;

        public POGateEntryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpGet]
        public IQueryable<POGateEntryMaster> Get()
        {
            return _context.POGateEntryMaster.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.POGateEntryMaster.Where(x => x.POGateEntryMasterId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        public long GetNewPoGateEntryMasterID()
        {
            long POGateEntryMasterId = 0;
            var lastPOGateEntry = _context.POGateEntryMaster.OrderBy(x => x.POGateEntryMasterId).LastOrDefault();
            POGateEntryMasterId = (lastPOGateEntry == null ? 0 : lastPOGateEntry.POGateEntryMasterId) + 1;
            return POGateEntryMasterId;
        }

        public long GetPoGateEntryChildID()
        {
            long POGateEntryChildId = 0;
            var lastPOGateEntry = _context.POGateEntryChild.OrderBy(x => x.POGateEntryChildId).LastOrDefault();
            POGateEntryChildId = (lastPOGateEntry == null ? 0 : lastPOGateEntry.POGateEntryChildId) + 1;
            return POGateEntryChildId;
        }

        [HttpPost]
        [Route("GetNewGateEntryNo")]
        public IActionResult GetNewGateEntryNo([FromBody] POGateEntryMaster _oGRNMaster)
        {
            POGateEntryMaster _POGateEntryMaster = new POGateEntryMaster();
            _POGateEntryMaster = NewPONo(_oGRNMaster);
            return Ok(_POGateEntryMaster);
        }

        public POGateEntryMaster NewPONo(POGateEntryMaster _oPOGateEntryMaster)
        {
            POGateEntryMaster _lastPOGateEntryMaster = new POGateEntryMaster();
            POGateEntryMaster _ReturnPOGateEntryMaster = new POGateEntryMaster();
            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oPOGateEntryMaster.POGateEntryDate));
                _lastPOGateEntryMaster = _context.POGateEntryMaster.Where(x => x.SessionYear == session).OrderBy(x => x.POGateEntryDate).LastOrDefault();
                DateTime LastDateOfPO_AgainstSession = (_lastPOGateEntryMaster == null ? DateTime.Now.Date : _lastPOGateEntryMaster.POGateEntryDate);

                int SerialNo = 0;
                POGateEntryMaster lastPoSerial = _context.POGateEntryMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SerialNo).LastOrDefault();
                SerialNo = (lastPoSerial == null ? 0 : lastPoSerial.SerialNo) + 1;

                String POGateEntryNO = "POGE/";
              
                switch (3)
                {
                    case 3:
                        POGateEntryNO += string.Format("{0:000}", SerialNo);
                        break;                   
                    default:                        
                }
                POGateEntryNO += "/" + session;
                _ReturnPOGateEntryMaster.POGateEntryNO = POGateEntryNO;
                _ReturnPOGateEntryMaster.SerialNo = SerialNo;
                _ReturnPOGateEntryMaster.SessionYear = session;
            }
            catch (Exception ex)
            {

            }
            return _ReturnPOGateEntryMaster;
        }


        [HttpPost]
        public IActionResult Post([FromBody] POGateEntryMaster value)
        {
            try
            {
                var today = DateTime.Now.Date;
                string vehicleNo = value.VechileNO?.Trim();
                string ponos = value.PONOS?.Trim();

                var existingEntry = _context.POGateEntryMaster
                    .FirstOrDefault(x => x.VechileNO == vehicleNo && x.PONOS == ponos && x.POGateEntryDate == today);

                if (existingEntry != null)
                {
                    return Ok(new APIPostResponse
                    {
                        Message = "Duplicate entry: Same PO(s) with same Vehicle No already exist for today.",
                        Status = 409 // Conflict
                    });
                }

                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                POGateEntryMaster _POGateEntryMaster = NewPONo(value);

                value.SerialNo = _POGateEntryMaster.SerialNo;
                value.POGateEntryNO = _POGateEntryMaster.POGateEntryNO;
                value.SessionYear = _POGateEntryMaster.SessionYear;
                long POGateEntryMasterId = GetNewPoGateEntryMasterID();
                value.POGateEntryMasterId = POGateEntryMasterId;

                // Children
                List<POGateEntryChild> newChildEntries = new List<POGateEntryChild>();
                long POGateEntryChildId = GetPoGateEntryChildID();

                foreach (var childItem in value.POGateEntryChild)
                {
                    POGateEntryChild _oPoGateEntryChild = new POGateEntryChild
                    {
                        POGateEntryChildId = POGateEntryChildId++,
                        POGateEntryMasterId = POGateEntryMasterId,
                        POID = childItem.POID,
                        PONO = childItem.PONO
                    };
                    newChildEntries.Add(_oPoGateEntryChild);
                }

                // Files
                List<POGateEntryFile> _lstPOGateEntryFile = new List<POGateEntryFile>();
                foreach (var filedata in value.POGateEntryFile)
                {
                    POGateEntryFile _oPOGateEntryFile = new POGateEntryFile
                    {
                        POGateEntryId = POGateEntryMasterId,
                        POGateEntryFileId = filedata.POGateEntryFileId,
                        FileLocation = filedata.FileLocation,
                        FileName = filedata.FileName,
                        UploadDate = filedata.UploadDate,
                        UserId = filedata.UserId,
                        SessionYear = filedata.SessionYear
                    };
                    _lstPOGateEntryFile.Add(_oPOGateEntryFile);
                }

                // Assign to master object
                value.POGateEntryChild = newChildEntries;
                value.POGateEntryFile = _lstPOGateEntryFile;

                _context.POGateEntryMaster.Add(value);
                _context.SaveChanges();

                _OAPIPostResponse.Message = "Record saved successfully!";
                _OAPIPostResponse.Status = 200;
                return Ok(_OAPIPostResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
		[Route("GetPOGateid/{id}")]
		public IActionResult GetPOGateid(long id)
		{
			try
			{
				return Ok(_context.ViewPOMasterList.Where(x => x.POID == id).FirstOrDefault());
			}
			catch (Exception ex)
			{
				return Ok(ex.InnerException);
			}
		}

        [HttpPost]
        [Route("POGateEntryList")]
        public IActionResult POGateEntryList([FromBody] POGateEntrySearch _osearch)
        {
            try
            {
                IQueryable<ViewPOGateEntryMasterList> query = _context.ViewPOGateEntryMasterList;

                if (_osearch.SupplierId > 0)
                    query = query.Where(x => x.SupplierId == _osearch.SupplierId);

                if (!string.IsNullOrEmpty(_osearch.POGateEntryNO))
                    query = query.Where(x => x.POGateEntryNO.Contains(_osearch.POGateEntryNO));

                if (!string.IsNullOrEmpty(_osearch.PONO))
                    query = query.Where(x => x.PONOS.Contains(_osearch.PONO));
                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.POGateEntryDate >= (_osearch.DateFrom) && x.POGateEntryDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.POGateEntryDate == (_osearch.DateFrom));

                query = query.OrderByDescending(x => x.SerialNo).ThenBy(x => x.POGateEntryDate);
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
        [Route("GetNewPoGateEntryFileId")]
        public IActionResult GetNewPoGateEntryFileId()
        {
            long POGateEntryFileId = 0;
            var lastPOGateEntryFile = _context.POGateEntryFile.OrderBy(x => x.POGateEntryFileId).LastOrDefault();
            POGateEntryFileId = (lastPOGateEntryFile == null ? 0 : lastPOGateEntryFile.POGateEntryFileId) + 1;
            return Ok(POGateEntryFileId);
        }

        [HttpGet]
        [Route("GetPOGateEntryFilesList/{pogateentryid}")]
        public ActionResult GetPOGateEntryFilesList(long pogateentryid)
        {
            List<POGateEntryFile> _lstPCFiles = new List<POGateEntryFile>();
            try
            {
                _lstPCFiles = _context.POGateEntryFile.Where(x => x.POGateEntryId == pogateentryid).ToList();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
            return Ok(_lstPCFiles);
        }

        [HttpDelete]
        [Route("Delete/{id}")]

        public IActionResult Delete(int id)
        {
            try
            {
                var existing = _context.POGateEntryMaster
                       .Where(x => x.POGateEntryMasterId == id)
                       .Include(x => x.POGateEntryChild)
                       .SingleOrDefault();
                if (existing != null)
                {
                    _context.POGateEntryMaster.Remove(existing);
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
