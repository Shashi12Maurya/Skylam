using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class StoreKeepingController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string sort_session = "";
        string session = "";
        UserTokenInfo _UserTokenInfo;
        public StoreKeepingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            session = API.Helper.Create_Session();
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        public IQueryable<StoreKeepingMaster> Get()
        {
            return _context.StoreKeepingMaster
                .OrderByDescending(x => x.GRNID).AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {
                return Ok(_context.StoreKeepingMaster.Where(x => x.GRNID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("GetNewStoreKeepingID")]
        //public IActionResult GetNewStoreKeepingID()
        //{
        //    try
        //    {
        //        long StoreKeepingID = _context.StoreKeepingMaster.Max(x => x.StoreKeepingID);
        //        StoreKeepingID++;
        //        return Ok(StoreKeepingID);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[Route("GetNewStoreKeepingChildID")]
        //public IActionResult GetNewStoreKeepingChildID()
        //{
        //    try
        //    {
        //        long StoreKeepingChildID = _context.StoreKeepingChild.Max(x => x.StoreKeepingChildID);
        //        StoreKeepingChildID++;
        //        return Ok(StoreKeepingChildID);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[Route("GetNewStoreKeepingSerial")]
        //public IActionResult GetNewStoreKeepingSerial()
        //{
        //    try
        //    {
        //        string session = API.Helper.Create_Session();
        //        long SKSerial = 0;
        //        var lastsk = _context.StoreKeepingMaster.OrderBy(x => x.StoreKeepingSerial).Where(x => x.SessionYear == session).LastOrDefault();
        //        SKSerial = (lastsk == null ? 0 : lastsk.StoreKeepingSerial) + 1;
        //        return Ok(SKSerial);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[Route("GetNewStoreKeepingNO")]
        //public IActionResult GetNewStoreKeepingNO()
        //{
        //    try
        //    {
        //        string session = API.Helper.Create_Session();
        //        long SKSerial = 0;
        //        var lastsk = _context.StoreKeepingMaster.OrderBy(x => x.StoreKeepingSerial).Where(x => x.SessionYear == session).LastOrDefault();
        //        SKSerial = (lastsk == null ? 0 : lastsk.StoreKeepingSerial) + 1;

        //        String SKNO = "SB/SK/" + session + "/" + string.Format("{0:0000}", SKSerial) + "";
        //        return Ok(SKNO);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("GetGRNList")]
        public IActionResult GetGRNList([FromBody] StoreKeepingMaster _oStoreKeepingMaster)
        {
            try
            {
                object GrnNoList;
                GrnNoList = _context.GRNMaster.OrderBy(x => x.GRNID)
                            .Where(x => x.Verify == 0 && x.CancelStatus == 0 && x.GRNDate <= _oStoreKeepingMaster.StoreKeepingDate)
                            .Select(x => new { Id = x.GRNID, Value = x.GRNNO }).ToList();
                return Ok(GrnNoList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetNewStoreKeepingNO")]
        public IActionResult GetNewStoreKeepingNO([FromBody] StoreKeepingMaster _oStoreKeepingMaster)
        {
            StoreKeepingMaster _StoreKeepingMaster = new StoreKeepingMaster();
            _StoreKeepingMaster = NewStoreKeepingNO(_oStoreKeepingMaster);
            return Ok(_StoreKeepingMaster);
        }

        public StoreKeepingMaster NewStoreKeepingNO(StoreKeepingMaster _oStoreKeepingMaster)
        {

            StoreKeepingMaster _returnStoreKeepingMaster = new StoreKeepingMaster();
            long SKSerial = 0;

            try
            {
                long StoreKeepingID = 0;
                DateTime StorekeepingDate;
                var StoreKeepingMaster = _context.StoreKeepingMaster.OrderBy(x => x.StoreKeepingID).LastOrDefault();
                StoreKeepingID = (StoreKeepingMaster == null ? 0 : StoreKeepingMaster.StoreKeepingID) + 1;
                var FirstRecord = _context.StoreKeepingMaster.OrderBy(x => x.StoreKeepingID).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "SK").FirstOrDefault();

                string session = API.Helper.Create_Session_FromDate(Convert.ToDateTime(_oStoreKeepingMaster.StoreKeepingDate));
                StoreKeepingMaster _lastStoreKeepingMaster = _context.StoreKeepingMaster.OrderBy(x => x.StoreKeepingDate).LastOrDefault();
                if (_lastStoreKeepingMaster == null)
                {
                    StorekeepingDate = DateTime.Now.Date;
                }
                else
                {
                    StorekeepingDate = _lastStoreKeepingMaster.StoreKeepingDate;
                }

                if (_oStoreKeepingMaster.StoreKeepingDate < StorekeepingDate)
                {
                    if (FormSettings.IsBackDateAllow == 0) // isbackdateallow
                    {
                        _returnStoreKeepingMaster.StoreKeepingID = 9999;
                        _returnStoreKeepingMaster.Remark = "StoreKeeping date must be grator or equal to previous StoreKeeping No. ,Please check your StoreKeeping date.";
                        _returnStoreKeepingMaster.StoreKeepingDate = _oStoreKeepingMaster.StoreKeepingDate;
                    }
                    else
                    {
                        if (FirstRecord == null)
                        {
                            SKSerial = FormSettings.StartingNumber;
                        }
                        else
                        {
                            SKSerial = _context.StoreKeepingMaster.Where(x => x.SessionYear == session && x.StoreKeepingDate <= _oStoreKeepingMaster.StoreKeepingDate).OrderBy(x => x.StoreKeepingSerial).Select(x => x.StoreKeepingSerial).LastOrDefault();
                            SKSerial = SKSerial + 1;
                        }

                        String SKNO = FormSettings.Prefix + "/" + session + "/";
                        switch (FormSettings.NoOfDigits)
                        {
                            case 3:
                                SKNO += string.Format("{0:000}", SKSerial);
                                break;
                            case 4:
                                SKNO += string.Format("{0:0000}", SKSerial);
                                break;
                            case 5:
                                SKNO += string.Format("{0:00000}", SKSerial);
                                break;
                            default:
                                break;
                        }
                        _returnStoreKeepingMaster.StoreKeepingNO = SKNO;
                        _returnStoreKeepingMaster.StoreKeepingSerial = SKSerial;
                        _returnStoreKeepingMaster.SessionYear = session;
                        _returnStoreKeepingMaster.StoreKeepingID = StoreKeepingID;
                        _returnStoreKeepingMaster.StoreKeepingDate = _oStoreKeepingMaster.StoreKeepingDate;
                    }
                }
                else
                {
                    if (FirstRecord == null)
                    {
                        SKSerial = FormSettings.StartingNumber;
                    }
                    else
                    {
                        SKSerial = _context.StoreKeepingMaster.OrderBy(x => x.StoreKeepingSerial).Where(x => x.SessionYear == session).Select(x => x.StoreKeepingSerial).LastOrDefault();
                        SKSerial = SKSerial + 1;
                    }
                    String SKNO = FormSettings.Prefix + "/" + session + "/";
                    switch (FormSettings.NoOfDigits)
                    {
                        case 3:
                            SKNO += string.Format("{0:000}", SKSerial);
                            break;
                        case 4:
                            SKNO += string.Format("{0:0000}", SKSerial);
                            break;
                        case 5:
                            SKNO += string.Format("{0:00000}", SKSerial);
                            break;
                        default:
                            break;
                    }
                    _returnStoreKeepingMaster.StoreKeepingNO = SKNO;
                    _returnStoreKeepingMaster.StoreKeepingSerial = SKSerial;
                    _returnStoreKeepingMaster.SessionYear = session;
                    _returnStoreKeepingMaster.StoreKeepingID = StoreKeepingID;
                    _returnStoreKeepingMaster.StoreKeepingDate = _oStoreKeepingMaster.StoreKeepingDate;
                }


            }
            catch (Exception ex)
            {

            }
            return _returnStoreKeepingMaster;
        }

        [HttpPost]
        public IActionResult Post([FromBody] StoreKeepingMaster value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                if (value.StoreKeepingID > 0)
                {
                    var existingmasterrecord = _context.StoreKeepingMaster.Where(x => x.StoreKeepingID == value.StoreKeepingID).OrderBy(x => x.StoreKeepingID).LastOrDefault();
                    existingmasterrecord.StoreKeepingBY = value.StoreKeepingBY;
                    existingmasterrecord.Remark = value.Remark;
                    _context.StoreKeepingMaster.Update(existingmasterrecord);
                    foreach (var childsk in value.StoreKeepingChild.ToList())
                    {
                        var existingrecord = _context.StoreKeepingChild.Where(x => x.StoreKeepingChildID == childsk.StoreKeepingChildID).OrderBy(x => x.StoreKeepingChildID).LastOrDefault();

                        existingrecord.RackID = childsk.RackID;
                        existingrecord.StoreKeepingQty = childsk.StoreKeepingQty;
                        existingrecord.Side = childsk.Side;
                        _context.StoreKeepingChild.Update(existingrecord);
                    }
                }
                else
                {
                    StoreKeepingMaster _StoreKeepingMaster = new StoreKeepingMaster();
                    _StoreKeepingMaster = NewStoreKeepingNO(value);
                    if (_StoreKeepingMaster.StoreKeepingID == 9999)
                    {
                        aPIPostResponse.DocType = "StoreKeeping";
                        aPIPostResponse.DocId = _StoreKeepingMaster.StoreKeepingID;
                        aPIPostResponse.Status = 400;
                        aPIPostResponse.DocDate = _StoreKeepingMaster.StoreKeepingDate;
                        aPIPostResponse.Message = _StoreKeepingMaster.Remark;
                        return Ok(aPIPostResponse);
                    }
                    else
                    {
                        value.StoreKeepingID = _StoreKeepingMaster.StoreKeepingID;
                        value.StoreKeepingNO = _StoreKeepingMaster.StoreKeepingNO;
                        value.StoreKeepingSerial = _StoreKeepingMaster.StoreKeepingSerial;
                        value.SessionYear = _StoreKeepingMaster.SessionYear;
                    }

                    long childid = 0;
                    var childrecord = _context.StoreKeepingChild.OrderBy(x => x.StoreKeepingChildID).LastOrDefault();
                    childid = (childrecord == null ? 0 : childrecord.StoreKeepingChildID) + 1;
                    long RMCategoryId = 0;
                    long SerialNo = 0;
                    foreach (StoreKeepingChild child in value.StoreKeepingChild.OrderBy(x => x.RMCategoryId))
                    {
                        if (child.RMCategoryId != RMCategoryId)
                        {
                            RMCategoryId = child.RMCategoryId;

                            RMCategory _oRMCategory = _context.RMCategory.Where(x => x.CategoryID == child.RMCategoryId).FirstOrDefault();
                            var lastSerialNo = _context.StoreKeepingChild.Where(x => x.RMCategoryId == child.RMCategoryId).OrderBy(x => x.SerialNo).LastOrDefault();
                            SerialNo = (lastSerialNo == null ? 0 : lastSerialNo.SerialNo) + 1;
                            if (_oRMCategory.BatchStartNo > 0 && SerialNo == 1)
                            {
                                SerialNo = _oRMCategory.BatchStartNo;

                            }
                        }

                        child.StoreKeepingID = _StoreKeepingMaster.StoreKeepingID;
                        child.StoreKeepingChildID = childid;
                        child.SerialNo = (int)SerialNo;
                        childid++;
                        SerialNo++;
                    }
                    _context.StoreKeepingMaster.Add(value);
                }
                var GrnDetails = _context.GRNMaster.Where(x => x.GRNID == value.GRNID).OrderBy(x => x.GRNID).FirstOrDefault();
                if (GrnDetails != null)
                {
                    GrnDetails.Verify = 1;
                    _context.GRNMaster.Update(GrnDetails);
                }
                _context.SaveChanges();
                //_context.Database.ExecuteSqlRaw("SP_UpdateGRNVerify");

                aPIPostResponse.DocType = "StoreKeeping";
                aPIPostResponse.DocId = value.StoreKeepingID;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = value.StoreKeepingDate;
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);


            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] StoreKeepingMaster value)
        {
            try
            {
                var existingSK = _context.StoreKeepingMaster
                        .Where(x => x.StoreKeepingID == value.StoreKeepingID)
                        .Include(x => x.StoreKeepingChild)
                        .SingleOrDefault();

                if (existingSK != null)
                {
                    // Update parent
                    _context.Entry(existingSK).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var existingSKChild in existingSK.StoreKeepingChild.ToList())
                    {
                        _context.StoreKeepingChild.Remove(existingSKChild);
                    }

                    // Update and Insert children
                    foreach (var childsk in value.StoreKeepingChild)
                    {
                        // Insert child 1
                        StoreKeepingChild newChild = new StoreKeepingChild();
                        newChild.StoreKeepingChildID = childsk.StoreKeepingChildID;
                        newChild.StoreKeepingID = childsk.StoreKeepingID;
                        newChild.GRNChildID = childsk.GRNChildID;
                        newChild.RitemID = childsk.RitemID;
                        newChild.RackID = childsk.RackID;
                        newChild.StoreKeepingQty = childsk.StoreKeepingQty;
                        newChild.Side = childsk.Side;
                        existingSK.StoreKeepingChild.Add(newChild);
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
        [Route("GetStoreKeepingList")]
        public IActionResult GetStoreKeepingList([FromBody] StoreSearch _search)
        {
            try
            {
                IQueryable<ViewStoreKeeping> query = _context.ViewStoreKeeping;
                if (_search.UserID > 0)
                    query = query.Where(x => x.UserID == _search.UserID);
                if (_search.SupplierID > 0)
                    query = query.Where(x => x.SupplierID == _search.SupplierID);
                if (_search.StoreId > 0)
                    query = query.Where(x => x.StoreId == _search.StoreId);
                if (_search.RackId > 0)
                    query = query.Where(x => x.RackID == _search.RackId);
                if (_search.CategoryID > 0)
                    query = query.Where(x => x.RMCategoryId == _search.CategoryID);
                if (_search.RMSubCategoryID > 0)
                    query = query.Where(x => x.RMSubCategoryID == _search.RMSubCategoryID);
                if (_search.RitemId > 0)
                    query = query.Where(x => x.RItem_Id == _search.RitemId);
                if (!string.IsNullOrEmpty(_search.GRNNO))
                    query = query.Where(x => x.GRNNO.Contains(_search.GRNNO));
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.PONO.Contains(_search.PONO));
                if (!string.IsNullOrEmpty(_search.StoreKeepingNO))
                    query = query.Where(x => x.StoreKeepingNO.Contains(_search.StoreKeepingNO));
                if (!string.IsNullOrEmpty(_search.RMName))
                    query = query.Where(x => x.Name.Contains(_search.RMName) || x.Code.Contains(_search.RMName));
                if (!string.IsNullOrEmpty(_search.RackNo))
                    query = query.Where(x => x.RackNo.Contains(_search.RackNo));
                if (!string.IsNullOrEmpty(_search.LotNo))
                    query = query.Where(x => x.LotNo.Contains(_search.LotNo));
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.StoreKeepingDate >= (_search.DateFrom) && x.StoreKeepingDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.StoreKeepingDate == (_search.DateFrom));
                if (_search.MonthId > 0)
                    query = query.Where(x => x.GRNDate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.GRNDate.Year == _search.YearName);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);
                query = query.OrderByDescending(x => x.StoreKeepingDate).ThenByDescending(x => x.StoreKeepingNO);
                // query = query.OrderByDescending(x => x.StoreKeepingID);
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
        [Route("GetViewGRNForStoreKeeping/{grnid}")]
        public IActionResult GetViewGRNForStoreKeeping(long grnid)
        {
            try
            {
                List<ViewGRNForStoreKeeping> _lstViewGRNForStoreKeeping = _context.ViewGRNForStoreKeeping.Where(x => x.GRNID == grnid && x.BalQty > 0)
                      .OrderBy(x => x.RMCategoryId).ToList();

                List<ViewGRNForStoreKeeping> expandedData = new List<ViewGRNForStoreKeeping>();
                long RMCategoryId = 0;
                RMCategory _oRMCategory = new RMCategory();
                long SerialNo = 0;
                var ShortCode = "";
                var LotNo = "";
                foreach (var onerow in _lstViewGRNForStoreKeeping)
                {
                    if (onerow.RMCategoryId != RMCategoryId)
                    {
                        RMCategoryId = onerow.RMCategoryId;
                        _oRMCategory = _context.RMCategory.Where(x => x.CategoryID == onerow.RMCategoryId).FirstOrDefault();
                        ShortCode = _oRMCategory.ShortCode;
                        var lastSerialNo = _context.StoreKeepingChild.Where(x => x.RMCategoryId == onerow.RMCategoryId).OrderBy(x => x.SerialNo).LastOrDefault();
                        SerialNo = (lastSerialNo == null ? 0 : lastSerialNo.SerialNo) + 1;
                        if (_oRMCategory.BatchStartNo > 0 && SerialNo == 1)
                        {
                            SerialNo = _oRMCategory.BatchStartNo;
                        }
                    }

                    for (int i = 0; i < onerow.GRNQtySide; i++)
                    {
                        if (_oRMCategory.BatchStartNo == 0)
                        {
                            LotNo = "NA";
                        }
                        else
                        {
                            LotNo = ShortCode + string.Format("{0:000}", SerialNo++);
                        }
                        var _oViewGRNForStoreKeeping = new ViewGRNForStoreKeeping
                        {
                            GRNID = onerow.GRNID,
                            GRNNO = onerow.GRNNO,
                            GRNChildID = onerow.GRNChildID,
                            PONO = onerow.PONO,
                            Name = onerow.Name,
                            Code = onerow.Code,
                            RItem_Id = onerow.RItem_Id,
                            GRNQty = onerow.GRNQty,
                            LotNo=LotNo,                            
                            GRNQtySuppUnit = onerow.GRNQtySuppUnit,
                            GRNQtySide = onerow.GRNQtySide,
                            CostUnit = onerow.CostUnit,
                            Unit = onerow.Unit,
                            Rate = onerow.Rate,
                            Amount = onerow.Amount,
                            HSNCode = onerow.HSNCode,
                            TaxId = onerow.TaxId,
                            IGSTPer = onerow.IGSTPer,
                            IGSTAmt = onerow.IGSTAmt,
                            CGSTPer = onerow.CGSTPer,
                            CGSTAmt = onerow.CGSTAmt,
                            SGSTPer = onerow.SGSTPer,
                            SGSTAmt = onerow.SGSTAmt,
                            ConversionFactor = onerow.ConversionFactor,
                            TaxFullName = onerow.TaxFullName,
                            AmtAfterTax = onerow.AmtAfterTax,
                            SKQty = onerow.SKQty,
                            SKQtySide = onerow.SKQtySide,
                            RTSGRNQty = onerow.RTSGRNQty,
                            RTSGRNQtySide = onerow.RTSGRNQtySide,
                            BalQty = onerow.BalQty,
                            BalQtySide = onerow.BalQtySide,
                            POChildID = onerow.POChildID,
                            PO_JobWork = onerow.PO_JobWork,
                            SupplierId = onerow.SupplierId,
                            SupplierName = onerow.SupplierName,
                            SupplierCode = onerow.SupplierCode,
                            GRNType = onerow.GRNType,
                            BranchCode = onerow.BranchCode,
                            BranchName = onerow.BranchName,
                            RMCategoryId = onerow.RMCategoryId
                        };
                        expandedData.Add(_oViewGRNForStoreKeeping);
                    }
                }

                return Ok(expandedData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private long NewRTSGRNSNo()
        {
            long Serial = 0;

            var FirstRecord = _context.RTSGRNMaster.OrderBy(x => x.RTSGRNID).FirstOrDefault();
            var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "RTSG").FirstOrDefault();

            if (FirstRecord == null)
            {
                Serial = FormSettings.StartingNumber;
            }
            else
            {

                var lastvalue = _context.RTSGRNMaster.Where(x => x.SessionYear == sort_session).OrderBy(x => x.RTSGRNSNo).LastOrDefault();
                Serial = (lastvalue == null ? 0 : lastvalue.RTSGRNSNo) + 1;
            }
            return Serial;
        }

        private string NewRTSGRNNo()
        {
            long Serial = NewRTSGRNSNo();

            var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "RTSG").FirstOrDefault();
            string DisplayString = FormSettings.Prefix + "/" + sort_session + "/";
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

        [HttpGet]
        [Route("GetNewRTSGRNNo")]
        public IActionResult GetNewRTSGRNNo()
        {
            try
            {
                return Ok(NewRTSGRNNo());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostRTSGRN")]
        public IActionResult PostRTSGRN([FromBody] RTSGRNMaster value)
        {
            try
            {
                //long RTSGRNID = _context.RTSGRNMaster.Max(x => x.RTSGRNID);
                //RTSGRNID++;
                long RTSGRNID = 0;
                var lastRTSGRN = _context.RTSGRNMaster.OrderBy(x => x.RTSGRNID).LastOrDefault();
                RTSGRNID = (lastRTSGRN == null ? 0 : lastRTSGRN.RTSGRNID) + 1;
                value.RTSGRNID = RTSGRNID;
                value.RTSGRNSNo = NewRTSGRNSNo();
                value.RTSGRNNo = NewRTSGRNNo();

                //long RTSGRNChildID = _context.RTSGRNChild.Max(x => x.RTSGRNChildID);

                long RTSGRNChildID = 0;
                var lastRTSGRNCHILD = _context.RTSGRNChild.OrderBy(x => x.RTSGRNChildID).LastOrDefault();
                RTSGRNChildID = (lastRTSGRNCHILD == null ? 0 : lastRTSGRNCHILD.RTSGRNChildID) + 1;

                foreach (var v in value.RTSGRNChild)
                {
                    v.RTSGRNChildID = RTSGRNChildID;
                    v.RTSGRNID = RTSGRNID;
                    RTSGRNChildID++;
                }

                _context.RTSGRNMaster.Add(value);
                _context.SaveChanges();

                _context.Database.ExecuteSqlRaw("SP_UpdateGRNVerify");

                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetRTSGRNList")]
        public IActionResult GetRTSGRNList([FromBody] StoreSearch obj)
        {
            try
            {
                IQueryable<ViewRTSGRN> query = _context.ViewRTSGRN;
                if (obj.SupplierID > 0)
                    query = query.Where(x => x.SupplierId == obj.SupplierID);
                if (!string.IsNullOrEmpty(obj.RTSGRNNo))
                    query = query.Where(x => x.RTSGRNNo.Contains(obj.RTSGRNNo));
                if (!string.IsNullOrEmpty(obj.GRNNO))
                    query = query.Where(x => x.GRNNO.Contains(obj.GRNNO));
                if (!string.IsNullOrEmpty(obj.PONO))
                    query = query.Where(x => x.PONO.Contains(obj.PONO));

                if (!string.IsNullOrEmpty(obj.RMName))
                    query = query.Where(x => x.Full_Name.Contains(obj.RMName));

                if (!string.IsNullOrEmpty(obj.BillNo))
                    query = query.Where(x => x.BillNo.Contains(obj.BillNo));
                if (!string.IsNullOrEmpty(obj.ChallanNo))
                    query = query.Where(x => x.ChallanNo.Contains(obj.ChallanNo));

                if (obj.ChkDateFromInt == 1 && obj.ChkDateToInt == 1)
                    query = query.Where(x => x.RTSGRNDate >= (obj.DateFrom) && x.RTSGRNDate <= obj.DateTo);
                if (obj.ChkDateFromInt == 1 && obj.ChkDateToInt == 0)
                    query = query.Where(x => x.RTSGRNDate == (obj.DateFrom));
                if (obj.MonthId > 0)
                    query = query.Where(x => x.RTSGRNDate.Month == obj.MonthId);
                if (obj.YearName > 0)
                    query = query.Where(x => x.RTSGRNDate.Year == obj.YearName);
                if (obj.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == obj.Session_Year);
                var record = query.OrderByDescending(x => x.RTSGRNID).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(long id)
        {
            //_UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
            try
            {
                var existing = _context.StoreKeepingMaster
                     .Where(x => x.StoreKeepingID == id).Include(x => x.StoreKeepingChild).ToList();
                if (existing != null)
                {
                    DelLog_StoreKeepingMaster skMaster = new DelLog_StoreKeepingMaster();

                    skMaster.StoreKeepingID = existing.FirstOrDefault().StoreKeepingID;
                    skMaster.StoreKeepingNO = existing.FirstOrDefault().StoreKeepingNO;
                    skMaster.StoreKeepingSerial = existing.FirstOrDefault().StoreKeepingSerial;

                    skMaster.GRNID = existing.FirstOrDefault().GRNID;
                    skMaster.StoreKeepingDate = existing.FirstOrDefault().StoreKeepingDate;
                    skMaster.StoreKeepingBY = existing.FirstOrDefault().StoreKeepingBY;
                    skMaster.ReadForReserve = existing.FirstOrDefault().ReadForReserve;
                    skMaster.Remark = existing.FirstOrDefault().Remark;
                    skMaster.EntryDate = DateTime.Now.Date;
                    skMaster.SessionYear = existing.FirstOrDefault().SessionYear;
                    skMaster.UserID = existing.FirstOrDefault().UserID;
                    skMaster.DelUserId = existing.FirstOrDefault().UserID;
                    skMaster.DelDate = DateTime.Now;
                    var existingchild = _context.StoreKeepingChild
                    .Where(x => x.StoreKeepingID == id).ToList();
                    List<DelLog_StoreKeepingChild> icollection = new List<DelLog_StoreKeepingChild>();
                    foreach (var onerow in existingchild)
                    {
                        DelLog_StoreKeepingChild _skchild = new DelLog_StoreKeepingChild();
                        _skchild.StoreKeepingChildID = onerow.StoreKeepingChildID;
                        _skchild.StoreKeepingID = onerow.StoreKeepingID;
                        _skchild.GRNChildID = onerow.GRNChildID;
                        _skchild.RitemID = onerow.RitemID;
                        _skchild.RackID = onerow.RackID;
                        _skchild.StoreKeepingQty = onerow.StoreKeepingQty;
                        _skchild.Side = onerow.Side;
                        _skchild.SupplierID = onerow.SupplierID;
                        _skchild.LotNo = onerow.LotNo;
                        _skchild.SNo = onerow.SNo;
                        _skchild.DelUserId = existing.FirstOrDefault().UserID;
                        _skchild.DelDate = DateTime.Now;
                        lock (icollection)
                        {
                            icollection.Add(_skchild);
                        }
                    }
                    _context.DelLog_StoreKeepingMaster.Add(skMaster);
                    _context.DelLog_StoreKeepingChild.AddRange(icollection);
                    _context.StoreKeepingMaster.RemoveRange(existing);
                    _context.SaveChanges();
                    _context.Database.ExecuteSqlRaw("EXEC SP_UpdateGRNVerifyForDelete " + existing.FirstOrDefault().GRNID + " ");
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

        [HttpDelete]
        [Route("DeleteRTSGRN/{id}")]
        public IActionResult DeleteRTSGRN(long id)
        {
            _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
            try
            {
                var existing = _context.RTSGRNMaster
                     .Where(x => x.RTSGRNID == id).Include(x => x.RTSGRNChild).ToList();
                if (existing != null)
                {
                    RTSGRNMasterDelLog skMaster = new RTSGRNMasterDelLog();

                    skMaster.RTSGRNID = existing.FirstOrDefault().RTSGRNID;
                    skMaster.RTSGRNNo = existing.FirstOrDefault().RTSGRNNo;
                    skMaster.RTSGRNSNo = existing.FirstOrDefault().RTSGRNSNo;

                    skMaster.GRNID = existing.FirstOrDefault().GRNID;
                    skMaster.RTSGRNDate = existing.FirstOrDefault().RTSGRNDate;
                    skMaster.RTSGRNNo = existing.FirstOrDefault().RTSGRNNo;
                    skMaster.RTSGRNRemark = existing.FirstOrDefault().RTSGRNRemark;
                    skMaster.TotalQtySUnit = existing.FirstOrDefault().TotalQtySUnit;
                    skMaster.TotalQty = existing.FirstOrDefault().TotalQty;
                    skMaster.TotalSide = existing.FirstOrDefault().TotalSide;
                    skMaster.TotalAmount = existing.FirstOrDefault().TotalAmount;
                    skMaster.TotalCGSTAmt = existing.FirstOrDefault().TotalCGSTAmt;
                    skMaster.TotalSGSTAmt = existing.FirstOrDefault().TotalSGSTAmt;
                    skMaster.TotalIGSTAmt = existing.FirstOrDefault().TotalIGSTAmt;
                    skMaster.TotalTaxAmt = existing.FirstOrDefault().TotalTaxAmt;
                    skMaster.TotalAmtAfterTax = existing.FirstOrDefault().TotalAmtAfterTax;
                    skMaster.SessionYear = existing.FirstOrDefault().SessionYear;
                    skMaster.DelUserID = _UserTokenInfo.UserID;
                    skMaster.DelDate = DateTime.Now;
                    var existingchild = _context.RTSGRNChild
                    .Where(x => x.RTSGRNID == id).ToList();
                    List<RTSGRNChildDelLog> icollection = new List<RTSGRNChildDelLog>();
                    foreach (var onerow in existingchild)
                    {
                        RTSGRNChildDelLog _skchild = new RTSGRNChildDelLog();
                        _skchild.RTSGRNChildID = onerow.RTSGRNChildID;
                        _skchild.RTSGRNID = onerow.RTSGRNID;
                        _skchild.GRNChildID = onerow.GRNChildID;
                        _skchild.RItem_Id = onerow.RItem_Id;
                        _skchild.RTSQtySuppUnit = onerow.RTSQtySuppUnit;
                        _skchild.RTSQty = onerow.RTSQty;
                        _skchild.RTSSide = onerow.RTSSide;
                        _skchild.Rate = onerow.Rate;
                        _skchild.Amount = onerow.Amount;
                        _skchild.SNo = onerow.SNo;
                        _skchild.HSNCode = onerow.HSNCode;
                        _skchild.TaxId = onerow.TaxId;
                        _skchild.IGSTPer = onerow.IGSTPer;
                        _skchild.IGSTAmt = onerow.IGSTAmt;
                        _skchild.CGSTPer = onerow.CGSTPer;
                        _skchild.CGSTAmt = onerow.CGSTAmt;
                        _skchild.SGSTPer = onerow.SGSTPer;
                        _skchild.SGSTAmt = onerow.SGSTAmt;
                        _skchild.AmtAfterTax = onerow.AmtAfterTax;
                        _skchild.POChildID = onerow.POChildID;
                        _skchild.PO_JobWork = onerow.PO_JobWork;
                        _skchild.DelUserID = _UserTokenInfo.UserID;
                        _skchild.DelDate = DateTime.Now;
                        lock (icollection)
                        {
                            icollection.Add(_skchild);
                        }
                    }
                    _context.RTSGRNMasterDelLog.Add(skMaster);
                    _context.RTSGRNChildDelLog.AddRange(icollection);
                    _context.RTSGRNMaster.RemoveRange(existing);
                    _context.SaveChanges();
                    _context.Database.ExecuteSqlRaw("EXEC SP_UpdateGRNVerifyForDelete " + existing.FirstOrDefault().GRNID + " ");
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
        [Route("GetViewStoreKeeping/{StoreKeepingId}")]
        public IActionResult GetViewStoreKeeping(long StoreKeepingId)
        {
            try
            {

                List<ViewStoreKeeping> _oViewStoreKeeping = _context.ViewStoreKeeping.Where(x => x.StoreKeepingID == StoreKeepingId).OrderBy(x => x.LotNo).ToList();
                return Ok(_oViewStoreKeeping);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStoreKeepingId/{Grnid}")]
        public IActionResult GetStoreKeepingId(long Grnid)
        {
            try
            {

                StoreKeepingMaster _oStoreKeepingMaster = _context.StoreKeepingMaster.Where(x => x.GRNID == Grnid).OrderBy(x => x.StoreKeepingID).LastOrDefault();
                return Ok(_oStoreKeepingMaster?.StoreKeepingID ?? 0);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetStoreKeepingPrint/{id}")]
        public IActionResult GetStoreKeepingPrint(long id)
        {
            var result = _context.ViewStoreKeeping.Where(x => x.StoreKeepingID == id).OrderBy(x => x.SNo).ToList();
            return Ok(result);

        }

        [HttpPost]
        [Route("GetStoreKeepingPrint")]
        public IActionResult GetStoreKeepingPrint([FromBody] StoreSearch Ss)
        {
            try
            {
                IQueryable<ViewStoreKeeping> query = _context.ViewStoreKeeping;
                if (!string.IsNullOrEmpty(Ss.LotNo))
                    query = query.Where(x => x.LotNo == (Ss.LotNo));

                if (Ss.StoreKeepingID > 0)
                    query = query.Where(x => x.StoreKeepingID == Ss.StoreKeepingID);
                query = query.OrderByDescending(x => x.StoreKeepingID);
                // query = query.OrderByDescending(x => x.StoreKeepingID);
                return Ok(query);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteChild/{id}/{userid}")]
        public IActionResult DeleteChild(long id, int userid)
        {
            try
            {
                var existingChild = _context.StoreKeepingChild.Where(x => x.StoreKeepingChildID == id).FirstOrDefault();
                DelLog_StoreKeepingChild _skchild = new DelLog_StoreKeepingChild();
                _skchild.StoreKeepingChildID = existingChild.StoreKeepingChildID;
                _skchild.StoreKeepingID = existingChild.StoreKeepingID;
                _skchild.GRNChildID = existingChild.GRNChildID;
                _skchild.RitemID = existingChild.RitemID;
                _skchild.RackID = existingChild.RackID;
                _skchild.StoreKeepingQty = existingChild.StoreKeepingQty;
                _skchild.Side = existingChild.Side;
                _skchild.SupplierID = existingChild.SupplierID;
                _skchild.LotNo = existingChild.LotNo;
                _skchild.SNo = existingChild.SNo;
                _skchild.DelUserId = userid;
                _skchild.DelDate = DateTime.Now;
                _context.DelLog_StoreKeepingChild.AddRange(_skchild);
                _context.StoreKeepingChild.Remove(existingChild);
                _context.SaveChanges();
                var CheckLastChild = _context.StoreKeepingChild.Where(x => x.StoreKeepingID == existingChild.StoreKeepingID).ToList();
                if (CheckLastChild.Count == 0)
                {
                    var existing = _context.StoreKeepingMaster.FirstOrDefault(x => x.StoreKeepingID == existingChild.StoreKeepingID);
                    DelLog_StoreKeepingMaster skMaster = new DelLog_StoreKeepingMaster();
                    skMaster.StoreKeepingID = existing.StoreKeepingID;
                    skMaster.StoreKeepingNO = existing.StoreKeepingNO;
                    skMaster.StoreKeepingSerial = existing.StoreKeepingSerial;
                    skMaster.GRNID = existing.GRNID;
                    skMaster.StoreKeepingDate = existing.StoreKeepingDate;
                    skMaster.StoreKeepingBY = existing.StoreKeepingBY;
                    skMaster.ReadForReserve = existing.ReadForReserve;
                    skMaster.Remark = existing.Remark;
                    skMaster.EntryDate = DateTime.Now.Date;
                    skMaster.SessionYear = existing.SessionYear;
                    skMaster.UserID = userid;
                    skMaster.DelUserId = userid;
                    skMaster.DelDate = DateTime.Now;
                    _context.DelLog_StoreKeepingMaster.Add(skMaster);
                    _context.StoreKeepingMaster.RemoveRange(existing);
                    _context.SaveChanges();
                    _context.Database.ExecuteSqlRaw("EXEC SP_UpdateGRNVerifyForDelete " + existing.GRNID + " ");                    
                }
                return Ok("Record Deleted");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
