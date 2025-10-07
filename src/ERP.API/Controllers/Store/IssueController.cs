using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class IssueController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        string sort_session = "";
        UserTokenInfo _UserTokenInfo;
        public IssueController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<IssueMaster> Get()
        {
            return _context.IssueMaster.AsQueryable();
        }

        [HttpGet]
        [Route("{issueid}")]
        public IActionResult Get(long issueid)
        {
            try
            {
                return Ok(_context.IssueMaster.Where(x => x.IssueID == issueid).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetList")]
        public IActionResult GetList([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewIssueRMWP> query = _context.ViewIssueRMWP; //.Where(x => x.CancelStatus == 0)

                if (!string.IsNullOrEmpty(_search.IssueNo))
                    query = query.Where(x => x.IssueNo.Contains(_search.IssueNo));
                if (_search.IssueType > 0)
                    query = query.Where(x => x.IssueType == _search.IssueType);
                if (_search.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.CategoryID);
                if (_search.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.SubCategoryID);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial) || x.Code.Contains(_search.RawMaterial));
                if (!string.IsNullOrEmpty(_search.Rack))
                    query = query.Where(x => x.RackNo.Contains(_search.Rack));
                if (!string.IsNullOrEmpty(_search.WorkPlan))
                    query = query.Where(x => x.PlanNo.Contains(_search.WorkPlan));

                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierID);
                //if (_search.ContractorId > 0)
                //    query = query.Where(x => x.ContractorID == _search.ContractorId);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.IssueDate >= (_search.DateFrom) && x.IssueDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.IssueDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.IssueDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.IssueDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);

                if (!string.IsNullOrEmpty(_search.WPRequisitionNo))
                    query = query.Where(x => x.WPRequisitionNo.Contains(_search.WPRequisitionNo));

                query = query.OrderByDescending(x => x.IssueID).ThenBy(x => x.Code);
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
        [Route("GetNewIssueMasterID")]
        public IActionResult GetNewIssueMasterID()
        {
            try
            {
                long IssueID = 0;
                var lastissue = _context.IssueMaster.OrderBy(x => x.IssueID).LastOrDefault();
                IssueID = (lastissue == null ? 0 : lastissue.IssueID) + 1;
                return Ok(IssueID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewIssueChildID")]
        public IActionResult GetNewIssueChildID()
        {
            try
            {
                long IssueChildID = 0;
                var lastIssueChild = _context.IssueChild.OrderBy(x => x.IssueChildID).LastOrDefault();
                IssueChildID = (lastIssueChild == null ? 0 : lastIssueChild.IssueChildID) + 1;
                return Ok(IssueChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("GetNewIssueSerial")]
        //public IActionResult GetNewIssueSerial()
        //{
        //    try
        //    {
        //        long IssueSerialNo = 0;
        //        var lastIssue = _context.IssueMaster.OrderBy(x => x.IssueSNo).LastOrDefault();
        //        IssueSerialNo = (lastIssue == null ? 0 : lastIssue.IssueSNo) + 1;
        //        return Ok(IssueSerialNo);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetNewIssueSerial")]
        public IActionResult GetNewIssueSerial()
        {
            try
            {
                long Serial = NewIssueSerial();
                return Ok(Serial);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewIssueNO")]
        public IActionResult GetNewIssueNO()
        {
            try
            {
                string DisplayString = NewIssueNO();
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private long NewIssueSerial()
        {
            long Serial = 0;
            var LastRecord = _context.IssueMaster.Where(x => x.SessionYear == sort_session).OrderBy(x => x.IssueSNo).LastOrDefault();
            Serial = (LastRecord == null ? 0 : LastRecord.IssueSNo) + 1;
            return Serial;

            //long IssueSNo = _context.IssueMaster.Where(x => x.SessionYear == sort_session).Max(x => x.IssueSNo);
            //IssueSNo++;
            //return IssueSNo;
        }

        private string NewIssueNO()
        {
            string sort_session = API.Helper.Create_Sort_Session();
            long Serial = 0;
            var FirstRecord = _context.IssueMaster.OrderBy(x => x.IssueID).FirstOrDefault();
            var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "IssueRMWP").FirstOrDefault();

            if (FirstRecord == null)
            {
                Serial = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.IssueMaster.Where(x => x.SessionYear == sort_session).OrderBy(x => x.IssueSNo).LastOrDefault();
                Serial = (LastRecord == null ? 0 : LastRecord.IssueSNo) + 1;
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
        public IActionResult Post([FromBody] IssueMaster value)
        {
            try
            {
                value.IssueSNo = NewIssueSerial();
                value.IssueNo = NewIssueNO();

                _context.IssueMaster.Add(value);
                _context.SaveChanges();

                var obj = _context.ProcessExecutionMaster.Where(x => x.PRMasterId == value.PRMasterId).FirstOrDefault();
                if (obj != null)
                {
                    obj.IsRMIssue = 1;
                    _context.ProcessExecutionMaster.Update(obj);
                    _context.SaveChanges();
                }

                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRackListFromRitemNSupplierid/{ritemid}/{supplierid}")]
        public IActionResult GetRackListFromRitemNSupplierid(long ritemid, long supplierid)
        {
            try
            {
                //var racklist = _context.ViewOpStockDetails.Where(x => x.RitemID == ritemid && x.SupplierID == supplierid)
                //    .OrderBy(x => x.RackID).Select(x => new { Id = x.RackID, Value = x.RackNo });
                //return Ok(racklist);

                var racklist = _context.ViewRMStockRackWise.Where(x => x.RItem_Id == ritemid && x.SupplierId == supplierid)
                    .OrderBy(x => x.RackId)
                    .Select(x => new { Id = x.RackId, Value = x.RackNo + " " + x.Remark })
                    .Distinct();

                return Ok(racklist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("PutIssueStatus/{issueid}")]
        public IActionResult PutIssueStatus(long issueid)
        {
            try
            {
                var existingIssue = _context.IssueMaster.Find(issueid);
                existingIssue.CancelStatus = 1;
                _context.IssueMaster.Update(existingIssue);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRMIssuePrint/{id}")]
        public IQueryable<ViewIssueRMWP> GetRMIssuePrint(long id)
        {
            return _context.ViewIssueRMWP.Where(x => x.IssueID == id).AsQueryable();
        }

        [HttpPost]
        [Route("PostReturn")]
        public IActionResult PostReturn([FromBody] ReturnRMWP value)
        {
            try
            {
                _context.ReturnRMWP.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewReturnID")]
        public IActionResult GetNewReturnID()
        {
            try
            {
                long id = 0;
                var record = _context.ReturnRMWP.OrderBy(x => x.ReturnRMWPID).LastOrDefault();
                id = (record == null ? 0 : record.ReturnRMWPID) + 1;
                return Ok(id);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetReturnRMWP/{PlanId}")]
        public IActionResult GetReturnRMWP(long PlanId)
        {
            try
            {
                return Ok(_context.ViewReturnRMWP.Where(x => x.PlanId == PlanId).OrderBy(x => x.ReturnRMWPID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("GetReturnRMWP")]
        //public IActionResult GetReturnRMWP(string search)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(search))
        //            return Ok(_context.ViewReturnRMWP.OrderBy(x => x.ReturnRMWPID));
        //        else
        //            return Ok(_context.ViewReturnRMWP.Where(x => x.PlanNo.Contains(search) || x.Full_Name.Contains(search) || x.SubCategoryName.Contains(search) || x.SupplierName.Contains(search)).OrderBy(x => x.ReturnRMWPID));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("GetReturnRMWP")]
        public IActionResult GetReturnRMWP([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewReturnRMWP> query = _context.ViewReturnRMWP;

                if (_search.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.CategoryID);
                if (_search.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.SubCategoryID);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial) || x.Code.Contains(_search.RawMaterial));
                if (!string.IsNullOrEmpty(_search.Rack))
                    query = query.Where(x => x.RackNo.Contains(_search.Rack));
                if (!string.IsNullOrEmpty(_search.WorkPlan))
                    query = query.Where(x => x.PlanNo.Contains(_search.WorkPlan));

                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierID);
                //if (obj.ContractorId > 0)
                //    query = query.Where(x => x.ContractorID == obj.ContractorId);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.ReturnDate >= (_search.DateFrom) && x.ReturnDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.ReturnDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.ReturnDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.ReturnDate.Year == _search.YearName);
                //if (obj.Session_Year != "-- Select --")
                //    query = query.Where(x => x.SessionYear == obj.Session_Year);

                query = query.OrderBy(x => x.ReturnRMWPID);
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
        // request RM
        [Route("GetNewReqRMNo")]
        public IActionResult GetNewReqRMNo()
        {
            try
            {
                long SerialNo = 0;
                var last = _context.RequestRM.OrderBy(x => x.ReqRMSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (last == null ? 0 : last.ReqRMSNo) + 1;

                String str = "LMI/REQ/" + sort_session + "/" + string.Format("{0:0000}", SerialNo);
                return Ok(str);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostRequestRM")]
        public IActionResult PostRequestRM([FromBody] RequestRM value)
        {
            try
            {
                long masterid = 0;
                var record = _context.RequestRM.OrderBy(x => x.ReqRMId).LastOrDefault();
                masterid = (record == null ? 0 : record.ReqRMId) + 1;

                long SerialNo = 0;
                var lastIssue = _context.RequestRM.OrderBy(x => x.ReqRMSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (lastIssue == null ? 0 : lastIssue.ReqRMSNo) + 1;

                String ReqRMNo = "LMI/REQ/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";

                value.ReqRMId = masterid;
                value.ReqRMSNo = SerialNo;
                value.ReqRMNo = ReqRMNo;

                long childid = 0;
                var childrecord = _context.RequestRMChild.OrderBy(x => x.ReqRMChildId).LastOrDefault();
                childid = (childrecord == null ? 0 : childrecord.ReqRMChildId) + 1;
                foreach (RequestRMChild child in value.RequestRMChild)
                {
                    child.ReqRMId = masterid;
                    child.ReqRMChildId = childid;
                    childid++;
                }
                _context.RequestRM.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutRequestRM")]
        public IActionResult PutRequestRM([FromBody] RequestRM value)
        {
            try
            {
                var existingreqrm = _context.RequestRM
                        .Where(x => x.ReqRMId == value.ReqRMId)
                        .Include(x => x.RequestRMChild)
                        .SingleOrDefault();

                if (existingreqrm != null)
                {
                    // Update parent
                    _context.Entry(existingreqrm).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var Existingreqchild in existingreqrm.RequestRMChild.ToList())
                    {
                        _context.RequestRMChild.Remove(Existingreqchild);
                    }

                    long childid = _context.RequestRMChild.Max(x => x.ReqRMChildId);
                    childid++;

                    // Update and Insert children
                    foreach (var child in value.RequestRMChild)
                    {
                        child.ReqRMChildId = childid;
                        existingreqrm.RequestRMChild.Add(child);
                        childid++;
                    }
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetReqRMNoList/{DepartmentId}")]
        public IActionResult GetReqRMNoList(long DepartmentId)
        {
            try
            {
                object obj;
                if (DepartmentId == 0)
                {
                    obj = _context.RequestRM.Where(x => x.ReqRMStatus == 0 || x.ReqRMStatus == 3)
                                        .OrderBy(c => c.ReqRMId)
                                        .Select(x => new { Id = x.ReqRMId, Value = x.ReqRMNo }).ToList();
                }
                else
                {
                    obj = _context.RequestRM.Where(x => x.ReqRMStatus == 0 || x.ReqRMStatus == 3)
                                        .Where(x => x.DepartmentId == DepartmentId)
                                        .OrderBy(c => c.ReqRMId)
                                        .Select(x => new { Id = x.ReqRMId, Value = x.ReqRMNo }).ToList();
                }
                return Ok(obj);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("GetViewRequestRM")]
        public IActionResult GetViewRequestRM([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewRequestRM> query = _context.ViewRequestRM;

                if (_search.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.CategoryID);
                if (_search.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.SubCategoryID);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial) || x.Code.Contains(_search.RawMaterial));

                if (_search.DepartmentId > 0)
                    query = query.Where(x => x.DepartmentId == _search.DepartmentId);

                if (!string.IsNullOrEmpty(_search.ReqRMNo))
                    query = query.Where(x => x.ReqRMNo.Contains(_search.ReqRMNo));
                if (!string.IsNullOrEmpty(_search.RMFor))
                    query = query.Where(x => x.RMFor.Contains(_search.RMFor));

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.ReqRMDate >= (_search.DateFrom) && x.ReqRMDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.ReqRMDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.ReqRMDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.ReqRMDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);

                query = query.OrderBy(x => x.ReqRMSNo);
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
        [Route("GetViewRequestRMPending")]
        public IActionResult GetViewRequestRMPending(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewRequestRM.Where(x => x.ReqRMStatus == 0 || x.ReqRMStatus == 3)
                        .OrderBy(x => x.ReqRMSNo));
                else
                    return Ok(_context.ViewRequestRM
                        .Where(x => x.ReqRMStatus == 0 || x.ReqRMStatus == 3 && (x.ReqRMNo.Contains(search) || x.Full_Name.Contains(search)))
                        .OrderBy(x => x.ReqRMSNo));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetReqRMRecord/{ReqRMId}")]
        public IActionResult GetReqRMRecord(long ReqRMId)
        {
            try
            {
                return Ok(_context.ViewRequestRM.Where(x => x.ReqRMID == ReqRMId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetReturnRMRecord/{RetRMId}")]
        public IActionResult GetReturnRMRecord(long RetRMId)
        {
            try
            {
                return Ok(_context.ViewRetRMList.Where(x => x.ReturnRMID == RetRMId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewReqRMList/{ReqRMID}")]
        public IActionResult GetViewReqRMList(long ReqRMID)
        {
            try
            {
                return Ok(_context.ViewReqRMList.Where(x => x.ReqRMID == ReqRMID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewReqRMIssueNo")]
        public IActionResult GetNewReqRMIssueNo()
        {
            try
            {
                long SerialNo = 0;
                var last = _context.RequestRMIssue.OrderBy(x => x.ReqRMIssueSNo).Where(x => x.SessionYear == sort_session).OrderBy(x => x.ReqRMIssueSNo).LastOrDefault();
                SerialNo = (last == null ? 0 : last.ReqRMIssueSNo) + 1;

                String str = "LMI/RISU/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";
                return Ok(str);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetIssueNo_Session")]
        public IActionResult GetIssueNo_Session([FromBody] RequestRMIssue _oRequestRMIssue)
        {
            RequestRMIssue _RequestRMIssue = new RequestRMIssue();
            _RequestRMIssue = NewIssueNo(_oRequestRMIssue);
            return Ok(_RequestRMIssue);
        }

        public RequestRMIssue NewIssueNo(RequestRMIssue _oRequestRMIssue)
        {
            RequestRMIssue _lastRequestRMIssue = new RequestRMIssue();
            RequestRMIssue _returnRequestRMIssue = new RequestRMIssue();

            try
            {
                long ReqRMIssueId = 0;
                DateTime ReqRMIssueDate;
                long SerialNo = 0;
                _lastRequestRMIssue = _context.RequestRMIssue.OrderBy(x => x.ReqRMIssueId).LastOrDefault();
                ReqRMIssueId = (_lastRequestRMIssue == null ? 0 : _lastRequestRMIssue.ReqRMIssueId) + 1;

                var lastRequestRMIssue = _context.RequestRMIssue.OrderBy(x => x.ReqRMIssueDate).LastOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "IssueRM").FirstOrDefault();
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oRequestRMIssue.ReqRMIssueDate));
                //long SerialNo = 0;
                RequestRMIssue _lastRequestRMIssueMaster = _context.RequestRMIssue.OrderBy(x => x.ReqRMIssueDate).LastOrDefault();
                if (_lastRequestRMIssueMaster == null)
                {
                    ReqRMIssueDate = DateTime.Now.Date;
                }
                else
                {
                    ReqRMIssueDate = _lastRequestRMIssueMaster.ReqRMIssueDate;
                }

                if (_oRequestRMIssue.ReqRMIssueDate < ReqRMIssueDate)
                {
                    //if (_oRequestRMIssue.ReqRMIssueDate < lastRequestRMIssue.ReqRMIssueDate)
                    //{
                    if (FormSettings.IsBackDateAllow == 0) // isbackdateallow
                    {
                        _returnRequestRMIssue.ReqRMIssueId = 9999;
                        _returnRequestRMIssue.IssueTo = "RequestRMIssue date must be grator or equal to previous RequestRMIssue No. ,Please check your RequestRMIssue date.";
                        _returnRequestRMIssue.ReqRMIssueDate = _oRequestRMIssue.ReqRMIssueDate;
                    }
                    else
                    {
                        if (_lastRequestRMIssue == null)
                        {
                            SerialNo = FormSettings.StartingNumber;
                        }
                        else
                        {
                            SerialNo = _context.RequestRMIssue.Where(x => x.SessionYear == session && x.ReqRMIssueDate <= _oRequestRMIssue.ReqRMIssueDate).OrderBy(x => x.ReqRMIssueSNo).Select(x => x.ReqRMIssueSNo).LastOrDefault();
                            SerialNo = SerialNo + 1;
                        }

                        String ReqRMIssueNo = FormSettings.Prefix + "/" + session + "/";
                        switch (FormSettings.NoOfDigits)
                        {
                            case 3:
                                ReqRMIssueNo += string.Format("{0:000}", SerialNo);
                                break;
                            case 4:
                                ReqRMIssueNo += string.Format("{0:0000}", SerialNo);
                                break;
                            case 5:
                                ReqRMIssueNo += string.Format("{0:00000}", SerialNo);
                                break;
                            default:
                                break;
                        }

                        _returnRequestRMIssue.ReqRMIssueId = ReqRMIssueId;
                        _returnRequestRMIssue.ReqRMIssueSNo = SerialNo;
                        _returnRequestRMIssue.SessionYear = session;
                        _returnRequestRMIssue.ReqRMIssueNo = ReqRMIssueNo;
                    }
                }
                else
                {
                    if (_lastRequestRMIssue == null)
                    {
                        SerialNo = FormSettings.StartingNumber;
                    }
                    else
                    {
                        SerialNo = _context.RequestRMIssue.OrderBy(x => x.ReqRMIssueSNo).Where(x => x.SessionYear == session).Select(x => x.ReqRMIssueSNo).LastOrDefault();
                        SerialNo = SerialNo + 1;
                    }
                    String ReqRMIssueNo = FormSettings.Prefix + "/" + session + "/";
                    switch (FormSettings.NoOfDigits)
                    {
                        case 3:
                            ReqRMIssueNo += string.Format("{0:000}", SerialNo);
                            break;
                        case 4:
                            ReqRMIssueNo += string.Format("{0:0000}", SerialNo);
                            break;
                        case 5:
                            ReqRMIssueNo += string.Format("{0:00000}", SerialNo);
                            break;
                        default:
                            break;
                    }
                    _returnRequestRMIssue.ReqRMIssueId = ReqRMIssueId;
                    _returnRequestRMIssue.ReqRMIssueSNo = SerialNo;
                    _returnRequestRMIssue.SessionYear = session;
                    _returnRequestRMIssue.ReqRMIssueNo = ReqRMIssueNo;
                }


            }
            catch (Exception ex)
            {

            }
            return _returnRequestRMIssue;
        }

        //[HttpPost]
        //[Route("PostRequestRMIssue")]
        //public IActionResult PostRequestRMIssue([FromBody] RequestRMIssue value)
        //{
        //    try
        //    {

        //        APIPostResponse aPIPostResponse = new APIPostResponse();
        //        RequestRMIssue _RequestRMIssue = new RequestRMIssue();
        //        _RequestRMIssue = NewIssueNo(value);
        //        if (_RequestRMIssue.ReqRMIssueId == 9999)
        //        {
        //            aPIPostResponse.DocType = "RM Issue";
        //            aPIPostResponse.DocId = _RequestRMIssue.ReqRMIssueId;
        //            aPIPostResponse.Status = 400;
        //            aPIPostResponse.DocDate = _RequestRMIssue.ReqRMIssueDate;
        //            aPIPostResponse.Message = _RequestRMIssue.IssueTo;
        //            return Ok(aPIPostResponse);
        //        }
        //        else
        //        {
        //            value.ReqRMIssueId = _RequestRMIssue.ReqRMIssueId;
        //            value.ReqRMIssueSNo = _RequestRMIssue.ReqRMIssueSNo;
        //            value.ReqRMIssueNo = _RequestRMIssue.ReqRMIssueNo;
        //            value.SessionYear = _RequestRMIssue.SessionYear;

        //        }
        //        long childid = 0;
        //        var childrecord = _context.RequestRMIssueChild.OrderBy(x => x.ReqRMIssueChildId).LastOrDefault();
        //        childid = (childrecord == null ? 0 : childrecord.ReqRMIssueChildId) + 1;
        //        foreach (RequestRMIssueChild child in value.RequestRMIssueChild)
        //        {
        //            child.ReqRMIssueId = _RequestRMIssue.ReqRMIssueId;
        //            child.ReqRMIssueChildId = childid;
        //            childid++;
        //        }
        //        List<RequestRMIssue> _oRequestRMIssue = new List<RequestRMIssue>();
        //        _oRequestRMIssue = _context.RequestRMIssue.Where(x => x.SessionYear == value.SessionYear && x.ReqRMIssueDate > value.ReqRMIssueDate).ToList();
        //        foreach (RequestRMIssue onerow in _oRequestRMIssue)
        //        {
        //            onerow.ReqRMIssueSNo = onerow.ReqRMIssueSNo + 1;
        //            string ReqRMIssueNo = "LMI/RISU" + "/" + value.SessionYear + "/" + string.Format("{0:0000}", onerow.ReqRMIssueSNo);
        //            onerow.ReqRMIssueNo = ReqRMIssueNo;

        //        }
        //        _context.RequestRMIssue.UpdateRange(_oRequestRMIssue);

        //        _context.RequestRMIssue.Add(value);
        //        _context.SaveChanges();
        //        if (value.IssueType == 1)
        //        {
        //            var obj = _context.RequestRM.Where(x => x.ReqRMId == value.ReqRMId).OrderBy(x => x.ReqRMId).LastOrDefault();
        //            obj.ReqRMStatus = 3;
        //            _context.RequestRM.Update(obj);
        //            _context.SaveChanges();
        //        }
        //        aPIPostResponse.DocType = "RMIssue";
        //        aPIPostResponse.DocId = _RequestRMIssue.ReqRMIssueId;
        //        aPIPostResponse.Status = 200;
        //        aPIPostResponse.DocDate = _RequestRMIssue.ReqRMIssueDate;
        //        aPIPostResponse.Message = "Record Save";
        //        return Ok(aPIPostResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        [Route("PostRequestRMIssue")]
        public IActionResult PostRequestRMIssue([FromBody] RequestRMIssue value)
        {
            try
            {
                long masterid = 0;
                var record = _context.RequestRMIssue.OrderBy(x => x.ReqRMIssueId).LastOrDefault();
                masterid = (record == null ? 0 : record.ReqRMIssueId) + 1;

                long SerialNo = 0;
                var last = _context.RequestRMIssue.OrderBy(x => x.ReqRMIssueSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (last == null ? 0 : last.ReqRMIssueSNo) + 1;

                var fromsetting = _context.FormNumberSettingsDetails.OrderBy(x => x.SNo).Where(x => x.FormName == "IssueRM").FirstOrDefault();
                string ReqRMIssueNo = fromsetting.Prefix+"/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";

                value.ReqRMIssueId = masterid;
                value.ReqRMIssueSNo = SerialNo;
                value.ReqRMIssueNo = ReqRMIssueNo;

                long childid = 0;
                var childrecord = _context.RequestRMIssueChild.OrderBy(x => x.ReqRMIssueChildId).LastOrDefault();
                childid = (childrecord == null ? 0 : childrecord.ReqRMIssueChildId) + 1;
                foreach (RequestRMIssueChild child in value.RequestRMIssueChild)
                {
                    child.ReqRMIssueId = masterid;
                    child.ReqRMIssueChildId = childid;
                    childid++;
                }
                _context.RequestRMIssue.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
                // var obj = _context.RequestRM.Where(x => x.ReqRMId == value.ReqRMId).OrderBy(x => x.ReqRMId).LastOrDefault();
                // obj.ReqRMStatus = 3;
                //_context.RequestRM.Update(obj);
                //_context.SaveChanges();
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetViewRequestRMIssue")]
        //public IActionResult GetViewRequestRMIssue(string search)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(search))
        //            return Ok(_context.ViewRequestRMIssue
        //                .OrderByDescending(x => x.ReqRMID));
        //        else
        //            return Ok(_context.ViewRequestRMIssue
        //                .Where(x => (x.ReqRMIssueNo.Contains(search) || x.CategoryName.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search)))
        //               .OrderByDescending(x => x.ReqRMID));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("GetViewRequestRMIssue")]
        public IActionResult GetViewRequestRMIssue([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewRequestRMIssue> query = _context.ViewRequestRMIssue;
                if (_search.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.CategoryID);
                if (_search.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.SubCategoryID);
                if (_search.RitemId > 0)
                    query = query.Where(x => x.RitemId == _search.RitemId);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial) || x.Code.Contains(_search.RawMaterial));
                if (!string.IsNullOrEmpty(_search.Rack))
                    query = query.Where(x => x.RackNo.Contains(_search.Rack));
                if (!string.IsNullOrEmpty(_search.LotNo))
                    query = query.Where(x => x.LotNo.Contains(_search.LotNo));
                if (_search.DepartmentId > 0)
                    query = query.Where(x => x.DepartmentId == _search.DepartmentId);
                if (_search.StoreId > 0)
                    query = query.Where(x => x.StoreId == _search.StoreId);
                if (_search.RackId > 0)
                    query = query.Where(x => x.RackId == _search.RackId);
                if (_search.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _search.ShiftId);
                if (_search.BranchId > 0)
                    query = query.Where(x => x.BranchId == _search.BranchId);
                if (!string.IsNullOrEmpty(_search.ReqRMIssueNo))
                    query = query.Where(x => x.ReqRMIssueNo.Contains(_search.ReqRMIssueNo));

                //if (!string.IsNullOrEmpty(_search.ReqRMNo))
                //    query = query.Where(x => x.ReqRMNo.Contains(_search.ReqRMNo));
                //if (!string.IsNullOrEmpty(_search.RMFor))
                //    query = query.Where(x => x.RMFor.Contains(_search.RMFor));

                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierID);
                //if (_search.IssueType != 0)
                //    query = query.Where(x => x.IssueType == _search.IssueType);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.ReqRMIssueDate >= (_search.DateFrom) && x.ReqRMIssueDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.ReqRMIssueDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.ReqRMIssueDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.ReqRMIssueDate.Year == _search.YearName);
                //if (obj.Session_Year != "-- Select --")
                //    query = query.Where(x => x.SessionYear == obj.Session_Year);

                query = query.OrderByDescending(x => x.ReqRMIssueDate).ThenByDescending(x => x.ReqRMIssueSNo);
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
        [Route("RequestRMPrint/{ReqRMID}")]
        public IActionResult RequestRMPrint(long ReqRMID)
        {
            try
            {
                return Ok(_context.ViewRequestRM.Where(x => x.ReqRMID == ReqRMID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("PutRequestCompleteStatus/{ReqRMID}")]
        public IActionResult PutRequestCompleteStatus(long ReqRMID)
        {
            try
            {
                var existing = _context.RequestRM.Find(ReqRMID);
                existing.ReqRMStatus = 1;
                _context.RequestRM.Update(existing);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("PutRequestCancelStatus/{ReqRMID}")]
        public IActionResult PutRequestCancelStatus(long ReqRMID)
        {
            try
            {
                var existing = _context.RequestRM.Find(ReqRMID);
                existing.ReqRMStatus = 2;
                _context.RequestRM.Update(existing);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewReturnRMNo")]
        public IActionResult GetNewReturnRMNo()
        {
            try
            {
                long SerialNo = 0;
                var last = _context.ReturnRM.OrderBy(x => x.ReturnRMSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (last == null ? 0 : last.ReturnRMSNo) + 1;

                String str = "LMI/RTR/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";
                return Ok(str);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostReturnRM")]
        public IActionResult PostReturnRM([FromBody] ReturnRM value)
        {
            try
            {
                long masterid = 0;
                var record = _context.ReturnRM.OrderBy(x => x.ReturnRMID).LastOrDefault();
                masterid = (record == null ? 0 : record.ReturnRMID) + 1;

                long SerialNo = 0;
                var lastIssue = _context.ReturnRM.OrderBy(x => x.ReturnRMSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (lastIssue == null ? 0 : lastIssue.ReturnRMSNo) + 1;

                String ReqRMNo = "LMI/RTR/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";

                value.ReturnRMID = masterid;
                value.ReturnRMSNo = SerialNo;
                value.ReturnRMNo = ReqRMNo;

                long childid = 0;
                var childrecord = _context.ReturnRMChild.OrderBy(x => x.ReturnRMChildID).LastOrDefault();
                childid = (childrecord == null ? 0 : childrecord.ReturnRMChildID) + 1;
                foreach (ReturnRMChild child in value.ReturnRMChild)
                {
                    child.ReturnRMID = masterid;
                    child.ReturnRMChildID = childid;
                    childid++;
                }
                _context.ReturnRM.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRetRMNoList")]
        public IActionResult GetRetRMNoList()
        {
            try
            {
                object obj;
                obj = _context.ReturnRM.Where(x => x.ReturnRMStatus == 0)
                                    .OrderBy(c => c.ReturnRMID)
                                    .Select(x => new { Id = x.ReturnRMID, Value = x.ReturnRMNo }).ToList();
                return Ok(obj);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewRetRMList/{RetRMID}")]
        public IActionResult GetViewRetRMList(long RetRMID)
        {
            try
            {
                return Ok(_context.ViewRetRMList.Where(x => x.ReturnRMID == RetRMID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewReturnRMRcvNo")]
        public IActionResult GetNewReturnRMRcvNo()
        {
            try
            {
                long SerialNo = 0;
                var last = _context.ReturnRMRecv.OrderBy(x => x.ReturnRMRecvSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (last == null ? 0 : last.ReturnRMRecvSNo) + 1;
                String str = "LMI/RCV/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";
                return Ok(str);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostReturnRMRecv")]
        public IActionResult PostReturnRMRecv([FromBody] ReturnRMRecv value)
        {
            try
            {
                long masterid = 0;
                var record = _context.ReturnRMRecv.OrderBy(x => x.ReturnRMRecvID).LastOrDefault();
                masterid = (record == null ? 0 : record.ReturnRMRecvID) + 1;

                long SerialNo = 0;
                var last = _context.ReturnRMRecv.OrderBy(x => x.ReturnRMRecvSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (last == null ? 0 : last.ReturnRMRecvSNo) + 1;
                String str = "LMI/RCV/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";

                value.ReturnRMRecvID = masterid;
                value.ReturnRMRecvSNo = SerialNo;
                value.ReturnRMRecvNo = str;


                long childid = 0;
                var childrecord = _context.ReturnRMRecvChild.OrderBy(x => x.ReturnRMRecvChildID).LastOrDefault();
                childid = (childrecord == null ? 0 : childrecord.ReturnRMRecvChildID) + 1;
                foreach (ReturnRMRecvChild child in value.ReturnRMRecvChild)
                {
                    child.ReturnRMRecvID = masterid;
                    child.ReturnRMRecvChildID = childid;
                    childid++;
                }
                _context.ReturnRMRecv.Add(value);

                var obj = _context.ReturnRM.Where(x => x.ReturnRMID == value.ReturnRMID).OrderBy(x => x.ReturnRMID).LastOrDefault();
                obj.ReturnRMStatus = 1;
                _context.ReturnRM.Update(obj);

                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetViewReturnRMRecv")]
        //public IActionResult GetViewReturnRMRecv(string search)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(search))
        //            return Ok(_context.ViewReturnRMRecv
        //                .OrderByDescending(x => x.ReturnRMRecvID));
        //        else
        //            return Ok(_context.ViewReturnRMRecv
        //                .Where(x => (x.ReturnRMRecvNo.Contains(search) || x.CategoryName.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search)))
        //               .OrderByDescending(x => x.ReturnRMRecvID));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("GetViewReturnRMRecv")]
        public IActionResult GetViewReturnRMRecv([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewReturnRMRecv> query = _context.ViewReturnRMRecv;

                if (_search.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.CategoryID);
                if (_search.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.SubCategoryID);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial) || x.Code.Contains(_search.RawMaterial));
                if (!string.IsNullOrEmpty(_search.Rack))
                    query = query.Where(x => x.RackNo.Contains(_search.Rack));

                if (!string.IsNullOrEmpty(_search.LotNo))
                    query = query.Where(x => x.LotNo.Contains(_search.LotNo));

                if (_search.DepartmentId > 0)
                    query = query.Where(x => x.DepartmentId == _search.DepartmentId);

                if (!string.IsNullOrEmpty(_search.ReturnRMNo))
                    query = query.Where(x => x.ReturnRMNo.Contains(_search.ReturnRMNo));
                if (!string.IsNullOrEmpty(_search.ReturnRMRecvNo))
                    query = query.Where(x => x.ReturnRMRecvNo.Contains(_search.ReturnRMRecvNo));

                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierID);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.ReturnRMRecvDate >= (_search.DateFrom) && x.ReturnRMRecvDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.ReturnRMRecvDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.ReturnRMRecvDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.ReturnRMRecvDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);

                query = query.OrderByDescending(x => x.ReturnRMRecvID);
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


        #region StockRMRequest

        [HttpGet]
        [Route("GetNewStockTransferRequestID")]
        public IActionResult GetNewStockTransferRequestID()
        {
            try
            {
                long ID = 0;
                var lastID = _context.StockTransferRequest.OrderBy(x => x.StockTransferRequestId).LastOrDefault();
                ID = (lastID == null ? 0 : lastID.StockTransferRequestId) + 1;
                return Ok(ID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStockTransferRequestNo")]
        public IActionResult GetStockTransferRequestNo()
        {
            try
            {
                long SerialNo = 0;
                var last = _context.StockTransferRequest.OrderBy(x => x.StockTransferRequestSNo).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (last == null ? 0 : last.StockTransferRequestSNo) + 1;

                String str = "LMI/SREQ/" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";
                return Ok(str);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewStockTransferRequestSNo")]
        public IActionResult GetNewStockTransferRequestSNo()
        {
            try
            {
                long SNO = 0;
                var LastSNO = _context.StockTransferRequest.OrderBy(x => x.StockTransferRequestSNo).LastOrDefault();
                SNO = (LastSNO == null ? 0 : LastSNO.StockTransferRequestSNo) + 1;
                return Ok(SNO);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewStockTransferRequestChildID")]
        public IActionResult GetNewStockTransferRequestChildID()
        {
            try
            {
                long ID = 0;
                var LastID = _context.StockTransferRequestChild.OrderBy(x => x.StockTransferRequestChildId).LastOrDefault();
                ID = (LastID == null ? 0 : LastID.StockTransferRequestChildId) + 1;
                return Ok(ID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostStockTransferRequest")]
        public IActionResult PostStockTransferRequest([FromBody] StockTransferRequest value)
        {
            try
            {
                _context.StockTransferRequest.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutStockTransferRequest")]
        public IActionResult PutStockTransferRequest([FromBody] StockTransferRequest value)
        {
            try
            {
                var existingdata = _context.StockTransferRequest
                        .Where(x => x.StockTransferRequestId == value.StockTransferRequestId)
                        .Include(x => x.StockTransferRequestChild)
                        .SingleOrDefault();

                if (existingdata != null)
                {
                    // Update parent
                    _context.Entry(existingdata).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var Existingchild in existingdata.StockTransferRequestChild.ToList())
                    {
                        _context.StockTransferRequestChild.Remove(Existingchild);
                    }

                    long childid = _context.StockTransferRequestChild.Max(x => x.StockTransferRequestChildId);
                    childid++;

                    // Update and Insert children
                    foreach (var child in value.StockTransferRequestChild)
                    {
                        child.StockTransferRequestChildId = childid;
                        existingdata.StockTransferRequestChild.Add(child);
                        childid++;
                    }
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("GetStockTransferRequestList")]
        public IActionResult GetStockTransferRequestList([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewStockTransferRequest> query = _context.ViewStockTransferRequest;

                if (_search.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.CategoryID);
                if (_search.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.SubCategoryID);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial));

                if (_search.RequestBranchId > 0)
                    query = query.Where(x => x.RequestBranchId == _search.RequestBranchId);

                if (_search.RequestToBranchId > 0)
                    query = query.Where(x => x.RequestToBranchId == _search.RequestToBranchId);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.StockTransferRequestDate >= (_search.DateFrom) && x.StockTransferRequestDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.StockTransferRequestDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.StockTransferRequestDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.StockTransferRequestDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);

                query = query.OrderByDescending(x => x.StockTransferRequestId);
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
        [Route("GetStockTransferRequestDetails/{id}")]
        public IActionResult GetStockTransferRequestDetails(long id)
        {
            try
            {
                return Ok(_context.ViewStockTransferRequest.Where(x => x.StockTransferRequestId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStockTransferRequestChild/{id}")]
        public IQueryable<ViewStockTransferRequest> GetStockTransferRequestChild(long id)

        {
            return _context.ViewStockTransferRequest.Where(x => x.StockTransferRequestId == id).AsQueryable();
        }

        [HttpGet]
        [Route("DeleteStockTransferRequest/{id}")]
        public IActionResult DeleteStockTransferRequest(int id)
        {
            try
            {

                var existingData = _context.StockTransferRequest
                     .Where(x => x.StockTransferRequestId == id)
                     .Include(x => x.StockTransferRequestChild)
                     .SingleOrDefault();
                if (existingData != null)
                {
                    foreach (var ExistingchildData in existingData.StockTransferRequestChild.ToList())
                    {
                        _context.StockTransferRequestChild.Remove(ExistingchildData);
                    }
                    _context.StockTransferRequest.Remove(existingData);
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
        [Route("GetStockTransferRequestPrint/{id}")]
        public IQueryable<ViewStockTransferRequest> GetStockTransferRequestPrint(long id)
        {
            return _context.ViewStockTransferRequest.Where(x => x.StockTransferRequestId == id).AsQueryable();
        }


        [HttpGet]
        [Route("GetNewStockTransferIssueID")]
        public IActionResult GetNewStockTransferIssueID()
        {
            try
            {
                long ID = 0;
                var lastID = _context.StockTransferIssue.OrderBy(x => x.StockTransferIssueId).LastOrDefault();
                ID = (lastID == null ? 0 : lastID.StockTransferIssueId) + 1;
                return Ok(ID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStockTransferRequestList")]
        public IActionResult GetStockTransferRequestList()
        {
            try
            {
                object list;
                list = _context.StockTransferRequest
                                    .OrderBy(c => c.StockTransferRequestNo)
                                    .Select(x => new { Id = x.StockTransferRequestId, Value = x.StockTransferRequestNo }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStockTransferRequestForIssue/{StockTransferRequestId}")]
        public IActionResult GetStockTransferRequestForIssue(long StockTransferRequestId)
        {
            try
            {
                return Ok(_context.ViewStockTransferRequest.Where(x => x.StockTransferRequestId == StockTransferRequestId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStockTransferIssueNo")]
        public IActionResult GetStockTransferIssueNo()
        {
            try
            {
                long SerialNo = 0;
                var last = _context.StockTransferIssue.OrderBy(x => x.StockTransferIssueId).Where(x => x.SessionYear == sort_session).LastOrDefault();
                SerialNo = (last == null ? 0 : last.StockTransferIssueId) + 1;

                String str = "LMI/ST" + sort_session + "/" + string.Format("{0:0000}", SerialNo) + "";
                return Ok(str);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewStockTransferIssueChildID")]
        public IActionResult GetNewStockTransferIssueChildID()
        {
            try
            {
                long ID = 0;
                var LastID = _context.StockTransferIssueChild.OrderBy(x => x.StockTransferIssueChildId).LastOrDefault();
                ID = (LastID == null ? 0 : LastID.StockTransferIssueChildId) + 1;
                return Ok(ID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostStockTransferIssue")]
        public IActionResult PostStockTransferIssue([FromBody] StockTransferIssue value)
        {
            try
            {
                _context.StockTransferIssue.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutStockTransferIssue")]
        public IActionResult PutStockTransferIssue([FromBody] StockTransferIssue value)
        {
            try
            {
                var existingdata = _context.StockTransferIssue
                     .Where(x => x.StockTransferIssueId == value.StockTransferIssueId)
                     .Include(x => x.StockTransferIssueChild)
                     .SingleOrDefault();

                if (existingdata != null)
                {
                    // Update parent
                    _context.Entry(existingdata).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var Existingchild in existingdata.StockTransferIssueChild.ToList())
                    {
                        _context.StockTransferIssueChild.Remove(Existingchild);
                    }

                    long childid = _context.StockTransferIssueChild.Max(x => x.StockTransferIssueChildId);
                    childid++;

                    // Update and Insert children
                    foreach (var child in value.StockTransferIssueChild)
                    {
                        child.StockTransferRequestChildId = childid;
                        existingdata.StockTransferIssueChild.Add(child);
                        childid++;
                    }
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetStockTransferIssueList")]
        public IActionResult GetStockTransferIssueList([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewStockTransferIssue> query = _context.ViewStockTransferIssue;

                if (_search.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.CategoryID);
                if (_search.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.SubCategoryID);
                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial));

                if (_search.RequestBranchId > 0)
                    query = query.Where(x => x.IssueBranchId == _search.RequestBranchId);

                if (_search.RequestToBranchId > 0)
                    query = query.Where(x => x.IssueToBranchId == _search.RequestToBranchId);

                if (!string.IsNullOrEmpty(_search.StockTransferIssueNo))
                    query = query.Where(x => x.StockTransferIssueNo.Contains(_search.StockTransferIssueNo));

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.StockTransferIssueDate >= (_search.DateFrom) && x.StockTransferIssueDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.StockTransferIssueDate == (_search.DateFrom));

                if (_search.MonthId > 0)
                    query = query.Where(x => x.StockTransferIssueDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.StockTransferIssueDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);

                query = query.OrderByDescending(x => x.StockTransferIssueId);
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
        [Route("GetStockTransferIssueDetails/{id}")]
        public IActionResult GetStockTransferIssueDetails(long id)
        {
            try
            {
                return Ok(_context.ViewStockTransferIssue.Where(x => x.StockTransferIssueId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStockTransferIssuePrint/{id}")]
        public IQueryable<ViewStockTransferIssue> GetStockTransferIssuePrint(long id)
        {
            return _context.ViewStockTransferIssue.Where(x => x.StockTransferIssueId == id).AsQueryable();
        }
        [Route("GetStockTransferIssueChild/{id}")]
        public IQueryable<ViewStockTransferIssue> GetStockTransferIssueChild(long id)

        {
            return _context.ViewStockTransferIssue.Where(x => x.StockTransferIssueId == id).AsQueryable();
        }

        [HttpDelete]
        [Route("DeleteStockTransferIssue/{id}")]
        public IActionResult DeleteStockTransferIssue(int id)
        {
            try
            {
                var existingData = _context.StockTransferIssue
                     .Where(x => x.StockTransferIssueId == id)
                     .Include(x => x.StockTransferIssueChild)
                     .SingleOrDefault();
                if (existingData != null)
                {
                    foreach (var ExistingchildData in existingData.StockTransferIssueChild.ToList())
                    {
                        _context.StockTransferIssueChild.Remove(ExistingchildData);
                    }
                    _context.StockTransferIssue.Remove(existingData);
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
        [Route("GetRequestNo/{issuebranch}/{issuetobranch}")]
        public IActionResult GetRequestNo(long issuebranch, long issuetobranch)
        {
            try
            {
                object list;
                list = _context.StockTransferRequest.Where(x => x.RequestBranchId == issuetobranch && x.RequestToBranchId == issuebranch)
                                    .OrderBy(c => c.StockTransferRequestNo)
                                    .Select(x => new { Id = x.StockTransferRequestId, Value = x.StockTransferRequestNo }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        #endregion

        #region DailyMaterialIssueNote

        [HttpPost]
        [Route("GetDailyMaterialIssueNote")]
        public IActionResult GetDailyMaterialIssueNote([FromBody] StoreSearch obj)
        {
            try
            {
                IQueryable<ViewIssueRMWP> query = _context.ViewIssueRMWP; //.Where(x => x.CancelStatus == 0)

                if (!string.IsNullOrEmpty(obj.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(obj.RawMaterial) || x.Code.Contains(obj.RawMaterial));
                if (obj.ChkDateFromInt == 1 && obj.ChkDateToInt == 1)
                    query = query.Where(x => x.IssueDate >= (obj.DateFrom) && x.IssueDate <= obj.DateTo);
                if (obj.ChkDateFromInt == 1 && obj.ChkDateToInt == 0)
                    query = query.Where(x => x.IssueDate == (obj.DateFrom));

                query = query.OrderByDescending(x => x.IssueID);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetDailyMaterialIssueNoteList")]
        public IActionResult GetDailyMaterialIssueNoteList([FromBody] StoreSearch obj)
        {
            try
            {
                IQueryable<ViewDailyMaterialIssueNote> query = _context.ViewDailyMaterialIssueNote; //.Where(x => x.CancelStatus == 0)
                if (obj.CategoryID > 0)
                    query = query.Where(x => x.CategoryID == obj.CategoryID);
                if (obj.SubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == obj.SubCategoryID);
                if (obj.RitemId > 0)
                    query = query.Where(x => x.RitemId == obj.RitemId);
                if (!string.IsNullOrEmpty(obj.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(obj.RawMaterial) || x.Code.Contains(obj.RawMaterial));
                if (obj.ChkDateFromInt == 1 && obj.ChkDateToInt == 1)
                    query = query.Where(x => x.RecordDate >= (obj.DateFrom) && x.RecordDate <= obj.DateTo);
                if (obj.ChkDateFromInt == 1 && obj.ChkDateToInt == 0)
                    query = query.Where(x => x.RecordDate == (obj.DateFrom));

                query = query.OrderBy(x => x.RecordDate).ThenBy(x => x.RefrenceId);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        #endregion

        [HttpPost]
        [Route("UpdateIssueRate")]
        public IActionResult UpdateIssueRate([FromBody] IssueMaster value)
        {
            try
            {
                long ID = 0;
                var LastID = _context.IssueRateHistory.OrderBy(x => x.IssueRateId).LastOrDefault();
                ID = (LastID == null ? 0 : LastID.IssueRateId) + 1;

                _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                foreach (var child in value.IssueChild)
                {
                    var existing = _context.IssueChild.Where(x => x.IssueChildID == child.IssueChildID).SingleOrDefault();
                    if (existing != null)
                    {
                        //Insert IssueRateHistory
                        IssueRateHistory _issueRate = new IssueRateHistory();
                        _issueRate.IssueRateId = ID;
                        _issueRate.IssueChildID = child.IssueChildID;
                        _issueRate.ChangeDate = DateTime.Now;
                        _issueRate.PreviousRate = existing.Rate;
                        _issueRate.ChangeRate = child.Rate;
                        _issueRate.UserId = _UserTokenInfo.UserID;
                        _context.IssueRateHistory.Add(_issueRate);
                        ID++;
                        //Upadate IssueChild Rate
                        existing.Rate = child.Rate;
                        existing.Amount = child.Amount;
                        _context.IssueChild.Update(existing);
                    }

                }
                _context.SaveChanges();

                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRequestRMIssuePrint/{id}")]
        public IQueryable<ViewRequestRMIssue> GetRequestRMIssuePrint(long id)
        {
            return _context.ViewRequestRMIssue.Where(x => x.ReqRMIssueID == id).AsQueryable();
        }

        [HttpGet]
        [Route("GetRPTRequestRMIssuePrint")]
        public IActionResult GetRPTRequestRMIssuePrint(long[] ids)
        {
            try
            {
                var record = _context.ViewRequestRMIssue.Where(x => ids.Contains(x.ReqRMIssueID)).OrderBy(x => x.ReqRMIssueID).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpDelete]
        [Route("DeleteRMIssue/{id}")]
        public IActionResult DeleteRMIssue(long id)
        {
            try
            {
                APIPostResponse _apiresponse = new APIPostResponse();
                _apiresponse.Status = 0;


                var reqRmId = _context.RequestRMIssueChild.Where(x => x.ReqRMIssueChildId == id).FirstOrDefault();
                var childCount = _context.RequestRMIssueChild.Where(x => x.ReqRMIssueId == reqRmId.ReqRMIssueId).Count();
                if (childCount > 1)
                {
                    var reqChild = _context.RequestRMIssueChild.Where(x => x.ReqRMIssueChildId == id).FirstOrDefault();
                    if (reqChild != null)
                    {
                        _context.RequestRMIssueChild.Remove(reqChild);
                        _context.SaveChanges();
                        _apiresponse.DocId = id;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "RequestRMIssue";
                        _apiresponse.Status = 1;
                        _apiresponse.Message = "Record Deleted";
                        return Ok(_apiresponse);
                    }
                }
                else
                {

                    var reqRmIssueDetails = _context.RequestRMIssue.Where(x => x.ReqRMIssueId == reqRmId.ReqRMIssueId).Include(x => x.RequestRMIssueChild).FirstOrDefault();
                    if (reqRmIssueDetails != null)
                    {
                        _context.RequestRMIssue.Remove(reqRmIssueDetails);
                        _context.SaveChanges();
                        _apiresponse.DocId = id;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "RequestRMIssue";
                        _apiresponse.Status = 1;
                        _apiresponse.Message = "Record Deleted";
                        return Ok(_apiresponse);
                    }
                }
                _apiresponse.DocId = id;
                _apiresponse.DocDate = DateTime.Now.Date;
                _apiresponse.DocType = "RequestRMIssue";
                _apiresponse.Status = 1;
                _apiresponse.Message = "Not Found";
                return Ok(_apiresponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
