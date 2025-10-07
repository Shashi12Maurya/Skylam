using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class GatePassController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        public GatePassController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }


        #region
        //GatePass Master
        [HttpGet]
        [Route("NewGatePassMasterID")]
        public IActionResult GetNewGatePassMasterID()
        {
            try
            {
                long id = 0;
                var last = _context.TblGatePassMaster.OrderBy(x => x.GatePassMasterID).LastOrDefault();
                id = (last == null ? 0 : last.GatePassMasterID) + 1;
                return Ok(id);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewGatePassChildID")]
        public IActionResult GetNewGatePassChildID()
        {
            try
            {
                long ChildID = 0;
                var lastChild = _context.TblGatePassChild.OrderBy(x => x.GatePassChildID).LastOrDefault();
                ChildID = (lastChild == null ? 0 : lastChild.GatePassChildID) + 1;
                return Ok(ChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GatePassTypeList")]
        public IActionResult GatePassTypeList()
        {
            try
            {
                object gatepass;
                gatepass = _context.GatePassTypeDetails
                                         .OrderBy(c => c.GatePassTypeName)
                                         .Select(x => new { Id = x.GatePassTypeId, Value = x.GatePassTypeName });
                return Ok(gatepass);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("Get_GatePass_Session")]
        public IActionResult Get_GatePass_Session([FromBody] TblGatePassMaster _oTblgatemaster)
        {
            TblGatePassMaster _TblJobMaster = new TblGatePassMaster();
            _TblJobMaster = NewGatePassMasterNo(_oTblgatemaster);
            return Ok(_TblJobMaster);
        }
        public TblGatePassMaster NewGatePassMasterNo(TblGatePassMaster _oTblJobMaster)
        {
            TblGatePassMaster _lastMaster = new TblGatePassMaster();
            TblGatePassMaster _ReturnMaster = new TblGatePassMaster();
            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oTblJobMaster.GatePassDate));
                _lastMaster = _context.TblGatePassMaster.Where(x => x.SessionYear == session).OrderBy(x => x.GatePassDate).LastOrDefault();
                DateTime LastDateOf_AgainstSession = (_lastMaster == null ? DateTime.Now.Date : _lastMaster.GatePassDate);

                long MasterID = 0;
                var lastmasterid = _context.TblGatePassMaster.OrderBy(x => x.GatePassMasterID).LastOrDefault();
                MasterID = (lastmasterid == null ? 0 : lastmasterid.GatePassMasterID) + 1;

                int Serial = 0;
                TblGatePassMaster lastSerial = _context.TblGatePassMaster.Where(x => x.SessionYear == session).OrderBy(x => x.GatePassSerial).LastOrDefault();
                Serial = (lastSerial == null ? 0 : lastSerial.GatePassSerial) + 1;

                // var FormSettings = _context.POSettingsDetails.OrderBy(x => x.POSettingID).FirstOrDefault();
                //  String Pono = FormSettings.POPrefix + "/";
                string SerialNo = "GTP/"+ session+"/";
                switch (3)
                {
                    case 3:
                        SerialNo += string.Format("{0:000}", Serial);
                        break;
                    case 4:
                        SerialNo += string.Format("{0:0000}", Serial);
                        break;
                    case 5:
                        SerialNo += string.Format("{0:00000}", Serial);
                        break;
                    default:
                        break;
                }
                // Pono += "/" + session;
                _ReturnMaster.GatePassNo = SerialNo;
                _ReturnMaster.GatePassSerial = Serial;
                _ReturnMaster.SessionYear = session;
                _ReturnMaster.GatePassMasterID = MasterID;
                _ReturnMaster.GatePassDate = LastDateOf_AgainstSession;

            }
            catch (Exception ex)
            {

            }
            return _ReturnMaster;
        }
       

        [HttpPost]
        public IActionResult Post([FromBody] TblGatePassMaster value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                TblGatePassMaster _TblJobMaster = new TblGatePassMaster();
                _TblJobMaster = NewGatePassMasterNo(value);
                value.GatePassMasterID = _TblJobMaster.GatePassMasterID;
                value.GatePassSerial = _TblJobMaster.GatePassSerial;
                value.GatePassNo = _TblJobMaster.GatePassNo;
                value.SessionYear = _TblJobMaster.SessionYear;
                _context.TblGatePassMaster.Add(value);
                _context.SaveChanges();
                aPIPostResponse.DocId = value.GatePassMasterID;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = DateTime.Now;
                aPIPostResponse.DocType = "Gate Pass";
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

      
        //[HttpPost]
        //[Route("GatePassChild")]
        //public IActionResult GatePassChild([FromBody] OrderSearch _search)
        //{
        //    try
        //    {
                
        //        var tblGatePassChild = _context.TblGatePassChild.Select(a => a.JobCardChildID).ToList();
        //        IQueryable<ViewForGatePassChild> query = _context.ViewForGatePassChild.Where(x=>!tblGatePassChild.Contains(x.JobCardChildID));
             
        //        if (_search.PartyID> 0)
        //            query = query.Where(x => x.PartyId ==_search.PartyID);
        //        if (_search.JobDescriptionID > 0)
        //            query = query.Where(x => x.JobDescriptionID == _search.JobDescriptionID);
        //        if (_search.PrintId > 0)
        //            query = query.Where(x => x.PrintId == _search.PrintId);
        //        if (!string.IsNullOrEmpty(_search.JobNo))
        //            query = query.Where(x => x.JobNo.Contains(_search.JobNo));
        //        if (_search.ChkJobDateFromInt == 1 && _search.ChkJobDateToInt == 1)
        //            query = query.Where(x => x.JobDate >= (_search.JobDateFrom) && x.JobDate <= _search.JobDateTo);
        //        if (_search.ChkJobDateFromInt == 1 && _search.ChkJobDateToInt == 0)
        //            query = query.Where(x => x.JobDate == (_search.JobDateFrom));

        //        if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
        //            query = query.Where(x => x.DeliveryDate >= (_search.DeliveryDateFrom) && x.DeliveryDate <= _search.DeliveryDateTo);
        //        if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
        //            query = query.Where(x => x.DeliveryDate == (_search.DeliveryDateFrom));

        //        query = query.OrderBy(x => x.JobCardMasterID).ThenBy(x => x.DeliveryDate).ThenBy(x => x.JobCardChildID).ThenBy(x => x.Sno);

        //        return Ok(query);

               
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("ViewGatePassList")]
        public IActionResult ViewGatePassList([FromBody] GatePassSearch _search)
        {
            try
            {
               
                IQueryable<ViewGatePassList> query = _context.ViewGatePassList;

                if (_search.SupplierId > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierId);
                if (_search.GatePassType > 0)
                    query = query.Where(x => x.GatePassTypeId == _search.GatePassType);
                if (!string.IsNullOrEmpty(_search.GatePassNo))
                    query = query.Where(x => x.GatePassNo.Contains(_search.GatePassNo));
                if (!string.IsNullOrEmpty(_search.VehicleNo))
                    query = query.Where(x => x.VehicleNo.Contains(_search.VehicleNo));
                if (_search.ChkGatePassDateFromInt == 1 && _search.ChkGatePassDateToInt == 1)
                    query = query.Where(x => x.GatePassDate >= (_search.GatePassDateFrom) && x.GatePassDate <= _search.GatePassDateTo);
                if (_search.ChkGatePassDateFromInt == 1 && _search.ChkGatePassDateToInt == 0)
                    query = query.Where(x => x.GatePassDate == (_search.GatePassDateFrom));

                query = query.OrderByDescending(x => x.GatePassMasterID).ThenBy(x=> x.GatePassChildID);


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
        [Route("GetGatePassPrint/{id}")]
        public IQueryable<ViewGatePassList> GetQuotationPrint(long id)
        {
            return _context.ViewGatePassList.Where(x => x.GatePassMasterID == id).AsQueryable();
        }

        [Route("DeleteGatePass/{id}")]
        public IActionResult DeleteGatePass(int id)
        {
            var existingMaster = _context.TblGatePassMaster.Where(x => x.GatePassMasterID == id).Include(x => x.TblGatePassChild).FirstOrDefault();
            if (existingMaster != null)
            {
                _context.TblGatePassMaster.RemoveRange(existingMaster);

                _context.SaveChanges();
                return Ok("Record Deleted");
            }
            else
            {
                return NotFound();
            }
        }
     
        //[Route("GetGatePassItemsList/{OrderId}")]
        //public IActionResult GetGatePassItemsList(long OrderId)
        //{
        //    try
        //    {
        //        var tblGatePassChild = _context.TblInstallationGatePassDetails.Select(a => a.GatePassChildID).ToList();
        //        IQueryable<ViewInstallationGatePassList> query = _context.ViewInstallationGatePassList.Where(x => !tblGatePassChild.Contains(x.GatePassChildID));

        //        if (OrderId > 0)
        //        {
        //            query = query.Where(x => x.GatePassMasterID == OrderId);
        //        }
        //        else
        //        {
        //            query = query.OrderBy(x => x.GatePassMasterID).ThenBy(x => x.GatePassNo);
        //        }

             

        //        return Ok(query);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

       
        //[Route("DesignApprovalsave")]
        //[HttpPost]
        //public IActionResult DesignApprovalsave([FromBody] TblInstallationGatePassDetails value)
        //{
        //    try
        //    {
        //        long PaymentId = 0;
        //        TblInstallationGatePassDetails _otblsalePayment = new TblInstallationGatePassDetails();
        //        _otblsalePayment = _context.TblInstallationGatePassDetails.OrderBy(x => x.InstallationGatePassID).LastOrDefault();
        //        PaymentId = (_otblsalePayment == null ? 0 : _otblsalePayment.InstallationGatePassID) + 1;
        //        value.InstallationGatePassID = PaymentId;
        //        _context.TblInstallationGatePassDetails.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        
       
        #endregion
    }
}
