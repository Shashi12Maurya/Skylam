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
    public class GRNController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;

        public GRNController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        public IQueryable<ViewGRNMaster> Get()
        {
            return _context.ViewGRNMaster.Where(x => x.CancelStatus == 0)       //list of Not canceled grn
                .OrderByDescending(x => x.GRNID).AsQueryable();
        }

        [Route("GetViewGRNMaster/{grnid}")]
        public IActionResult GetViewGRNMaster(long grnid)
        {
            return Ok(_context.ViewGRNMaster.Where(x => x.CancelStatus == 0 && x.GRNID == grnid)
                .OrderByDescending(x => x.GRNID).FirstOrDefault());
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {
                return Ok(_context.GRNMaster.Where(x => x.GRNID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetList")]
        public IActionResult GetList(string search)
        {
            try
            {
                long GrnID = 0;
                var lastgrnId = _context.GRNMaster.OrderBy(x => x.GRNID).LastOrDefault();
                GrnID = (lastgrnId == null ? 0 : lastgrnId.GRNID);

                if (string.IsNullOrEmpty(search))
                {
                    if (GrnID > 20)
                    {
                        return Ok(_context.ViewGRN.Where(x => x.CancelStatus == 0 && x.GRNID > GrnID - 20)
                       .OrderByDescending(x => x.GRNID)
                       .ThenBy(x => x.SNo));
                    }
                    else
                    {
                        return Ok(_context.ViewGRN.Where(x => x.CancelStatus == 0)
                        .OrderByDescending(x => x.GRNID)
                        .ThenBy(x => x.SNo));
                    }
                }
                else
                {
                    var grnid_list = _context.ViewGRN
                                     .Where(x => (x.CancelStatus == 0) && (x.GRNNO.Contains(search) || x.PONO.Contains(search) || x.SupplierName.Contains(search) || x.BillNo.Contains(search) || x.ChallanNo.Contains(search)))
                                    .Select(x => x.GRNID).ToArray();

                    var GRN = _context.ViewGRN
                                    .Where(x => grnid_list.Contains(x.GRNID))
                                    .OrderByDescending(x => x.GRNID)
                                    .ThenBy(x => x.SNo);
                    return Ok(GRN);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetListCancel")]
        public IActionResult GetListCancel(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                {
                   
                        return Ok(_context.ViewGRN.Where(x => x.CancelStatus == 1)       //list of canceled grn
                                .OrderByDescending(x => x.GRNID)
                                .ThenBy(x => x.SNo));
                }
                else
                {
                    var grnlist = _context.ViewGRN
                                    .Where(x => (x.CancelStatus == 1) && (x.GRNNO.Contains(search) || x.PONO.Contains(search) || x.SupplierName.Contains(search) || x.BillNo.Contains(search) || x.ChallanNo.Contains(search)))
                                    .ToList();

                    return Ok(grnlist);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewGRNID")]
        public IActionResult GetNewGRNID()
        {
            try
            {
                long GrnID = 0;
                var lastgrnId = _context.GRNMaster.OrderBy(x => x.GRNID).LastOrDefault();
                GrnID = (lastgrnId == null ? 0 : lastgrnId.GRNID) + 1;
                return Ok(GrnID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewGRNChildID")]
        public IActionResult GetNewGRNChildID()
        {
            try
            {
                long grnChildId = 0;
                var lastGrnChild = _context.GRNChild.OrderBy(x => x.GRNChildID).LastOrDefault();
                grnChildId = (lastGrnChild == null ? 0 : lastGrnChild.GRNChildID) + 1;
                return Ok(grnChildId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewGRNSerial")]
        public IActionResult GetNewGRNSerial()
        {
            try
            {
                string session = API.Helper.Create_Session();
                long Serial = 0;
                var FirstRecord = _context.GRNMaster.OrderBy(x => x.GRNID).FirstOrDefault();
               
					var FormSettings = _context.GRNSetUp.OrderBy(x => x.GRNSetUpID).FirstOrDefault();

					
                    var LastRecord = _context.GRNMaster.Where(x => x.SessionYear == session).OrderBy(x => x.GRNSerial).LastOrDefault();
                    Serial = (LastRecord == null ? 0 : LastRecord.GRNSerial) + 1;
                
                return Ok(Serial);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewGRNNO")]
        public IActionResult GetNewGRNNO()
        {
            try
            {
                string session = API.Helper.Create_Session();
                long Serial = 0;
                var FirstRecord = _context.GRNMaster.OrderBy(x => x.GRNID).FirstOrDefault();
				// var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "GRN").FirstOrDefault();
				var FormSettings = _context.GRNSetUp.OrderBy(x => x.GRNSetUpID).FirstOrDefault();
				
                    var LastRecord = _context.GRNMaster.Where(x => x.SessionYear == session).OrderBy(x => x.GRNSerial).LastOrDefault();
                    Serial = (LastRecord == null ? 0 : LastRecord.GRNSerial) + 1;
               

                String DisplayString = FormSettings.GRNPrefix + "/" + session + "/";
                switch (3)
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
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPONoList/{suppid}")]
        public IActionResult GetPONoList(long suppid)
        {
            try
            {
                object PoNoList;
                PoNoList = _context.ViewPOForGRN.Where(x => x.SID == suppid && x.Balance > 0)
                                         .OrderBy(x => x.POID)
                                         .Select(x => new { Id = x.POID, Value = x.PONO }).Distinct().ToList();
                return Ok(PoNoList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        //[Route("GetPONoList/{suppid}")]
        //public IActionResult GetPONoList(long suppid)
        //{
        //    try
        //    {
        //        object PoNoList;
        //        PoNoList = _context.ViewPOMaster.Where(x => x.Sid == suppid && x.CancelStatus == 0)
        //                                 .OrderBy(x => x.Poid)
        //                                 .Select(x => new { Id = x.Poid, Value = x.Pono }).ToList();
        //        return Ok(PoNoList);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetPoChildRecord/{poid}")]
        public IActionResult GetPoChildRecord(long poid)
        {
            try
            {   // earlier ViewPOChild
                var pochildrecord = _context.ViewPOForGRN.Where(x => x.POID == poid).OrderBy(x => x.POChildID).ToList();
                return Ok(pochildrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMultiPOChildRecord")]
        public IActionResult GetMultiPOChildRecord(long[] poids)
        {
            try
            {
                var pochildrecord = _context.ViewPOForGRN.Where(x => poids.Contains(x.POID)).OrderBy(x => x.POChildID).ToList();
                return Ok(pochildrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetNewGRNNo")]
        public IActionResult GetNewGRNNo([FromBody] GRNMaster _oGRNMaster)
        {
            GRNMaster _GRNMaster = new GRNMaster();
            _GRNMaster = NewGRNNo(_oGRNMaster);
            return Ok(_GRNMaster);
        }

        public GRNMaster NewGRNNo(GRNMaster _oGRNMaster)
        {
            GRNMaster _lastGRNMaster = new GRNMaster();
            GRNMaster _returnGRNMaster = new GRNMaster();
            long GRNSerial = 0;

            try
            {
                var FirstRecord = _context.GRNMaster.OrderBy(x => x.GRNID).FirstOrDefault();
				//   var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "GRN").FirstOrDefault();

				var FormSettings = _context.GRNSetUp.OrderBy(x => x.GRNSetUpID).FirstOrDefault();
				string session = API.Helper.Create_Session_FromDate(Convert.ToDateTime(_oGRNMaster.GRNDate));
                // string shortsession = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oGRNMaster.GRNDate));
                _lastGRNMaster = _context.GRNMaster.OrderBy(x => x.GRNDate).LastOrDefault();
                DateTime lastGRNDate = (_lastGRNMaster == null ? DateTime.Now.Date : _lastGRNMaster.GRNDate);


                        var GRNdetails = _context.GRNMaster.Where(x => x.SessionYear == session).OrderBy(x => x.GRNSerial).LastOrDefault();
                        GRNSerial = (GRNdetails == null ? 0 : GRNdetails.GRNSerial) + 1;
                        //GRNSerial = _context.GRNMaster.Where(x => x.SessionYear == session).Max(x => x.GRNSerial);
                        //GRNSerial++;
                    
                    String GRNNO = FormSettings.GRNPrefix + "/" + session + "/";
                    switch (3)
                    {
                        case 3:
                            GRNNO += string.Format("{0:000}", GRNSerial);
                            break;
                        case 4:
                            GRNNO += string.Format("{0:0000}", GRNSerial);
                            break;
                        case 5:
                            GRNNO += string.Format("{0:00000}", GRNSerial);
                            break;
                        default:
                            break;
                    }
                    long GRNID = 0;
                    var lastGRNMaster = _context.GRNMaster.OrderBy(x => x.GRNID).LastOrDefault();
                    GRNID = (lastGRNMaster == null ? 0 : lastGRNMaster.GRNID) + 1;

                    _returnGRNMaster.GRNNO = GRNNO;
                    _returnGRNMaster.GRNSerial = GRNSerial;
                    _returnGRNMaster.SessionYear = session;
                    _returnGRNMaster.GRNID = GRNID;
              
            }
            catch (Exception ex)
            {

            }
            return _returnGRNMaster;
        }
        //[HttpPost]
        //[Route("GetNewGRNNo")]
        //public IActionResult GetNewGRNNo([FromBody] GRNMaster _oGRNMaster)
        //{
        //    GRNMaster _GRNMaster = new GRNMaster();
        //    _GRNMaster = NewGRNNo(_oGRNMaster);
        //    return Ok(_GRNMaster);
        //}

        //public GRNMaster NewGRNNo(GRNMaster _oGRNMaster)
        //{
        //    GRNMaster _lastGRNMaster = new GRNMaster();
        //    GRNMaster _returnGRNMaster = new GRNMaster();
        //    long GRNSerial = 0;

        //    try
        //    {
        //        var FirstRecord = _context.GRNMaster.OrderBy(x => x.GRNID).FirstOrDefault();
        //        var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "GRN").FirstOrDefault();

        //        string session = API.Helper.Create_Session_FromDate(Convert.ToDateTime(_oGRNMaster.GRNDate));
        //        _lastGRNMaster = _context.GRNMaster.OrderBy(x => x.GRNDate).LastOrDefault();


        //        if (_oGRNMaster.GRNDate < _lastGRNMaster.GRNDate)
        //        {
        //            if (FormSettings.IsBackDateAllow == 0) // isbackdateallow
        //            {
        //                _returnGRNMaster.GRNID = 9999;
        //                _returnGRNMaster.Remark = "GRN date must be grator or equal to previous GRN No. ,Please check your GRN date.";
        //                _returnGRNMaster.GRNDate = _oGRNMaster.GRNDate;
        //            }
        //            else
        //            {
        //                if (FirstRecord == null)
        //                {
        //                    GRNSerial = FormSettings.StartingNumber;
        //                }
        //                else
        //                {
        //                    var lastMasterData = _context.GRNMaster.Where(x => x.SessionYear == session && x.GRNDate <= _oGRNMaster.GRNDate).OrderBy(x => x.GRNSerial).LastOrDefault();
        //                    GRNSerial = (lastMasterData == null ? 0 : lastMasterData.GRNSerial) + 1;
        //                }

        //                String GRNNO = FormSettings.Prefix + "/" + session + "/";
        //                switch (FormSettings.NoOfDigits)
        //                {
        //                    case 3:
        //                        GRNNO += string.Format("{0:000}", GRNSerial);
        //                        break;
        //                    case 4:
        //                        GRNNO += string.Format("{0:0000}", GRNSerial);
        //                        break;
        //                    case 5:
        //                        GRNNO += string.Format("{0:00000}", GRNSerial);
        //                        break;
        //                    default:
        //                        break;
        //                }

        //                long GRNID = 0;
        //                var lastGrnMaster = _context.GRNMaster.OrderBy(x => x.GRNID).LastOrDefault();
        //                GRNID = (lastGrnMaster == null ? 0 : lastGrnMaster.GRNID) + 1;
        //                _returnGRNMaster.GRNNO = GRNNO;
        //                _returnGRNMaster.GRNSerial = GRNSerial;
        //                _returnGRNMaster.SessionYear = session;
        //                _returnGRNMaster.GRNID = GRNID;
        //            }
        //        }
        //        else
        //        {
        //            if (FirstRecord == null)
        //            {
        //                GRNSerial = FormSettings.StartingNumber;
        //            }
        //            else
        //            {
        //               var lastMasterData = _context.GRNMaster.Where(x => x.SessionYear == session).OrderBy(x => x.GRNSerial).LastOrDefault();
        //                GRNSerial = (lastMasterData == null ? 0 : lastMasterData.GRNSerial) + 1;
        //            }
        //            String GRNNO = FormSettings.Prefix + "/" + session + "/";
        //            switch (FormSettings.NoOfDigits)
        //            {
        //                case 3:
        //                    GRNNO += string.Format("{0:000}", GRNSerial);
        //                    break;
        //                case 4:
        //                    GRNNO += string.Format("{0:0000}", GRNSerial);
        //                    break;
        //                case 5:
        //                    GRNNO += string.Format("{0:00000}", GRNSerial);
        //                    break;
        //                default:
        //                    break;
        //            }

        //            long GRNID = 0;
        //            var lastGrnMaster = _context.GRNMaster.OrderBy(x => x.GRNID).LastOrDefault();
        //            GRNID = (lastGrnMaster == null ? 0 : lastGrnMaster.GRNID) + 1;
        //            _returnGRNMaster.GRNNO = GRNNO;
        //            _returnGRNMaster.GRNSerial = GRNSerial;
        //            _returnGRNMaster.SessionYear = session;
        //            _returnGRNMaster.GRNID = GRNID;
        //        }


        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return _returnGRNMaster;
        //}
        [HttpPost]
        public IActionResult Post([FromBody] GRNMaster value)
        {
            try
            {




				var _oGRNSetUp = _context.GRNSetUp.FirstOrDefault();
				if (_oGRNSetUp.NeedApproval == 1)
				{
					var _oUserDetails = _context.UserDetails.Where(x => x.UserName == _oGRNSetUp.UserName).FirstOrDefault();
					if (_oUserDetails != null)
					{
						if (value.UserID == _oUserDetails.UserId)
						{
							value.GRNApprovalById = value.UserID;
							value.GRNApprovalStatus = 1;
						}
						else
						{
							value.GRNApprovalById = 0;
							value.GRNApprovalStatus = 0;
						}
					}
					else
					{

						value.GRNApprovalById = 0;
						value.GRNApprovalStatus = 0;
					}
				}
				else
				{
					value.GRNApprovalStatus = 1;
					value.GRNApprovalById = value.UserID;
				}
				APIPostResponse aPIPostResponse = new APIPostResponse();
                GRNMaster _GRNMaster = new GRNMaster();
                _GRNMaster = NewGRNNo(value);
                if (_GRNMaster.GRNID == 9999)
                {
                    aPIPostResponse.DocType = "GRN";
                    aPIPostResponse.DocId = _GRNMaster.GRNID;
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocDate = _GRNMaster.GRNDate;
                    aPIPostResponse.Message = _GRNMaster.Remark;
                    return Ok(aPIPostResponse);
                }
                else
                {
                    value.GRNID = _GRNMaster.GRNID;
                    value.GRNSerial = _GRNMaster.GRNSerial;
                    value.GRNNO = _GRNMaster.GRNNO;
                    value.SessionYear = _GRNMaster.SessionYear;
                }
                value.GRNApprovalById = 0;
                value.GRNApprovalDate = DateTime.Now;
                value.GRNApprovalStatus = 0;

                long grnChildId = 0;
                var lastGrnChild = _context.GRNChild.OrderBy(x => x.GRNChildID).LastOrDefault();
                grnChildId = (lastGrnChild == null ? 0 : lastGrnChild.GRNChildID) + 1;
                foreach (GRNChild onerow in value.GRNChild)
                {
                    onerow.GRNChildID = grnChildId;
                    onerow.GRNID = _GRNMaster.GRNID;
                    grnChildId++;
                }
                var lastGRNJWRMComsumption = _context.GRNJWRMComsumption.OrderBy(x => x.GRNJWRMComsumptionId).LastOrDefault();
                long id = (lastGRNJWRMComsumption == null ? 0 : lastGRNJWRMComsumption.GRNJWRMComsumptionId) + 1;

                for (int i = 0; i < value.GRNJWRMComsumption.Count; i++)
                {
                    value.GRNJWRMComsumption.ElementAt(i).GRNJWRMComsumptionId = id;
                    id++;
                }
                // DateTime  LastDateOfGRN_AgainstSession = _context.GRNMaster.Where(x => x.SessionYear == value.SessionYear).Max(x => x.GRNDate);
                List<GRNMaster> _oGRNMasters = new List<GRNMaster>();
                _oGRNMasters = _context.GRNMaster.Where(x => x.SessionYear == value.SessionYear && x.GRNDate > value.GRNDate).ToList();
                foreach (GRNMaster onerow in _oGRNMasters)
                {

                    //GRNMaster _ogrn = new GRNMaster();
                    onerow.GRNSerial = onerow.GRNSerial + 1;
                    string GRNNO = "LMI/GRN" + "/" + value.SessionYear + "/" + string.Format("{0:0000}", onerow.GRNSerial);
                    onerow.GRNNO = GRNNO;

                }
                _context.GRNMaster.UpdateRange(_oGRNMasters);

                _context.GRNMaster.Add(value);

                _context.SaveChanges();
                aPIPostResponse.DocType = "GRN";
                aPIPostResponse.DocId = _GRNMaster.GRNID;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = _GRNMaster.GRNDate;
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] GRNMaster value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();

                var existingGRN = _context.GRNMaster
                    .Where(x => x.GRNID == value.GRNID)
                    .Include(x => x.GRNChild)
                    .FirstOrDefault();
                if (existingGRN != null)
                {
                    // Update parent
                    _context.Entry(existingGRN).CurrentValues.SetValues(value);
                    //List<GRNChild> newChild = new List<GRNChild>();
                    //newChild = existingGRN.GRNChild.ToList();
                    foreach (var ExistingChild in value.GRNChild)
                    {
                        var _grnchild = existingGRN.GRNChild.Where(x => x.GRNChildID == ExistingChild.GRNChildID).FirstOrDefault();
                        if (_grnchild != null)
                        {
                            _grnchild.GRNQty = ExistingChild.GRNQty;
                            _grnchild.LotNo = ExistingChild.LotNo;
                            _grnchild.GRNQtySuppUnit = ExistingChild.GRNQtySuppUnit;
                            _grnchild.GRNQtySide = ExistingChild.GRNQtySide;
                            _grnchild.Rate = ExistingChild.Rate;
                            _grnchild.Amount = ExistingChild.Amount;

                            _grnchild.FUnitRate = ExistingChild.FUnitRate;
                            _grnchild.HSNCode = ExistingChild.HSNCode;
                            _grnchild.TaxId = ExistingChild.TaxId;

                            _grnchild.CGSTPer = ExistingChild.CGSTPer;
                            _grnchild.CGSTAmt = ExistingChild.CGSTAmt;

                            _grnchild.SGSTPer = ExistingChild.SGSTPer;
                            _grnchild.SGSTAmt = ExistingChild.SGSTAmt;

                            _grnchild.IGSTPer = ExistingChild.IGSTPer;
                            _grnchild.IGSTAmt = ExistingChild.IGSTAmt;

                            _grnchild.AmtAfterTax = ExistingChild.AmtAfterTax;

                            _grnchild.PO_JobWork = ExistingChild.PO_JobWork;
                            _grnchild.PO_JW_Number = ExistingChild.PO_JW_Number;
                            _grnchild.SupplierID = ExistingChild.SupplierID;
                            _context.GRNChild.Update(_grnchild);
                        }

                    }

                    _context.SaveChanges();
                    aPIPostResponse.DocType = "GRN";
                    aPIPostResponse.DocId = value.GRNID;
                    aPIPostResponse.Status = 200;
                    aPIPostResponse.DocDate = value.GRNDate;
                    aPIPostResponse.Message = "Record Updated";
                    return Ok(aPIPostResponse);
                }
                aPIPostResponse.DocType = "GRN";
                aPIPostResponse.DocId = value.GRNID;
                aPIPostResponse.Status = 400;
                aPIPostResponse.DocDate = value.GRNDate;
                aPIPostResponse.Message = "Record Not Found";
                return Ok(aPIPostResponse);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("PutGRNStatus/{grnid}")]
        public IActionResult PutGRNStatus(long grnid)
        {
            try
            {
                var existinggrn = _context.GRNMaster.Find(grnid);
                existinggrn.CancelStatus = 1;
                _context.GRNMaster.Update(existinggrn);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("PutStoreKeepingStatus/{grnid}")]
        //public IActionResult PutStoreKeepingStatus(long grnid)
        //{
        //    try
        //    {
        //        var existinggrn = _context.GRNMaster.Find(grnid);
        //        existinggrn.Verify = 1;
        //        _context.GRNMaster.Update(existinggrn);

        //        _context.SaveChanges();
        //        var result = "Record Save";
        //        return Ok(result);

        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetNewGRNFileId")]
        public IActionResult GetNewGRNFileId()
        {
            try
            {
                long GRNFileId = 0;
                var lastgrnFile = _context.GRNFile.OrderBy(x => x.GRNFileId).LastOrDefault();
                GRNFileId = (lastgrnFile == null ? 0 : lastgrnFile.GRNFileId) + 1;
                return Ok(GRNFileId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("PostGRNFile")]
        //public IActionResult PostGRNFile([FromBody]List<GRNFile> value)
        //{
        //    try
        //    {
        //        for (int i = 0; i < value.Count; i++)
        //        {
        //            _context.GRNFile.Add(value[i]);
        //        }
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}


        [HttpPost]
        [Route("GetGRNList")]
        public IActionResult GetGRNList([FromBody] GRNSearch _search)
        {
            try
            {
                IQueryable<ViewGRNList> query = _context.ViewGRNList;
                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchID == _search.BranchID);
                if (_search.RMCategoryID > 0)
                    query = query.Where(x => x.RMCategoryID == _search.RMCategoryID);
                if (_search.RMSubCategoryID > 0)
                    query = query.Where(x => x.RMSubCategoryID == _search.RMSubCategoryID);
                if (_search.SourceBranchId > 0)
                    query = query.Where(x => x.SourceBranchId == _search.SourceBranchId);
                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierID == _search.SupplierID);
                if (!string.IsNullOrEmpty(_search.GRNNO))
                    query = query.Where(x => x.GRNNO.Contains(_search.GRNNO));
                if (_search.MonthId > 0)
                    query = query.Where(x => x.GRNDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.GRNDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);
                if (!string.IsNullOrEmpty(_search.ChallanNo))
                    query = query.Where(x => x.ChallanNo.Contains(_search.ChallanNo));
                if (!string.IsNullOrEmpty(_search.BillNo))
                    query = query.Where(x => x.BillNo.Contains(_search.BillNo));
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.PONO.Contains(_search.PONO));
                if (!string.IsNullOrEmpty(_search.RMName))
                    query = query.Where(x => x.Name.Contains(_search.RMName) || x.Code.Contains(_search.RMName));
                if (_search.UserID > 0)
                    query = query.Where(x => x.UserId == _search.UserID);
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 1)
                    query = query.Where(x => x.GRNDate >= (_search.GRNDateFrom) && x.GRNDate <= _search.GRNDateTo);
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 0)
                    query = query.Where(x => x.GRNDate == (_search.GRNDateFrom));

                if (_search.PO_JW > 0)
                    query = query.Where(x => x.PO_JobWork == _search.PO_JW);

                query = query.OrderByDescending(x => x.GRNDate).ThenByDescending(x => x.GRNSerial);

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

        [HttpPost]
        [Route("CheckBillChallan")]
        public IActionResult CheckBillChallan([FromBody] GRNSearch GS)
        {
            try
            {
                IQueryable<GRNMaster> query = _context.GRNMaster.Where(x => x.SupplierID == GS.SupplierID && x.SessionYear == GS.Session_Year);
                if (GS.GRNId > 0)
                    query = query.Where(x => x.GRNID != GS.GRNId);
                if (GS.BillNo != "-")
                    query = query.Where(x => x.BillNo == GS.BillNo);
                if (GS.ChallanNo != "-")
                    query = query.Where(x => x.ChallanNo == GS.ChallanNo);

                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetGRNForPrint/{id}")]
        public IActionResult GetGRNForPrint(long id)
        {
            var result = _context.ViewGRN.Where(x => x.GRNID == id).OrderBy(x => x.SNo).ToList();
            return Ok(result);

        }

        [HttpGet]
        [Route("GetGRNFileRecord/{id}")]
        public IActionResult GetGRNFileRecord(long id)
        {
            try
            {
                var grnfile = _context.ViewGRNFile
                                        .Where(x => x.GRNId == id)
                                        .OrderBy(x => x.GRNFileId);
                return Ok(grnfile);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostGRNFile")]
        public IActionResult PostGRNFile([FromBody] GRNFile value)
        {
            try
            {
                _context.GRNFile.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteGRNFile/{id}")]
        public IActionResult DeleteGRNFile(long id)
        {
            var existing = _context.GRNFile.Find(id);
            if (existing != null)
            {
                _context.GRNFile.Remove(existing);
                _context.SaveChanges();
                return Ok("1");
            }
            else
            {
                return Ok("0");
            }

        }

        [HttpGet]
        [Route("GRNFileLocation/{id}")]
        public IActionResult GRNFileLocation(long id)
        {
            try
            {
                var filename = _context.GRNFile.Where(x => x.GRNFileId == id).Select(x => x.FileLocation).FirstOrDefault(); ;
                return Ok(filename);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMultiJWChildRecord")]
        public IActionResult GetMultiJWChildRecord(long[] issuermchangeid)
        {
            try
            {
                var pochildrecord = _context.ViewJWForGRN.Where(x => issuermchangeid.Contains(x.IssueRMChangeID)).OrderBy(x => x.IssueRMChangeItemID).ToList();
                return Ok(pochildrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMultiJWIssueRMList")]
        public IActionResult GetMultiJWIssueRMList(long[] issuermchangeid)
        {
            var record = _context.ViewIssueRmForChange.Where(x => issuermchangeid.Contains(x.IssueRMChangeID)).OrderBy(x => x.IssueRMChangeID).ToList();
            return Ok(record);
        }

        [HttpPost]
        [Route("GetPONoListAgainstDate")]
        public IActionResult GetPONoListAgainstDate([FromBody] GRNSearch search)
        {
            try
            {
                object PoNoList;
                PoNoList = _context.ViewPOForGRN.Where(x => x.SID == search.SupplierID && x.BranchId == search.BranchID && x.PODate <= search.GRNDateTo)
                                         .OrderBy(x => x.POID)
                                         .Select(x => new { Id = x.POID, Value = x.PONO }).Distinct().ToList();
                return Ok(PoNoList);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetJWNoListAgainstDate")]
        public IActionResult GetJWNoListAgainstDate([FromBody] GRNSearch search)
        {
            try
            {
                object PoNoList;
                PoNoList = _context.IssueRMforChangeMaster.Where(x => x.SupplierId == search.SupplierID && x.IssueRMChangeDate <= search.GRNDateTo)
                                         .OrderBy(x => x.IssueRMChangeID)
                                         .Select(x => new { Id = x.IssueRMChangeID, Value = x.IssueRMChangeNo }).ToList();
                return Ok(PoNoList);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPost]
        //[Route("GetGRNNo_Session")]
        //public IActionResult GetGRNNo_Session([FromBody]GRNMaster _oGRNMaster)
        //{
        //    try
        //    {
        //        DateTime LastDateOfGRN_AgainstSession;
        //        string session = API.Helper.Create_Session_FromDate(Convert.ToDateTime(_oGRNMaster.GRNDate));
        //        GRNMaster _GRNMaster = new GRNMaster();
        //        if(_oGRNMaster.GRNDate == DateTime.Now.Date)
        //        {
        //             LastDateOfGRN_AgainstSession = _context.GRNMaster.Where(x => x.SessionYear == session).Max(x => x.GRNDate);
        //        }
        //        else
        //        {
        //             LastDateOfGRN_AgainstSession = _context.GRNMaster.Where(x => x.SessionYear == session && x.GRNDate <= _oGRNMaster.GRNDate).Max(x => x.GRNDate);
        //        }

        //        long GRNSerial = 0;
        //        var FirstRecord = _context.GRNMaster.OrderBy(x => x.GRNID).FirstOrDefault();
        //        var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "GRN").FirstOrDefault();

        //        if (FirstRecord == null)
        //        {
        //            GRNSerial = FormSettings.StartingNumber;
        //        }
        //        else
        //        {
        //           // GRNSerial = _context.GRNMaster.Where(x => x.SessionYear == session).Max(x => x.GRNSerial);
        //            GRNSerial = _context.GRNMaster.Where(x => x.SessionYear == session && x.GRNDate == LastDateOfGRN_AgainstSession).Max(x => x.GRNSerial);
        //            GRNSerial++;
        //        }
        //        String GRNNO = FormSettings.Prefix + "/"+ session + "/";
        //        switch (FormSettings.NoOfDigits)
        //        {
        //            case 3:
        //                GRNNO += string.Format("{0:000}", GRNSerial);
        //                break;
        //            case 4:
        //                GRNNO += string.Format("{0:0000}", GRNSerial);
        //                break;
        //            case 5:
        //                GRNNO += string.Format("{0:00000}", GRNSerial);
        //                break;
        //            default:
        //                break;
        //        }

        //        long GRNID = _context.GRNMaster.Max(x => x.GRNID);
        //        GRNID++;

        //        _GRNMaster.GRNNO = GRNNO;
        //        _GRNMaster.GRNSerial = GRNSerial;
        //        _GRNMaster.SessionYear = session;
        //        _GRNMaster.GRNID = GRNID;
        //        _GRNMaster.EntryDate = LastDateOfGRN_AgainstSession;

        //        return Ok(_GRNMaster);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("GetSTINoListAgainstDate")]
        public IActionResult GetSTINoListAgainstDate([FromBody] GRNSearch search)
        {
            try
            {
                object STINoList;
                STINoList = _context.ViewForStockTransferIssueNo.Where(x => x.IssueToBranchId == search.GRNBranchID && x.IssueBranchId == search.SourceBranchId && x.StockTransferIssueDate <= search.GRNDateTo)
                                         .OrderBy(x => x.StockTransferIssueNo)
                                         .Select(x => new { Id = x.StockTransferIssueId, Value = x.StockTransferIssueNo }).ToList();
                return Ok(STINoList);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetMultiSTIChildRecord")]
        public IActionResult GetMultiSTIChildRecord(long[] StockTransferIssueId)
        {
            try
            {
                var STIchildrecord = _context.ViewStockTransferIssue.Where(x => StockTransferIssueId.Contains(x.StockTransferIssueId)).OrderBy(x => x.StockTransferIssueId).ToList();
                return Ok(STIchildrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteGRNChid/{id}")]
        public IActionResult DeleteGRNChid(long id)
        {

            var existingstore = _context.StoreKeepingChild.Where(x => x.GRNChildID == id).OrderBy(x => x.GRNChildID).LastOrDefault();


            if (existingstore == null)
            {
                var existing = _context.GRNChild.Find(id);
                _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                int Count = _context.GRNChild.Where(x => x.GRNID == existing.GRNID).Count();
                if (Count > 1)
                {

                    DelLog_GRNChild _grnchild = new DelLog_GRNChild();
                    _grnchild.GRNChildID = existing.GRNChildID;
                    _grnchild.GRNID = existing.GRNID;
                    _grnchild.POChildID = existing.POChildID;
                    _grnchild.RItem_Id = existing.RItem_Id;
                    _grnchild.GRNQty = existing.GRNQty;
                    _grnchild.LotNo = existing.LotNo;
                    _grnchild.SNo = existing.SNo;
                    _grnchild.GRNQtySuppUnit = existing.GRNQtySuppUnit;
                    _grnchild.GRNQtySide = existing.GRNQtySide;
                    _grnchild.Rate = existing.Rate;
                    _grnchild.Amount = existing.Amount;

                    _grnchild.FUnitRate = existing.FUnitRate;
                    _grnchild.HSNCode = existing.HSNCode;
                    _grnchild.TaxId = existing.TaxId;

                    _grnchild.CGSTPer = existing.CGSTPer;
                    _grnchild.CGSTAmt = existing.CGSTAmt;

                    _grnchild.SGSTPer = existing.SGSTPer;
                    _grnchild.SGSTAmt = existing.SGSTAmt;

                    _grnchild.IGSTPer = existing.IGSTPer;
                    _grnchild.IGSTAmt = existing.IGSTAmt;

                    _grnchild.AmtAfterTax = existing.AmtAfterTax;

                    _grnchild.PO_JobWork = existing.PO_JobWork;
                    _grnchild.PO_JW_Number = existing.PO_JW_Number;
                    _grnchild.SupplierID = existing.SupplierID;
                    _grnchild.DelUserId = _UserTokenInfo.UserID;
                    _grnchild.DelDateTime = DateTime.Now;

                    _context.DelLog_GRNChild.Add(_grnchild);
                    _context.GRNChild.Remove(existing);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    var existingmaster = _context.GRNMaster.Find(existing.GRNID);
                    DelLog_GRNChild _grnchild = new DelLog_GRNChild();
                    _grnchild.GRNChildID = existing.GRNChildID;
                    _grnchild.GRNID = existing.GRNID;
                    _grnchild.POChildID = existing.POChildID;
                    _grnchild.RItem_Id = existing.RItem_Id;
                    _grnchild.GRNQty = existing.GRNQty;
                    _grnchild.LotNo = existing.LotNo;
                    _grnchild.SNo = existing.SNo;
                    _grnchild.GRNQtySuppUnit = existing.GRNQtySuppUnit;
                    _grnchild.GRNQtySide = existing.GRNQtySide;
                    _grnchild.Rate = existing.Rate;
                    _grnchild.Amount = existing.Amount;

                    _grnchild.FUnitRate = existing.FUnitRate;
                    _grnchild.HSNCode = existing.HSNCode;
                    _grnchild.TaxId = existing.TaxId;

                    _grnchild.CGSTPer = existing.CGSTPer;
                    _grnchild.CGSTAmt = existing.CGSTAmt;

                    _grnchild.SGSTPer = existing.SGSTPer;
                    _grnchild.SGSTAmt = existing.SGSTAmt;

                    _grnchild.IGSTPer = existing.IGSTPer;
                    _grnchild.IGSTAmt = existing.IGSTAmt;

                    _grnchild.AmtAfterTax = existing.AmtAfterTax;

                    _grnchild.PO_JobWork = existing.PO_JobWork;
                    _grnchild.PO_JW_Number = existing.PO_JW_Number;
                    _grnchild.SupplierID = existing.SupplierID;
                    _grnchild.DelUserId = _UserTokenInfo.UserID;
                    _grnchild.DelDateTime = DateTime.Now;

                    _context.DelLog_GRNChild.Add(_grnchild);
                    //Delete GRNChild Data
                    _context.GRNChild.Remove(existing);

                    var existingfile = _context.GRNFile.Find(existing.GRNID);
                    if (existingfile != null)
                    {
                        DelLog_GRNFile _grnfile = new DelLog_GRNFile();
                        //Delete GRNFile Data
                        _grnfile.GRNId = existingfile.GRNId;
                        _grnfile.FileLocation = existingfile.FileLocation;
                        _grnfile.FileName = existingfile.FileName;
                        _grnfile.UploadDate = DateTime.Now;
                        _grnfile.IsPhoto = 1;
                        _grnfile.UserId = existingfile.UserId;
                        _grnfile.SessionYear = existingfile.SessionYear;
                        _grnfile.DocumentTypeId = existingfile.DocumentTypeId;
                        _grnchild.DelUserId = _UserTokenInfo.UserID;
                        _grnfile.DelDateTime = DateTime.Now;
                        _context.DelLog_GRNFile.Add(_grnfile);
                        _context.GRNFile.Remove(existingfile);
                    }
                    //Delete GRNMaster Data

                    DelLog_GRNMaster grnMaster = new DelLog_GRNMaster();
                    grnMaster.GRNID = existingmaster.GRNID;
                    grnMaster.GRNNO = existingmaster.GRNNO;
                    grnMaster.GRNSerial = existingmaster.GRNSerial;
                    grnMaster.SessionYear = existingmaster.SessionYear;
                    grnMaster.PO_JobWork = existingmaster.PO_JobWork; // add line when working on JW GRN  //1 for PO, 2 For JW, 3 FOR Mannual,4 For StocktransferGRN

                    grnMaster.SupplierID = existingmaster.SupplierID;
                    grnMaster.POID = existingmaster.POID;
                    grnMaster.GRNDate = existingmaster.GRNDate;
                    grnMaster.BillNo = existingmaster.BillNo;
                    grnMaster.ChallanNo = existingmaster.ChallanNo;
                    grnMaster.VehicleNo = existingmaster.VehicleNo;
                    grnMaster.DriverName = existingmaster.DriverName;
                    grnMaster.Remark = existingmaster.Remark;
                    grnMaster.TotalQty = existingmaster.TotalQty;
                    grnMaster.TotalQtySUnit = existingmaster.TotalQtySUnit;
                    grnMaster.TotalQtySide = existingmaster.TotalQtySide;
                    grnMaster.TotalAmount = existingmaster.TotalAmount;
                    grnMaster.StoreID = existingmaster.StoreID;
                    grnMaster.POManual = 1; // 1 for PO;
                    grnMaster.Verify = existingmaster.Verify;
                    grnMaster.EntryDate = DateTime.Now.Date;
                    grnMaster.UserID = existingmaster.UserID;

                    grnMaster.FreightAmount = 0;
                    grnMaster.OtherAmoumt = 0;
                    grnMaster.GrandTotal = existingmaster.TotalAmtAfterTax;
                    grnMaster.ReferenceNumber = existingmaster.ReferenceNumber;
                    grnMaster.BranchId = existingmaster.BranchId;
                    grnMaster.BillDate = existingmaster.BillDate;
                    grnMaster.ChallanDate = existingmaster.ChallanDate;
                    grnMaster.ShopDetails = "-";

                    grnMaster.TotalCGSTAmt = existingmaster.TotalCGSTAmt;
                    grnMaster.TotalSGSTAmt = existingmaster.TotalSGSTAmt;
                    grnMaster.TotalIGSTAmt = existingmaster.TotalIGSTAmt;
                    grnMaster.TotalTaxAmt = existingmaster.TotalTaxAmt;
                    grnMaster.TotalAmtAfterTax = existingmaster.TotalAmtAfterTax;
                    grnMaster.SourceBranchId = existingmaster.SourceBranchId;
                    grnMaster.CID = existingmaster.CID;
                    grnMaster.CurrencyName = existingmaster.CurrencyName;
                    grnMaster.RSConversion = existingmaster.RSConversion;
                    grnMaster.CancelStatus = existingmaster.CancelStatus;
                    grnMaster.DelUserId = _UserTokenInfo.UserID;
                    grnMaster.DelDateTime = DateTime.Now;
                    _context.DelLog_GRNMaster.Add(grnMaster);
                    _context.GRNMaster.Remove(existingmaster);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
            }
            else
            {

                var existingstoremaster = _context.StoreKeepingMaster.Where(x => x.StoreKeepingID == existingstore.StoreKeepingID).OrderBy(x => x.StoreKeepingID).LastOrDefault();

                return Ok("This GRN is Allreday in StoreKeeping You Can't Delete. StoreKeeping NO:" + existingstoremaster.StoreKeepingNO.ToString() + " Date:" + existingstoremaster.StoreKeepingDate.ToString("dd/MMM/yyyy"));
            }

        }

        [HttpGet]
        [Route("GetGRNTypeList/{id}")]
        public IActionResult GetGRNTypeList(long id)
        {
            try
            {
                object PoNoList;
                if (id == 1)
                {

                    PoNoList = _context.GRNTypeDetails.Where(x => x.StockTransfer == 1)
                                             .OrderBy(x => x.GRNTypeId)
                                             .Select(x => new { Id = x.GRNTypeId, Value = x.GRNType }).ToList();
                }
                else
                {
                    PoNoList = _context.GRNTypeDetails
                                     .OrderBy(x => x.GRNTypeId)
                                     .Select(x => new { Id = x.GRNTypeId, Value = x.GRNType }).ToList();
                }

                return Ok(PoNoList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckForEditCurrency/{id}")]
        public IActionResult CheckForEditCurrency(long id)
        {

            var existingstore = _context.StoreKeepingMaster.Where(x => x.GRNID == id).OrderBy(x => x.GRNID).LastOrDefault();


            if (existingstore == null)
            {

                return Ok("200");

            }
            else
            {


                return Ok("This GRN is Allreday in StoreKeeping You Can't Edit. StoreKeeping NO:" + existingstore.StoreKeepingNO.ToString() + " Date:" + existingstore.StoreKeepingDate.ToString("dd/MMM/yyyy"));
            }

        }
        [HttpPost]
        [Route("UpdateGRNRate")]
        public IActionResult UpdateGRNRate([FromBody] GRNMaster value)
        {
            try
            {
                foreach (var child in value.GRNChild)
                {
                    var existing = _context.GRNChild.Where(x => x.GRNChildID == child.GRNChildID).SingleOrDefault();
                    if (existing != null)
                    {
                        existing.FUnitRate = child.Rate;

                        _context.GRNChild.Update(existing);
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

        [HttpPost]
        [Route("ViewGRNList")]
        public IActionResult ViewGRNList([FromBody] GRNSearch GRN)
        {
            List<ViewGRNList> record = new List<ViewGRNList>();
            try
            {
                var GRNBillChildIDs = _context.GRNBillChild.Select(x => x.GRNID).ToList();  
                IQueryable<ViewGRNList> query = _context.ViewGRNList;

                if (GRN.SupplierID > 0)
                    query = query.Where(x => x.SupplierID == GRN.SupplierID);

                query = query.Where(x => !GRNBillChildIDs.Contains(x.GRNID) && x.CancelStatus == 0).OrderByDescending(a => a.GRNID);
                record = query.ToList();
            }
            catch (Exception ex)
            {
                //return Ok(ex.InnerException);
            }
            return Ok(record);
        }

        [HttpPost]
        [Route("PostBillEntry")]
        public IActionResult PostBillEntry([FromBody] GRNBillMaster value)
        {
            try
            {
                long GRNBillID = 0;
                GRNBillMaster _oGRNBillMaster = new GRNBillMaster();
                _oGRNBillMaster = _context.GRNBillMaster.OrderBy(x => x.GRNBillID).LastOrDefault();
                GRNBillID = (_oGRNBillMaster == null ? 0 : _oGRNBillMaster.GRNBillID) + 1;
                value.GRNBillID = GRNBillID;
               
                long GRNBillChildID;
                GRNBillChild _oGRNBillChild = new GRNBillChild();
                _oGRNBillChild = _context.GRNBillChild.OrderBy(x => x.GRNBillChildID).LastOrDefault();
                GRNBillChildID = (_oGRNBillChild == null ? 0 : _oGRNBillChild.GRNBillChildID) + 1;
                foreach (var onerow in value.GRNBillChild)
                {
                    onerow.GRNBillChildID = GRNBillChildID;
                    GRNBillChildID++;
                }
                _context.GRNBillMaster.Add(value);
                _context.SaveChanges();
                var result = "Record Save";
                return Ok(result); 
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBillEntryForGRN/{grnid}")]
        public IActionResult GetBillEntryForGRN(long grnid)
        {
            try
            {
                return Ok(_context.ViewGRNBill.Where(x => x.GRNID == grnid).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("BalanceForGRNEntry")]
        public IActionResult BalanceForGRNEntry()
        {
            try
            {
                var GRNBillChildIDs = _context.GRNBillChild.Select(x => x.GRNID).ToList();
                var BalanceForGRNEntry = _context.ViewGRNList.Where(x => !GRNBillChildIDs.Contains(x.GRNID) && x.CancelStatus == 0).ToList();
                return Ok(BalanceForGRNEntry);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetGRNRMHistoryList/{ritemid}")]
        public IQueryable<ViewGRNList> GetGRNRMHistoryList(long ritemid)
        {
            return _context.ViewGRNList.Where(x => x.RItem_Id == ritemid).OrderByDescending(x => x.GRNID).AsQueryable();
        }

        [HttpPost]
        [Route("ViewGRNMasterList")]
        public IActionResult ViewGRNMasterList([FromBody] GRNSearch _search)
        {
            try
            {
                IQueryable<ViewGRNMasterList> query = _context.ViewGRNMasterList;
                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchId == _search.BranchID);
                //if (_search.SourceBranchId > 0)
                //    query = query.Where(x => x.SourceBranchId == _search.SourceBranchId);
                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierID == _search.SupplierID);
                if (!string.IsNullOrEmpty(_search.GRNNO))
                    query = query.Where(x => x.GRNNO.Contains(_search.GRNNO));
                if (_search.MonthId > 0)
                    query = query.Where(x => x.GRNDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.GRNDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);
                if (!string.IsNullOrEmpty(_search.ChallanNo))
                    query = query.Where(x => x.ChallanNo.Contains(_search.ChallanNo));
                if (!string.IsNullOrEmpty(_search.BillNo))
                    query = query.Where(x => x.BillNo.Contains(_search.BillNo));
                //if (!string.IsNullOrEmpty(_search.PONO))
                //    query = query.Where(x => x.PONO.Contains(_search.PONO));
                if (_search.UserID > 0)
                    query = query.Where(x => x.UserID == _search.UserID);
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 1)
                    query = query.Where(x => x.GRNDate >= (_search.GRNDateFrom) && x.GRNDate <= _search.GRNDateTo);
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 0)
                    query = query.Where(x => x.GRNDate == (_search.GRNDateFrom));
                if (_search.PO_JW > 0)
                    query = query.Where(x => x.PO_JobWork == _search.PO_JW);

                query = query.OrderByDescending(x => x.GRNDate).ThenByDescending(x => x.GRNSerial);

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
        [Route("GRNChildDetails/{id}")]
        public IQueryable<ViewGRN> GRNChildDetails(long id)
        {
            return _context.ViewGRN.Where(x => x.GRNID == id).OrderBy(x => x.SNo).AsQueryable();
        }

        [HttpDelete]
        [Route("DeleteGRN/{id}")]
        public IActionResult DeleteGRN(int id)
        {
            try
            {
                APIPostResponse _apiresponse = new APIPostResponse();
                _apiresponse.Status = 0;
                if (_apiresponse.Status == 0)
                {
                    var existingdetails = _context.StoreKeepingMaster.Where(x => x.GRNID == id).FirstOrDefault();
                    if (existingdetails != null)
                    {
                        _apiresponse.DocId = existingdetails.GRNID;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "StoreKeeping";
                        _apiresponse.Status = 1;
                        _apiresponse.Message = "StoreKeeping Found In GRN.You Can't delete.";
                        return Ok(_apiresponse);
                    }
                }
                if (_apiresponse.Status == 0)
                {
                    var existinggrn = _context.GRNMaster.Where(x => x.GRNID == id).Include(x => x.GRNChild).ToList();
                    if (existinggrn != null)
                    {
                        _context.GRNMaster.RemoveRange(existinggrn);
                        _context.SaveChanges();
                        _apiresponse.DocId = id;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "GRN";
                        _apiresponse.Status = 1;
                        _apiresponse.Message = "Record Deleted";
                    }
                    else
                    {
                        _apiresponse.DocId = id;
                        _apiresponse.DocDate = DateTime.Now.Date;
                        _apiresponse.DocType = "GRN";
                        _apiresponse.Status = 1;
                        _apiresponse.Message = "Not Found";
                        return Ok(_apiresponse);

                    }
                }
                return Ok(_apiresponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetGRNTax/{taxid}")]
        public IActionResult GetGRNTax(int taxid)
        {
            try
            {
                return Ok(_context.TaxDetails.Where(x => x.TaxId == taxid).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("LoadGRNApprovalList")]
        public IActionResult LoadGRNApprovalList([FromBody] GRNSearch _search)
        {
            try
            {

                IQueryable<ViewGRNApprovalList> query = _context.ViewGRNApprovalList;

                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchID == _search.BranchID);
                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierID == _search.SupplierID);
                if (!string.IsNullOrEmpty(_search.GRNNO))
                    query = query.Where(x => x.GRNNO.Contains(_search.GRNNO));
                if (!string.IsNullOrEmpty(_search.ChallanNo))
                    query = query.Where(x => x.ChallanNo.Contains(_search.ChallanNo));
                if (!string.IsNullOrEmpty(_search.BillNo))
                    query = query.Where(x => x.BillNo.Contains(_search.BillNo));
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 1)
                    query = query.Where(x => x.GRNDate >= (_search.GRNDateFrom) && x.GRNDate <= _search.GRNDateTo);
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 0)
                    query = query.Where(x => x.GRNDate == (_search.GRNDateFrom));
                if (_search.GRNApprovel != 2)
                {
                    if (_search.GRNApprovel == 0)
                        query = query.Where(x => x.GRNApprovalStatus == 0);
                    else
                        query = query.Where(x => x.GRNApprovalStatus > 0);
                }
                query = query.OrderByDescending(x => x.GRNID);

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
        [HttpPut]
        [Route("PutApprovedStatus")]
        public IActionResult PutApprovedStatus([FromBody] GRNMaster value)
        {
            try
            {

                var existingPO = _context.GRNMaster.Find(value.GRNID);
                if (existingPO != null)
                {
                    existingPO.GRNApprovalStatus = value.GRNApprovalStatus;
                    existingPO.GRNApprovalById = value.GRNApprovalById;
                    existingPO.GRNApprovalDate = value.GRNApprovalDate;
                    _context.GRNMaster.Update(existingPO);
                    _context.SaveChanges();
                }
                else
                {
                    return Ok("Record Not Found");
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GRNExtra")]
        public IActionResult GRNExtra()
        {
            try
            {
                return Ok(_context.GRNSetUp.FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
