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
    public class IssueRMForSampleController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string session_year = "";

        public IssueRMForSampleController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            session_year = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetNewIssueRMSampleID")]

        public IActionResult GetNewIssueRMSampleID()
        {
            try
            {
                long IssueRMSampleMasterId = 0;
                var lastIssue = _context.IssueRMForSampleMaster.OrderBy(x => x.IssueRMSampleMasterId).LastOrDefault();
                IssueRMSampleMasterId = (lastIssue == null ? 0 : lastIssue.IssueRMSampleMasterId) + 1;
                return Ok(IssueRMSampleMasterId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("GetIssueRMSampleSerialNo")]
        //public IActionResult GetIssueRMSampleSerialNo()
        //{
        //    try
        //    {
        //        long SerialNo = 0;
        //        IssueRMForSampleMaster lastrecord = new IssueRMForSampleMaster();
        //        string session = API.Helper.Create_Session();
        //         lastrecord = _context.IssueRMForSampleMaster.OrderBy(x => x.IssueRMSampleSerialNo).Where(x => x.SessionYear == session).LastOrDefault();
        //        SerialNo = (lastrecord == null ? 0 : lastrecord.IssueRMSampleSerialNo) + 1;
        //        return Ok(SerialNo);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[Route("GetIssueRMSampleNo")]
        //public IActionResult GetIssueRMSampleNo()
        //{
        //    try
        //    {
        //        long SerialNo = 0;
        //        string session = API.Helper.Create_Session();
        //        var lastrecord = _context.IssueRMForSampleMaster.OrderBy(x => x.IssueRMSampleNo).Where(x => x.SessionYear == session).LastOrDefault();
        //        SerialNo = (lastrecord == null ? 0 : lastrecord.IssueRMSampleSerialNo) + 1;

        //        string str = "";
        //         str = "SBI/IRS/" + session_year + "/" + string.Format("{0:000}", SerialNo) + ""; 
        //        return Ok(str);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[HttpPost]
        //public IActionResult Post([FromBody]IssueRMForSampleMaster value)
        //{
        //    try
        //    {
        //        _context.IssueRMForSampleMaster.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpGet]
        [Route("GetNewIssueRMSampleChildID")]
        public IActionResult GetNewIssueRMSampleChildID()
        {
            try
            {
                long IssueRMSampleChildID = 0;
                var lastIssueRMForChild = _context.IssueRMForSampleChild.OrderBy(x => x.IssueRMSampleChildId).LastOrDefault();
                IssueRMSampleChildID = (lastIssueRMForChild == null ? 0 : lastIssueRMForChild.IssueRMSampleChildId) + 1;
                return Ok(IssueRMSampleChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private int NewIssueRMSampleSerialNo()
        {
            string session = API.Helper.Create_Session();
            var LastRecord = _context.IssueRMForSampleMaster.Where(x => x.SessionYear == session).OrderBy(x => x.IssueRMSampleSerialNo).LastOrDefault();
            int Serial = (LastRecord == null ? 0 : LastRecord.IssueRMSampleSerialNo) + 1;
            return Serial;
        }

        [HttpGet]
        [Route("GetIssueRMSampleSerialNo")]
        public IActionResult GetIssueRMSampleSerialNo()
        {
            try
            {
                long Serial = NewIssueRMSampleSerialNo();
                return Ok(Serial);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetIssueRMSampleNo")]
        public IActionResult GetIssueRMSampleNo()
        {
            try
            {
                string DisplayString = NewIssueRMSampleNO();
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private string NewIssueRMSampleNO()
        {
            string session = API.Helper.Create_Session();
            string sort_session = API.Helper.Create_Sort_Session();
            long Serial = 0;
            var FirstRecord = _context.IssueRMForSampleMaster.OrderBy(x => x.IssueRMSampleMasterId).FirstOrDefault();
            var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "IssueRMForSample").FirstOrDefault();

            if (FirstRecord == null)
            {
                Serial = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.IssueRMForSampleMaster.Where(x => x.SessionYear == session).OrderBy(x => x.IssueRMSampleSerialNo).LastOrDefault();
                Serial = (LastRecord == null ? 0 : LastRecord.IssueRMSampleSerialNo) + 1;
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

        [HttpPost]
        public IActionResult Post([FromBody] IssueRMForSampleMaster value)
        {
            try
            {
                value.IssueRMSampleSerialNo = NewIssueRMSampleSerialNo();
                value.IssueRMSampleNo = NewIssueRMSampleNO();

                _context.IssueRMForSampleMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetIssueRMSampleList")]
        public IActionResult GetIssueRMSampleList([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewIssueRMForSampleMaster> query = _context.ViewIssueRMForSampleMaster;
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Code.Contains(_search.RawMaterial) || x.Name.Contains(_search.RawMaterial));
                if (!string.IsNullOrEmpty(_search.Rack))
                    query = query.Where(x => x.RackNo.Contains(_search.Rack));
                if (!string.IsNullOrEmpty(_search.LotNo))
                    query = query.Where(x => x.LotNo.Contains(_search.LotNo));

                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierID);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.IssueRMSampleDate >= (_search.DateFrom) && x.IssueRMSampleDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.IssueRMSampleDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.IssueRMSampleDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.IssueRMSampleDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);

                query = query.OrderBy(x => x.IssueRMSampleMasterId);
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
        [Route("GetIssueRMSamplePrint/{id}")]
        public IQueryable<ViewIssueRMForSampleMaster> GetIssueRMSamplePrint(long id)
        {
            return _context.ViewIssueRMForSampleMaster.Where(x => x.IssueRMSampleMasterId == id).AsQueryable();
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(long id)
        {
            try
            {
                var existingIssueRm = _context.IssueRMForSampleMaster.Where(x => x.IssueRMSampleMasterId == id)
                      .Include(x => x.IssueRMForSampleChild)
                      .SingleOrDefault();

                if (existingIssueRm != null)
                {
                    _context.IssueRMForSampleMaster.Remove(existingIssueRm);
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

        //[Route("GetIssueRMSample/{id}")]
        //public IQueryable<ViewIssueRMForSampleMaster> GetIssueRMSample(long id)
        //{
        //    return _context.ViewIssueRMForSampleMaster.Where(x => x.FitemId == id).AsQueryable();
        //}
        [HttpPost]
        [Route("PostIssueRMForSampleReturn")]
        public IActionResult PostIssueRMForSampleReturn([FromBody] IssueRMForSampleReturn value)
        {
            try
            {
                long IssueRMSampleReturnID = 0;
                var lastIssueRMSampleReturnID = _context.IssueRMForSampleReturn.OrderBy(x => x.IssueRMForSampleReturnID).LastOrDefault();
                IssueRMSampleReturnID = (lastIssueRMSampleReturnID == null ? 0 : lastIssueRMSampleReturnID.IssueRMForSampleReturnID) + 1;
                value.IssueRMForSampleReturnID = IssueRMSampleReturnID;
                _context.IssueRMForSampleReturn.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetIssueRMSampleReturnList")]
        public IActionResult GetIssueRMSampleReturnList([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewIssueRMForSampleReturn> query = _context.ViewIssueRMForSampleReturn;
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Code.Contains(_search.RawMaterial));
                if (!string.IsNullOrEmpty(_search.Rack))
                    query = query.Where(x => x.RackNo.Contains(_search.Rack));
                if (!string.IsNullOrEmpty(_search.LotNo))
                    query = query.Where(x => x.LotNo.Contains(_search.LotNo));

                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierID);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.ReturnDate >= (_search.DateFrom) && x.ReturnDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.ReturnDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.ReturnDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.ReturnDate.Year == _search.YearName);
                query = query.OrderBy(x => x.IssueRMForSampleReturnId);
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
        [Route("GetIssueRMSample/{id}")]
        public IQueryable<ViewSampleRMForMaterialAnalysis> GetIssueRMSample(long id)
        {
            return _context.ViewSampleRMForMaterialAnalysis.Where(x => x.FitemId == id).AsQueryable();
        }
    }
}
