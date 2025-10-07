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
    public class POController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;

        public POController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        public IQueryable<ViewPOMaster> Get()
        {
            ////return _context.ViewPOMaster
            ////    .OrderByDescending(x => x.Poid).AsQueryable();     //list of all the po 

            return _context.ViewPOMaster.Where(x => x.CancelStatus == 0)   
                .OrderByDescending(x => x.Poid).AsQueryable();

            ////return _context.ViewPOMaster.Where(x => x.CancelStatus == 1)    
            ////    .OrderByDescending(x => x.Poid).AsQueryable();
        }

        [HttpGet]
        [Route("GetPOForPrint/{id}")]
        public IQueryable<ViewPOPrint> GetPOForPrint(long id)
        {
            return _context.ViewPOPrint.Where(x => x.Poid == id).AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {
                return Ok(_context.Pomaster.Where(x => x.Poid == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPOChild/{id}")]
        public IQueryable<ViewPOChild> GetPOChild(long id)
        {
            return _context.ViewPOChild.Where(x => x.POID == id).AsQueryable();
        }

        //[Route("GetNewPOID")]
        //public IActionResult GetNewPOID()
        //{
        //    try
        //    {
        //        long POID = 0;
        //        var lastPO = _context.Pomaster.OrderBy(x => x.Poid).LastOrDefault();
        //        POID = (lastPO == null ? 0 : lastPO.Poid) + 1;
        //        return Ok(POID);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetNewPOChildID")]
        public IActionResult GetNewPOChildID()
        {
            try
            {
                long POChildID = 0;
                var lastPOChild = _context.POChild.OrderBy(x => x.POChildID).LastOrDefault();
                POChildID = (lastPOChild == null ? 0 : lastPOChild.POChildID) + 1;
                return Ok(POChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewPOSerial")]
        public IActionResult GetNewPOSerial()
        {
            try
            {
                string session = API.Helper.Create_Session();
                long Serial = 0;
                var FirstRecord = _context.Pomaster.OrderBy(x => x.Poid).FirstOrDefault();
                if (FirstRecord == null)
                {
                    var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "PO").FirstOrDefault();
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.Pomaster.Where(x => x.SessionYear == session).OrderBy(x => x.POSerial).LastOrDefault();
                    Serial = (LastRecord == null ? 0 : LastRecord.POSerial) + 1;
                }
                return Ok(Serial);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("GetNewPONO")]
        //public IActionResult GetNewPONO()
        //{
        //    try
        //    {
        //        string session = API.Helper.Create_Sort_Session();
        //        long Serial = 0;
        //        var FirstRecord = _context.Pomaster.OrderBy(x => x.Poid).FirstOrDefault();
        //        var FormSettings = _context.POSettingsDetails.OrderBy(x => x.POSettingID).FirstOrDefault();

        //        if (FirstRecord == null)
        //        {
        //            Serial = FormSettings.POSettingID;
        //        }
        //        else
        //        {
        //            //var LastRecord = _context.Pomaster.Where(x => x.SessionYear == "2016-17").OrderBy(x => x.POSerial).LastOrDefault();
        //            var LastRecord = _context.Pomaster.OrderBy(x => x.Poid).LastOrDefault();
        //            Serial = (LastRecord == null ? 0 : LastRecord.Poid) + 1;
        //        }
        //        //String DisplayString = FormSettings.Prefix + "/" + "17-18" + "/";
        //        String DisplayString = FormSettings.POPrefix + "/";
        //        switch (3)
        //        {
        //            case 3:
        //                DisplayString += string.Format("{0:000}", Serial);
        //                break;
        //            case 4:
        //                DisplayString += string.Format("{0:0000}", Serial);
        //                break;
        //            case 5:
        //                DisplayString += string.Format("{0:00000}", Serial);
        //                break;
        //            default:
        //                break;
        //        }
        //        DisplayString += "/" + session;
        //        return Ok(DisplayString);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetViewPOMaster")]
        public IActionResult GetViewPOMaster(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewPOMaster.Where(x => x.CancelStatus == 0)
                        .OrderByDescending(x => x.Poid));
                else
                {
                    var PO = _context.ViewPOMaster
                                    .Where(x => (x.CancelStatus == 0) && (x.Pono.Contains(search) || x.SupplierName.Contains(search) || x.SupplierEmail.Contains(search)))
                                    .OrderByDescending(x => x.Poid);
                    return Ok(PO);
                }

                //if (string.IsNullOrEmpty(search))
                //    return Ok(_context.ViewPOPrint.Where(x => x.CancelStatus == 0)
                //        .OrderByDescending(x => x.Poid).Take(20));
                //else
                //{
                //    var PO = _context.ViewPOPrint
                //                    .Where(x => (x.CancelStatus == 0) && (x.Pono.Contains(search) || x.SupplierName.Contains(search) || x.SupplierEmail.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search)))
                //                    .OrderByDescending(x => x.Poid)
                //                    .ThenBy(x => x.SNo);
                //    return Ok(PO);
                //}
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
                long POID = 0;
                var lastPO = _context.Pomaster.OrderBy(x => x.Poid).LastOrDefault();
                POID = (lastPO == null ? 0 : lastPO.Poid);

                if (string.IsNullOrEmpty(search))
                {
                    //if (POID > 20)
                    //{
                    //    return Ok(_context.ViewPOPrint.Where(x => x.CancelStatus == 0 && x.Poid > POID - 20)
                    //   .OrderByDescending(x => x.Poid));
                    //}
                    //else
                    //{
                    //    return Ok(_context.ViewPOPrint.Where(x => x.CancelStatus == 0)
                    //      .OrderByDescending(x => x.Poid));
                    //}
                    return Ok(_context.ViewPOPrint.Where(x => x.CancelStatus == 0)
                          .OrderByDescending(x => x.Poid));
                }
                else
                {
                    var poid_list = _context.ViewPOPrint
                                    .Where(x => (x.CancelStatus == 0) && (x.Pono.Contains(search) || x.SupplierName.Contains(search) || x.SupplierEmail.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search)))
                                   .Select(x => x.Poid).ToArray();

                    //var PO = _context.ViewPOPrint
                    //                .Where(x => (x.CancelStatus == 0) && (poid_list.Contains(x.Pono)) && (x.Pono.Contains(search) || x.SupplierName.Contains(search) || x.SupplierEmail.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search)))
                    //                .OrderByDescending(x => x.Poid)
                    //                .ThenBy(x => x.SNo);

                    var PO = _context.ViewPOPrint
                                    .Where(x => poid_list.Contains(x.Poid))
                                    .OrderByDescending(x => x.Poid)
                                    .ThenBy(x => x.SNo);
                    return Ok(PO);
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
                long POID = 0;
                var lastPO = _context.Pomaster.OrderBy(x => x.Poid).LastOrDefault();
                POID = (lastPO == null ? 0 : lastPO.Poid);

                if (string.IsNullOrEmpty(search))
                {
                    if (POID > 20)
                    {
                        return Ok(_context.ViewPOPrint.Where(x => x.CancelStatus == 1 && x.Poid > POID - 20)
                        .OrderByDescending(x => x.Poid));
                    }
                    else
                    {
                        return Ok(_context.ViewPOPrint.Where(x => x.CancelStatus == 1)
                        .OrderByDescending(x => x.Poid));
                    }
                }
                else
                {
                    var poid_list = _context.ViewPOPrint
                                    .Where(x => (x.CancelStatus == 1) && (x.Pono.Contains(search) || x.SupplierName.Contains(search) || x.SupplierEmail.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search)))
                                   .Select(x => x.Poid).ToArray();

                    //var PO = _context.ViewPOPrint
                    //                .Where(x => (x.CancelStatus == 0) && (poid_list.Contains(x.Pono)) && (x.Pono.Contains(search) || x.SupplierName.Contains(search) || x.SupplierEmail.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search)))
                    //                .OrderByDescending(x => x.Poid)
                    //                .ThenBy(x => x.SNo);

                    var PO = _context.ViewPOPrint
                                    .Where(x => poid_list.Contains(x.Poid))
                                    .OrderByDescending(x => x.Poid)
                                    .ThenBy(x => x.SNo);
                    return Ok(PO);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetPONO_Session")]
        public IActionResult GetPONO_Session([FromBody] POMaster _oPOMaster)
        {
            POMaster _POMaster = new POMaster();
            _POMaster = NewPONo(_oPOMaster);
            return Ok(_POMaster);
        }

        public POMaster NewPONo(POMaster _oPOMaster)
        {
            POMaster _lastPOMaster = new POMaster();
            POMaster _ReturnPOMaster = new POMaster();
            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oPOMaster.Podate));
                _lastPOMaster = _context.Pomaster.Where(x => x.SessionYear == session).OrderBy(x => x.Podate).LastOrDefault();
                DateTime LastDateOfPO_AgainstSession = (_lastPOMaster == null ? DateTime.Now.Date : _lastPOMaster.Podate);

                long Poid = 0;
                var lastPoid = _context.Pomaster.OrderBy(x => x.Poid).LastOrDefault();
                Poid = (lastPoid == null ? 0 : lastPoid.Poid) + 1;

                int POSerial = 0;
                POMaster lastPoSerial = _context.Pomaster.Where(x => x.SessionYear == session).OrderBy(x => x.POSerial).LastOrDefault();
                POSerial = (lastPoSerial == null ? 0 : lastPoSerial.POSerial) + 1;

                var FormSettings = _context.POSettingsDetails.OrderBy(x => x.POSettingID).FirstOrDefault();
                String Pono = FormSettings.POPrefix + "/";
                switch (3)
                {
                    case 3:
                        Pono += string.Format("{0:000}", POSerial);
                        break;
                    case 4:
                        Pono += string.Format("{0:0000}", POSerial);
                        break;
                    case 5:
                        Pono += string.Format("{0:00000}", POSerial);
                        break;
                    default:
                        break;
                }
                Pono += "/" + session;
                _ReturnPOMaster.Pono = Pono;
                _ReturnPOMaster.POSerial = POSerial;
                _ReturnPOMaster.SessionYear = session;
                _ReturnPOMaster.Poid = Poid;
                _ReturnPOMaster.NewDate = LastDateOfPO_AgainstSession;

            }
            catch (Exception ex)
            {

            }
            return _ReturnPOMaster;
        }

        [HttpPost]
        public IActionResult Post([FromBody] POMaster value)
        {
            try
            {

                long id = 0;
                var lastPO = _context.POForSaleOrderDetails.OrderBy(x => x.POForSaleOrderId).LastOrDefault();
                id = (lastPO == null ? 0 : lastPO.POForSaleOrderId) + 1;
                foreach (POForSaleOrderDetails child in value.POForSaleOrderDetails)
                {
                    child.POForSaleOrderId = id;
                    id++;
                }


                var _oPOSettingsDetails = _context.POSettingsDetails.FirstOrDefault();
                if (_oPOSettingsDetails.NeedApproval == 1)
                {
                    var _oUserDetails = _context.UserDetails.Where(x => x.UserName == _oPOSettingsDetails.UserName).FirstOrDefault();
                    if (_oUserDetails != null)
                    {
                        if (value.UserId == _oUserDetails.UserId)
                        {
                            value.ApprovedBy = value.UserId;
                            value.IsApproved = 1;
                        }
                        else
                        {
                            value.ApprovedBy = 0;
                            value.IsApproved = 0;
                        }
                    }
                    else
                    {
                        value.ApprovedBy = 0;
                        value.IsApproved = 0;
                    }
                }
                else
                {
                    value.IsApproved = 1;
                    value.ApprovedBy = value.UserId;
                }
                APIPostResponse aPIPostResponse = new APIPostResponse();
                POMaster _POMaster = new POMaster();
                _POMaster = NewPONo(value);
                value.Poid = _POMaster.Poid;
                value.POSerial = _POMaster.POSerial;
                value.Pono = _POMaster.Pono;
                value.SessionYear = _POMaster.SessionYear;
                long POChildID = 0;
                var lastPOChild = _context.POChild.OrderBy(x => x.POChildID).LastOrDefault();
                POChildID = (lastPOChild == null ? 0 : lastPOChild.POChildID) + 1;
                foreach (POChild child in value.POChild)
                {
                    child.POChildID = POChildID;
                    POChildID++;
                }

                _context.Pomaster.Add(value);
                _context.SaveChanges();

                _context.Database.ExecuteSqlRaw("EXEC SP_UpdateMultipleOrdersInPO " + value.Poid + " ");
                aPIPostResponse.DocType = "PO";
                aPIPostResponse.DocId = _POMaster.Poid;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = _POMaster.Podate;
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] POMaster value)
        {
            try
            {

                APIPostResponse aPIPostResponse = new APIPostResponse();
                var existingpo = _context.Pomaster
                        .Where(x => x.Poid == value.Poid)
                        .Include(x => x.POChild)
                        .Include(x => x.POForSaleOrderDetails)
                        .SingleOrDefault();

                if (existingpo != null)
                {
                    // Update parent
                    _context.Entry(existingpo).CurrentValues.SetValues(value);

                    foreach (var ExistingPoChild in existingpo.POChild.ToList())
                    {
                        bool isChildExist = false;
                        foreach (var childPO in value.POChild)
                        {
                            if (ExistingPoChild.POChildID == childPO.POChildID)
                            {
                                isChildExist = true;

                                // Update children
                                ExistingPoChild.POChildID = childPO.POChildID;
                                ExistingPoChild.POID = childPO.POID;
                                ExistingPoChild.RItem_Id = childPO.RItem_Id;
                                ExistingPoChild.Qty = childPO.Qty;
                                ExistingPoChild.Unit = childPO.Unit;
                                ExistingPoChild.FactoryQty = childPO.FactoryQty;
                                ExistingPoChild.FactoryUnit = childPO.FactoryUnit;
                                ExistingPoChild.Rate = childPO.Rate;
                                ExistingPoChild.Amount = childPO.Amount;
                                ExistingPoChild.SNo = childPO.SNo;
                                ExistingPoChild.RDesc = childPO.RDesc;

                                ExistingPoChild.HSNCode = childPO.HSNCode;
                                ExistingPoChild.TaxId = childPO.TaxId;
                                ExistingPoChild.IGSTPer = childPO.IGSTPer;
                                ExistingPoChild.IGSTAmt = childPO.IGSTAmt;
                                ExistingPoChild.CGSTPer = childPO.CGSTPer;
                                ExistingPoChild.CGSTAmt = childPO.CGSTAmt;
                                ExistingPoChild.SGSTPer = childPO.SGSTPer;
                                ExistingPoChild.SGSTAmt = childPO.SGSTAmt;
                                ExistingPoChild.AmtAfterTax = childPO.AmtAfterTax;
                                ExistingPoChild.ConversionFactor = childPO.ConversionFactor;
                                ExistingPoChild.LineDiscountAmount = childPO.LineDiscountAmount;
                                ExistingPoChild.LineDiscountPer = childPO.LineDiscountPer;
                                ExistingPoChild.ActualRate = childPO.ActualRate;
                                break;
                            }
                        }
                        if (isChildExist == false)
                        {
                            // Delete children
                            _context.POChild.Remove(ExistingPoChild);
                        }
                    }

                    long NewPOChildID = 0;
                    var lastPOChild = _context.POChild.OrderBy(x => x.POChildID).LastOrDefault();
                    NewPOChildID = (lastPOChild == null ? 0 : lastPOChild.POChildID) + 1;
                    // Update and Insert children
                    foreach (var childPO in value.POChild)
                    {
                        bool isChildExist = _context.POChild.Where(x => x.POChildID == childPO.POChildID).Any();
                        if (isChildExist == true)
                        {

                        }
                        else
                        {
                            childPO.POChildID = NewPOChildID;
                            // add new child
                            existingpo.POChild.Add(childPO);
                            NewPOChildID++;
                        }
                    }
                    var orderId = value.POForSaleOrderDetails.Count();
                    if (orderId > 0)
                    {
                        // Update and Insert children
                        foreach (var child in existingpo.POForSaleOrderDetails)
                        {
                            _context.POForSaleOrderDetails.Remove(child);
                        }
                        long id = 0;
                        var lastPO = _context.POForSaleOrderDetails.OrderBy(x => x.POForSaleOrderId).LastOrDefault();
                        id = (lastPO == null ? 0 : lastPO.POForSaleOrderId) + 1;
                        foreach (var child in value.POForSaleOrderDetails)
                        {
                            child.POForSaleOrderId = id;
                            id++;
                            existingpo.POForSaleOrderDetails.Add(child);
                        }
                    }
                    _context.SaveChanges();
                    if (orderId > 0)
                    { _context.Database.ExecuteSqlRaw("EXEC SP_UpdateMultipleOrdersInPO " + value.Poid + " "); }

                    aPIPostResponse.DocType = "PO";
                    aPIPostResponse.DocId = value.Poid;
                    aPIPostResponse.Status = 200;
                    aPIPostResponse.DocDate = value.Podate;
                    aPIPostResponse.Message = "Record Upadate";
                    return Ok(aPIPostResponse);
                }

                aPIPostResponse.DocType = "PO";
                aPIPostResponse.DocId = value.Poid;
                aPIPostResponse.Status = 400;
                aPIPostResponse.DocDate = value.Podate;
                aPIPostResponse.Message = "Record Not Found";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCurrencyofSupplier/{suppid}")]
        public IActionResult GetCurrencyofSupplier(long suppid)
        {
            try
            {
                //var CurrSName = _context.ViewSupplierDetails
                //    .Where(x => x.SupplierId == suppid).Select(x => new { Value = x.CSName }); 
                //return Ok(CurrSName);

                var CurrSName = "";
                var Curr = _context.ViewSupplierDetails
                   .Where(x => x.SupplierId == suppid).OrderBy(x => x.SupplierId).LastOrDefault();
                CurrSName = (Curr == null ? "-" : Curr.CSName);
                return Ok(CurrSName);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("PutPOStatus/{poid}")]
        public IActionResult PutPOStatus(long poid)
        {
            try
            {
                var existingPO = _context.Pomaster.Find(poid);
                existingPO.CancelStatus = 1;
                _context.Pomaster.Update(existingPO);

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
        [Route("PutPOEmailStatus/{poid}")]
        public IActionResult PutPOEmailStatus(long poid)
        {
            try
            {
                var existingPO = _context.Pomaster.Find(poid);
                existingPO.EmailStatus = 1;
                existingPO.EmailDate = DateTime.Now.Date;
                _context.Pomaster.Update(existingPO);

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
        [Route("PODelayReport")]
        public IActionResult PODelayReport()
        {
            try
            {
                var PoIdlist = _context.ViewPODelay
                                         .OrderBy(x => x.SupplierId)
                                         .Select(x => x.SupplierId).ToList();
                var podelay = _context.ViewPODelay.Where(x => PoIdlist.Contains(x.SupplierId));
                return Ok(podelay);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("PODelaySum")]
        public IActionResult PODelaySum()
        {
            try
            {
                var PoIdlist = _context.ViewPODelaySum
                                         .OrderBy(x => x.SupplierName)
                                         .Select(x => x.SupplierId).ToList();
                var podelaysum = _context.ViewPODelaySum.Where(x => PoIdlist.Contains(x.SupplierId));
                return Ok(podelaysum);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSupplierPerformanceList")]
        public IActionResult GetSupplierPerformanceList(long supplierid)
        {
            try
            {
                return Ok(_context.ViewSupplierPerformance.Where(x => x.SupplierID == supplierid).OrderByDescending(x => x.POID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSupplierAverageDelayList")]
        public IActionResult GetSupplierAverageDelayList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewSupplierPerformanceSumarray.OrderByDescending(x => x.SupplierId));
                else
                    return Ok(_context.ViewSupplierPerformanceSumarray
                        .Where(x => x.SupplierName.Contains(search))
                        .OrderByDescending(x => x.SupplierId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("ViewPO")]
        public IActionResult ViewPO([FromBody] POSearch _search)
        {
            try
            {
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                IQueryable<ViewPOPrint> query = _context.ViewPOPrint;
                if (_search.ApprovedStatus == 0)
                    query = query.Where(x => x.IsApproved == 0);

                if (_search.RMCategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.RMCategoryID);
                if (_search.RMSubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.RMSubCategoryID);
                //if (_search.RMCategoryID > 0)
                //{
                //    if (_search.RMSubCategoryID > 0)
                //    {
                //        var poidlist = _context.ViewPOPrint.Where(x => x.CategoryID == _search.RMCategoryID && x.SubCategoryID == _search.RMSubCategoryID).Select(x => x.Poid).Distinct().ToList();
                //        query = query.Where(x => poidlist.Contains(x.Poid));
                //    }
                //    else
                //    {
                //        var poidlist = _context.ViewPOPrint.Where(x => x.CategoryID == _search.RMCategoryID).Select(x => x.Poid).Distinct().ToList();
                //        query = query.Where(x => poidlist.Contains(x.Poid));
                //    }
                //}
                //if (!string.IsNullOrEmpty(IS.RMName))
                //{
                //    var poidlist = _context.ViewPOPrint.Where(x => x.Full_Name.Contains(IS.RMName) || x.Code.Contains(IS.RMName)).Select(x => x.Poid).Distinct().ToList();
                //    query = query.Where(x => poidlist.Contains(x.Poid));
                //}

                //if (!string.IsNullOrEmpty(_search.RMName))
                //{
                //    var poidlist = _context.ViewPOPrint.Where(x => x.Full_Name.Contains(_search.RMName) || x.Code.Contains(_search.RMName)).Select(x => x.Poid).Distinct().ToList();
                //    query = query.Where(x => poidlist.Contains(x.Poid));
                //}
                if (!string.IsNullOrEmpty(_search.RMName))
                    query = query.Where(x => x.Full_Name.Contains(_search.RMName) || x.Code.Contains(_search.RMName));
                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchID == _search.BranchID);

                if (_search.ChkCreationDateFromInt == 1 && _search.ChkCreationDateToInt == 1)
                    query = query.Where(x => x.EntryDate >= (_search.CreationDateFrom) && x.EntryDate <= _search.CreationDateTo);
                if (_search.ChkCreationDateFromInt == 1 && _search.ChkCreationDateToInt == 0)
                    query = query.Where(x => x.EntryDate == (_search.CreationDateFrom));

                if (_search.RItem_ID > 0)
                    query = query.Where(x => x.RItem_Id == _search.RItem_ID);
                if (_search.SupplierId > 0)
                    query = query.Where(x => x.Sid == _search.SupplierId);
                if (_search.ShipToId > 0)
                    query = query.Where(x => x.ShipToId == _search.ShipToId);
                if (_search.MonthId > 0)
                    query = query.Where(x => x.Podate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.Podate.Year == _search.YearName);
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.Pono.Contains(_search.PONO));
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year);
                if (_search.CancelStatus != 2)
                    query = query.Where(x => x.CancelStatus == _search.CancelStatus);
                //if (_search.ApprovedStatus != 2)
                //    query = query.Where(x => x.IsApproved == _search.ApprovedStatus);
                if (_search.CID > 0)
                    query = query.Where(x => x.CID == _search.CID);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 1)
                    query = query.Where(x => x.Podate >= (_search.PODateFrom) && x.Podate <= _search.PODateTo);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 0)
                    query = query.Where(x => x.Podate == (_search.PODateFrom));

                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
                    query = query.Where(x => x.Dldate >= (_search.DeliveryDateFrom) && x.Dldate <= _search.DeliveryDateTo);
                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
                    query = query.Where(x => x.Dldate == (_search.DeliveryDateFrom));
                if (_search.POTypeId > 0)
                    query = query.Where(x => x.POTypeId == _search.POTypeId);
                //query = query.OrderByDescending(x => x.Poid).ThenBy(x => x.SNo);
                ////return Ok(query.ToList().Take(50));
                //var record = query.ToList().Take(50);
                //var recordsTotal = query.Count();
                //var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                //return Ok(jsonData);

                //int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                //int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                //int recordsTotal = 0;

                //if (!(string.IsNullOrEmpty(_oPOSearch.sortColumn) && string.IsNullOrEmpty(_oPOSearch.sortColumnDirection)))
                //{
                //    if (_oPOSearch.sortColumnDirection == "asc")
                //        query = query.OrderBy(" Supp Desc");
                //}
                query = query.OrderByDescending(x => x.Poid).ThenBy(x => x.SNo);
                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                //var record = query.ToList().Skip(skip).Take(pageSize);
                //var record = query.ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, pageSize = pageSize, skip = skip, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

      
        //[HttpPost]
        //[Route("ViewPO")]
        //public IActionResult ViewPO([FromBody]POSearch IS)
        //{
        //    try
        //    {
        //        IQueryable<ViewPOPrint> query = _context.ViewPOPrint;
        //        if (IS.RMCategoryID > 0)
        //        {
        //            if (IS.RMSubCategoryID > 0)
        //            {
        //                var poidlist = _context.ViewPOPrint.Where(x => x.CategoryID == IS.RMCategoryID && x.SubCategoryID == IS.RMSubCategoryID).Select(x => x.Poid).Distinct().ToList();
        //                query = query.Where(x => poidlist.Contains(x.Poid));
        //            }
        //            else
        //            {
        //                var poidlist = _context.ViewPOPrint.Where(x => x.CategoryID == IS.RMCategoryID).Select(x => x.Poid).Distinct().ToList();
        //                query = query.Where(x => poidlist.Contains(x.Poid));
        //            }
        //        }
        //        //if (!string.IsNullOrEmpty(IS.RMName))
        //        //{
        //        //    var poidlist = _context.ViewPOPrint.Where(x => x.Full_Name.Contains(IS.RMName) || x.Code.Contains(IS.RMName)).Select(x => x.Poid).Distinct().ToList();
        //        //    query = query.Where(x => poidlist.Contains(x.Poid));
        //        //}

        //        if (!string.IsNullOrEmpty(IS.RMName))
        //        {
        //            var poidlist = _context.ViewPOPrint.Where(x => x.Full_Name.Contains(IS.RMName) || x.Code.Contains(IS.RMName)).Select(x => x.Poid).Distinct().ToList();
        //            query = query.Where(x => poidlist.Contains(x.Poid));
        //        }

        //        if (IS.BranchID > 0)
        //            query = query.Where(x => x.BranchID == IS.BranchID);

        //        if (IS.ChkCreationDateFromInt == 1 && IS.ChkCreationDateToInt == 1)
        //            query = query.Where(x => x.EntryDate >= (IS.CreationDateFrom) && x.EntryDate <= IS.CreationDateTo);
        //        if (IS.ChkCreationDateFromInt == 1 && IS.ChkCreationDateToInt == 0)
        //            query = query.Where(x => x.EntryDate == (IS.CreationDateFrom));


        //        if (IS.SupplierId > 0)
        //            query = query.Where(x => x.Sid == IS.SupplierId);
        //        if (IS.MonthId > 0)
        //            query = query.Where(x => x.Podate.Month == IS.MonthId);
        //        if (IS.YearName > 0)
        //            query = query.Where(x => x.Podate.Year == IS.YearName);
        //        if (!string.IsNullOrEmpty(IS.PONO))
        //            query = query.Where(x => x.Pono.Contains(IS.PONO));
        //        if (IS.Session_Year != "-- Select --")
        //            query = query.Where(x => x.SessionYear == IS.Session_Year);
        //        if (IS.CancelStatus != 2)
        //            query = query.Where(x => x.CancelStatus == IS.CancelStatus);

        //        if (IS.CID > 0)
        //            query = query.Where(x => x.CID == IS.CID);
        //        if (IS.ChkPODateFromInt == 1 && IS.ChkPODateToInt == 1)
        //            query = query.Where(x => x.Podate >= (IS.PODateFrom) && x.Podate <= IS.PODateTo);
        //        if (IS.ChkPODateFromInt == 1 && IS.ChkPODateToInt == 0)
        //            query = query.Where(x => x.Podate == (IS.PODateFrom));

        //        if (IS.ChkDeliveryDateFromInt == 1 && IS.ChkDeliveryDateToInt == 1)
        //            query = query.Where(x => x.Dldate >= (IS.DeliveryDateFrom) && x.Dldate <= IS.DeliveryDateTo);
        //        if (IS.ChkDeliveryDateFromInt == 1 && IS.ChkDeliveryDateToInt == 0)
        //            query = query.Where(x => x.Dldate == (IS.DeliveryDateFrom));

        //        query = query.OrderByDescending(x => x.Poid).ThenBy(x => x.SNo);
        //        var record = query.ToList();
        //        return Ok(record);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("GetPOBalanceList")]
        public IActionResult GetPOBalanceList([FromBody] POSearch _search)
        {
            try
            {
                IQueryable<ViewPOBalance> query = _context.ViewPOBalance.Where(x => x.GRNQtySuppUnit < x.Qty);
                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchID == _search.BranchID);
                if (_search.RItem_ID > 0)
                    query = query.Where(x => x.RItem_Id == _search.RItem_ID);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.Sessionyear.Contains(_search.Session_Year));
                if (_search.MonthId > 0)
                    query = query.Where(x => x.Podate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.Podate.Year == _search.YearName);
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.Pono.Contains(_search.PONO));
                if (_search.SupplierId > 0)
                    query = query.Where(x => x.Sid == _search.SupplierId);
                if (_search.RMCategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.RMCategoryID);
                if (_search.RMSubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.RMSubCategoryID);
                if (!string.IsNullOrEmpty(_search.RMName))
                    query = query.Where(x => x.Name.Contains(_search.RMName) || x.Code.Contains(_search.RMName));
                if (_search.POBalaceTypeId == 2)
                    query = query.Where(x => x.GRNQtySuppUnit == 0);
                if (_search.POBalaceTypeId == 3)
                    query = query.Where(x => x.GRNQtySuppUnit > 0);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 1)
                    query = query.Where(x => x.Podate >= (_search.PODateFrom) && x.Podate <= _search.PODateTo);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 0)
                    query = query.Where(x => x.Podate == (_search.PODateFrom));
                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
                    query = query.Where(x => x.Dldate >= (_search.DeliveryDateFrom) && x.Dldate <= _search.DeliveryDateTo);
                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
                    query = query.Where(x => x.Dldate == (_search.DeliveryDateFrom));

                //if (_search.ChkCreationDateFromInt == 1 && _search.ChkCreationDateToInt == 1)
                //    query = query.Where(x => x.EntryDate >= (_search.CreationDateFrom) && x.EntryDate <= _search.CreationDateTo);
                //if (_search.ChkCreationDateFromInt == 1 && _search.ChkCreationDateToInt == 0)
                //    query = query.Where(x => x.EntryDate == (_search.CreationDateFrom));
                if (_search.UpComingPOIn > 0)
                    query = query.Where(x => x.Dldate <= DateTime.Now.AddDays(_search.UpComingPOIn));
                query = query.OrderByDescending(x => x.POID);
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

        //[HttpPost]
        //[Route("GetPONO_Session")]
        //public IActionResult GetPONO_Session([FromBody] POMaster _oPOMaster)
        //{
        //    try
        //    {
        //        string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oPOMaster.Podate));

        //        POMaster _POMaster = new POMaster();
        //        var LastDateOfPO = _context.Pomaster.Where(x => x.SessionYear == session).OrderBy(x => x.Podate).LastOrDefault();
        //        DateTime LastDateOfPO_AgainstSession = (LastDateOfPO == null ? DateTime.Now.Date : LastDateOfPO.Podate);

        //        long Poid = 0;
        //        var lastPoid = _context.Pomaster.OrderBy(x => x.Poid).LastOrDefault();
        //        Poid = (lastPoid == null ? 0 : lastPoid.Poid) + 1;

        //        int POSerial = 0;
        //        var lastPoSerial = _context.Pomaster.Where(x => x.SessionYear == session).OrderBy(x => x.POSerial).LastOrDefault();
        //        POSerial = (lastPoSerial == null ? 0 : lastPoSerial.POSerial) + 1;

        //        var FormSettings = _context.POSettingsDetails.OrderBy(x => x.POSettingID).FirstOrDefault();
        //        String Pono = FormSettings.POPrefix + "/";
        //        switch (3)
        //        {
        //            case 3:
        //                Pono += string.Format("{0:000}", POSerial);
        //                break;
        //            case 4:
        //                Pono += string.Format("{0:0000}", POSerial);
        //                break;
        //            case 5:
        //                Pono += string.Format("{0:00000}", POSerial);
        //                break;
        //            default:
        //                break;
        //        }
        //        Pono += "/" + session;

        //        _POMaster.Pono = Pono;
        //        _POMaster.POSerial = POSerial;
        //        _POMaster.SessionYear = session;
        //        _POMaster.Poid = Poid;
        //        _POMaster.NewDate = LastDateOfPO_AgainstSession;

        //        return Ok(_POMaster);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        #region Running&CompletePOList

        [HttpPost]
        [Route("GetRunningPOList")]
        public IActionResult GetRunningPOList([FromBody] POSearch _search)
        {
            try
            {
                IQueryable<ViewRunningPOList> query = _context.ViewRunningPOList;

                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchId == _search.BranchID);
                if (_search.SupplierId > 0)
                    query = query.Where(x => x.Sid == _search.SupplierId);
                if (_search.MonthId > 0)
                    query = query.Where(x => x.Podate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.Podate.Year == _search.YearName);
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.Pono.Contains(_search.PONO));
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 1)
                    query = query.Where(x => x.Podate >= (_search.PODateFrom) && x.Podate <= _search.PODateTo);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 0)
                    query = query.Where(x => x.Podate == (_search.PODateFrom));

                query = query.OrderByDescending(x => x.Poid).ThenBy(x => x.Sid);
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
        [Route("RunningPOListComplete/{poid}")]
        public IActionResult RunningPOListComplete(long poid)
        {
            try
            {
                var existingPO = _context.Pomaster.Find(poid);
                existingPO.Complete = 1;
                _context.Pomaster.Update(existingPO);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PutPOCompleteStatus")]
        public IActionResult PutPOCompleteStatus([FromBody] List<POMaster> value)
        {
            try
            {
                foreach (var item in value)
                {
                    var existingpo = _context.Pomaster
                      .Where(x => x.Poid == item.Poid)
                      .SingleOrDefault();

                    //var existingPO = _context.Pomaster.Find(item);
                    existingpo.Complete = 1;
                    _context.Pomaster.Update(existingpo);
                }
                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetCompletedPOList")]
        public IActionResult GetCompletedPOList([FromBody] POSearch _search)
        {
            try
            {
                IQueryable<ViewPOPrint> query = _context.ViewPOPrint.Where(x => x.Complete == 1);
                if (_search.RMCategoryID > 0)
                    query = query.Where(x => x.CategoryID == _search.RMCategoryID);
                if (_search.RMSubCategoryID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.RMSubCategoryID);
                //if (_search.RMCategoryID > 0)
                //{
                //    if (_search.RMSubCategoryID > 0)
                //    {
                //        var poidlist = _context.ViewPOPrint.Where(x => x.CategoryID == _search.RMCategoryID && x.SubCategoryID == _search.RMSubCategoryID).Select(x => x.Poid).Distinct().ToList();
                //        query = query.Where(x => poidlist.Contains(x.Poid) && x.Complete == 1);
                //    }
                //    else
                //    {
                //        var poidlist = _context.ViewPOPrint.Where(x => x.CategoryID == _search.RMCategoryID).Select(x => x.Poid).Distinct().ToList();
                //        query = query.Where(x => poidlist.Contains(x.Poid) && x.Complete == 1);
                //    }
                //}
                //if (!string.IsNullOrEmpty(_search.RMName))
                //{
                //    var poidlist = _context.ViewPOPrint.Where(x => x.Full_Name.Contains(_search.RMName) || x.Code.Contains(_search.RMName)).Select(x => x.Poid).Distinct().ToList();
                //    query = query.Where(x => poidlist.Contains(x.Poid) && x.Complete == 1);
                //}
                if (!string.IsNullOrEmpty(_search.RMName))
                    query = query.Where(x => x.Full_Name.Contains(_search.RMName) || x.Code.Contains(_search.RMName));
                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchID == _search.BranchID);
                if (_search.SupplierId > 0)
                    query = query.Where(x => x.Sid == _search.SupplierId && x.Complete == 1);
                if (_search.MonthId > 0)
                    query = query.Where(x => x.Podate.Month == _search.MonthId && x.Complete == 1);
                if (_search.YearName > 0)
                    query = query.Where(x => x.Podate.Year == _search.YearName && x.Complete == 1);
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.Pono.Contains(_search.PONO) && x.Complete == 1);
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _search.Session_Year && x.Complete == 1);
                if (_search.CancelStatus != 2)
                    query = query.Where(x => x.CancelStatus == _search.CancelStatus && x.Complete == 1);

                if (_search.CID > 0)
                    query = query.Where(x => x.CID == _search.CID && x.Complete == 1);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 1)
                    query = query.Where(x => x.Podate >= (_search.PODateFrom) && x.Podate <= _search.PODateTo && x.Complete == 1);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 0)
                    query = query.Where(x => x.Podate == (_search.PODateFrom) && x.Complete == 1);

                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
                    query = query.Where(x => x.Dldate >= (_search.DeliveryDateFrom) && x.Dldate <= _search.DeliveryDateTo && x.Complete == 1);
                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
                    query = query.Where(x => x.Dldate == (_search.DeliveryDateFrom) && x.Complete == 1);

                query = query.OrderByDescending(x => x.Poid).ThenBy(x => x.SNo);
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
        [Route("UndoCompletedPOList/{poid}")]
        public IActionResult UndoCompletedPOList(long poid)
        {
            try
            {
                var existingPO = _context.Pomaster.Find(poid);
                existingPO.Complete = 0;
                _context.Pomaster.Update(existingPO);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        #endregion

        #region DalayedMeterialList
        [HttpPost]
        [Route("GetDelayedMaterialList")]
        public IActionResult GetDelayedMaterialList([FromBody] POSearch _search)
        {
            try
            {
                IQueryable<ViewDelayedMaterial> query = _context.ViewDelayedMaterial;


                if (_search.SupplierId > 0)
                    query = query.Where(x => x.SID == _search.SupplierId);
                if (_search.MonthId > 0)
                    query = query.Where(x => x.Podate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.Podate.Year == _search.YearName);
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.PONO.Contains(_search.PONO));
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 1)
                    query = query.Where(x => x.Podate >= (_search.PODateFrom) && x.Podate <= _search.PODateTo);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 0)
                    query = query.Where(x => x.Podate == (_search.PODateFrom));


                query = query.OrderByDescending(x => x.POID).ThenBy(x => x.SID);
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
        #endregion
        [HttpGet]
        [Route("POTypeList")]
        public IActionResult POTypeList()
        {
            try
            {
                var list = _context.POType.OrderBy(x => x.POTypeId)
                    .Select(x => new { id = x.POTypeId, value = x.POTypeName }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        [Route("PutApprovedStatus")]
        public IActionResult PutApprovedStatus([FromBody] POMaster value)
        {
            try
            {
                var existingPO = _context.Pomaster.Find(value.Poid);
                if (existingPO != null)
                {
                    existingPO.IsApproved = value.IsApproved;
                    existingPO.ApprovedBy = value.ApprovedBy;
                    existingPO.ApprovedDate = value.ApprovedDate;
                    _context.Pomaster.Update(existingPO);

                    // ✅ Create Log Entry
                    var log = new DelLog_POApproval
                    {
                        Poid = existingPO.Poid,
                        IsApproved = existingPO.IsApproved,
                        ApprovedBy = existingPO.ApprovedBy,
                        ApprovedDate = existingPO.ApprovedDate,
                        ActionDate = DateTime.Now
                    };
                    _context.DelLog_POApproval.Add(log);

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
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPORMHistoryList/{ritemid}")]
        public IQueryable<ViewPOPrint> GetPORMHistoryList(long ritemid)
        {
            return _context.ViewPOPrint.Where(x => x.RItem_Id == ritemid).OrderByDescending(x => x.Poid).AsQueryable();
        }

        [HttpPost]
        [Route("PostImportForm")]
        public IActionResult PostImportForm([FromBody] ImportFormMaster value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                long ImportFormMasterId = 0;
                ImportFormMaster _oImportFormMaster = new ImportFormMaster();
                _oImportFormMaster = _context.ImportFormMaster.OrderBy(x => x.ImportFormMasterID).LastOrDefault();
                ImportFormMasterId = (_oImportFormMaster == null ? 0 : _oImportFormMaster.ImportFormMasterID) + 1;
                value.ImportFormMasterID = ImportFormMasterId;

                long ImportFormChildId;
                ImportFormChild _oImportFormChild = new ImportFormChild();
                _oImportFormChild = _context.ImportFormChild.OrderBy(x => x.ImportFormChildID).LastOrDefault();
                ImportFormChildId = (_oImportFormChild == null ? 0 : _oImportFormChild.ImportFormChildID) + 1;
                foreach (var onerow in value.ImportFormChild)
                {
                    onerow.ImportFormChildID = ImportFormChildId;
                    ImportFormChildId++;
                }
                _context.ImportFormMaster.Add(value);
                _context.SaveChanges();
                aPIPostResponse.DocType = "ImportForm";
                aPIPostResponse.DocId = ImportFormMasterId;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = value.InvoiceDate;
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckInvoiceNo")]
        public IActionResult CheckInvoiceNo(string InvoiceNo)
        {
            try
            {
                var existingCheckinvoiceNo = _context.ImportFormMaster.Where(x => x.InvoiceNo == InvoiceNo).FirstOrDefault<ImportFormMaster>();
                if (existingCheckinvoiceNo != null)
                    return Ok(1);
                else
                    return Ok(0);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckBillOfEntryNo")]
        public IActionResult CheckBillOfEntryNo(string BillOfEntryNo)
        {
            try
            {
                var existingCheckBillOfEntryNo = _context.ImportFormMaster.Where(x => x.BillOfEntryNo == BillOfEntryNo).FirstOrDefault<ImportFormMaster>();
                if (existingCheckBillOfEntryNo != null)
                    return Ok(1);
                else
                    return Ok(0);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetImportFormList/{id}")]
        public IActionResult GetImportFormList(long id)
        {
            try
            {
                var record = _context.ViewImportFormList.Where(x => x.ImportFormMasterID == id).OrderBy(x => x.ImportFormMasterID).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteImportForm/{id}")]
        public IActionResult DeleteImportForm(int id)
        {
            try
            {
                var existingimportform = _context.ImportFormMaster.Where(x => x.ImportFormMasterID == id).Include(x => x.ImportFormChild).ToList();
                if (existingimportform != null)
                {
                    _context.ImportFormMaster.RemoveRange(existingimportform);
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
        [Route("GetPONoList/{suppid}")]
        public IActionResult GetPONoList(long suppid)
        {
            try
            {
                object PoNoList;
                PoNoList = _context.ViewPOForImport.Where(x => x.SID == suppid)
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
        [Route("GetImportMasterList")]
        public IActionResult GetImportMasterList([FromBody] POSearch obj)
        {
            try
            {
                IQueryable<ViewImportForm> query = _context.ViewImportForm;

                if (!string.IsNullOrEmpty(obj.InvoiceNo))
                    query = query.Where(x => x.InvoiceNo.Contains(obj.InvoiceNo));

                if (!string.IsNullOrEmpty(obj.BillOfEntryNo))
                    query = query.Where(x => x.BillOfEntryNo.Contains(obj.BillOfEntryNo));

                if (!string.IsNullOrEmpty(obj.CName))
                    query = query.Where(x => x.CName.Contains(obj.CName));

                if (obj.Conversion > 0)

                    query = query.Where(x => x.Conversion == (obj.Conversion));
                if (obj.ChkInvoiceDateFromInt == 1 && obj.ChkInvoiceDateToInt == 1)
                    query = query.Where(x => x.InvoiceDate >= (obj.InvoiceDateFrom) && x.InvoiceDate <= obj.InvoiceDateTo);
                if (obj.ChkInvoiceDateFromInt == 1 && obj.ChkInvoiceDateToInt == 0)
                    query = query.Where(x => x.InvoiceDate == (obj.InvoiceDateFrom));

                if (obj.ChkBillOfEntryDateFromInt == 1 && obj.ChkBillOfEntryDateToInt == 1)
                    query = query.Where(x => x.BillOfEntryDate >= (obj.BillOfEntryDateFrom) && x.BillOfEntryDate <= obj.BillOfEntryDateTo);
                if (obj.ChkBillOfEntryDateFromInt == 1 && obj.ChkBillOfEntryDateToInt == 0)
                    query = query.Where(x => x.BillOfEntryDate == (obj.BillOfEntryDateFrom));
                query = query.OrderBy(x => x.ImportFormMasterID);
                int pageSize = obj.length != null ? Convert.ToInt32(obj.length) : 0;
                int skip = obj.start != null ? Convert.ToInt32(obj.start) : 0;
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
        [Route("GetMultiPOChildRecord")]
        public IActionResult GetMultiPOChildRecord(long[] poids)
        {
            try
            {
                var pochildrecord = _context.ViewPOForImport.Where(x => poids.Contains(x.POID)).OrderBy(x => x.POChildID).ToList();
                return Ok(pochildrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostPORMScheduling")]
        public IActionResult PostPORMScheduling([FromBody] List<TblPORMSchedulingDetails> value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                long PORMSchedulingId = 0;
                TblPORMSchedulingDetails _oPORMSchedulingDetails = new TblPORMSchedulingDetails();
                _oPORMSchedulingDetails = _context.TblPORMSchedulingDetails.OrderBy(x => x.PORMSchedulingId).LastOrDefault();
                PORMSchedulingId = (_oPORMSchedulingDetails == null ? 0 : _oPORMSchedulingDetails.PORMSchedulingId) + 1;
                foreach (var onerow in value)
                {
                    var existingimportform = _context.TblPORMSchedulingDetails.Where(x => x.POChildId == onerow.POChildId).ToList();
                    if (existingimportform.Count > 0)
                    {
                        _context.TblPORMSchedulingDetails.RemoveRange(existingimportform);
                        _context.SaveChanges();
                    }
                    onerow.PORMSchedulingId = PORMSchedulingId;
                    _context.TblPORMSchedulingDetails.Add(onerow);
                    PORMSchedulingId++;
                }
                _context.SaveChanges();
                aPIPostResponse.DocType = "PO RM Scheduling";
                aPIPostResponse.DocId = PORMSchedulingId;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = DateTime.Now.Date;
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetPODetailsWithPORMSechdulingList/{id}")]
        public IActionResult GetPODetailsWithPORMSechdulingList(long id)
        {
            List<ViewPOPrint> _oViewPOPrint = _context.ViewPOPrint.Where(x => x.Poid == id).ToList();
            List<ViewPORMSechduling> _oViewPORMSechduling = _context.ViewPORMSechduling.Where(x => x.POID == id).ToList();
            var jsonData = new { ViewPOPrint = _oViewPOPrint, ViewPORMSechduling = _oViewPORMSechduling };
            return Ok(jsonData);
        }

        [HttpGet]
        [Route("GetPOForPrintWithScheduling/{id}")]
        public IQueryable<ViewPOPrintWithScheduling> GetPOForPrintWithScheduling(long id)
        {
            return _context.ViewPOPrintWithScheduling.Where(x => x.Poid == id).AsQueryable();
        }

        [HttpPost]
        [Route("ViewPOMaster")]
        public IActionResult ViewPOMaster([FromBody] POSearch _search)
        {
            try
            {
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                IQueryable<ViewPOMasterList> query = _context.ViewPOMasterList;

                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchId == _search.BranchID);

                if (_search.ChkCreationDateFromInt == 1 && _search.ChkCreationDateToInt == 1)
                    query = query.Where(x => x.EntryDate >= (_search.CreationDateFrom) && x.EntryDate <= _search.CreationDateTo);
                if (_search.ChkCreationDateFromInt == 1 && _search.ChkCreationDateToInt == 0)
                    query = query.Where(x => x.EntryDate == (_search.CreationDateFrom));

                if (_search.SupplierId > 0)
                    query = query.Where(x => x.SID == _search.SupplierId);
                if (_search.ShipToId > 0)
                    query = query.Where(x => x.ShipToId == _search.ShipToId);
                if (_search.MonthId > 0)
                    query = query.Where(x => x.PODate.Month == _search.MonthId);
                if (_search.YearName > 0)
                    query = query.Where(x => x.PODate.Year == _search.YearName);
                if (!string.IsNullOrEmpty(_search.PONO))
                    query = query.Where(x => x.PONO.Contains(_search.PONO));
                if (_search.Session_Year != "-- Select --")
                    query = query.Where(x => x.Sessionyear == _search.Session_Year);
                if (_search.CancelStatus != 2)
                    query = query.Where(x => x.CancelStatus == _search.CancelStatus);
                //if (_search.ApprovedStatus != 2)
                //    query = query.Where(x => x.IsApproved == _search.ApprovedStatus);
                if (_search.CID > 0)
                    query = query.Where(x => x.CID == _search.CID);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 1)
                    query = query.Where(x => x.PODate >= (_search.PODateFrom) && x.PODate <= _search.PODateTo);
                if (_search.ChkPODateFromInt == 1 && _search.ChkPODateToInt == 0)
                    query = query.Where(x => x.PODate == (_search.PODateFrom));

                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
                    query = query.Where(x => x.DLDate >= (_search.DeliveryDateFrom) && x.DLDate <= _search.DeliveryDateTo);
                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
                    query = query.Where(x => x.DLDate == (_search.DeliveryDateFrom));
                if (_search.POTypeId > 0)
                    query = query.Where(x => x.POTypeId == _search.POTypeId);

                query = query.OrderByDescending(x => x.POID);
                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
               
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, pageSize = pageSize, skip = skip, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("PODetails/{id}")]
        public IQueryable<ViewPOPrint> PODetails(long id)
        {
            return _context.ViewPOPrint.Where(x => x.Poid == id).OrderBy(x => x.SNo).AsQueryable();
        }


        [Route("RItemShow/{id}")]
        public IActionResult RItemShow(long id)
        {
            try
            {
                //var result = _context.Set<ViewRItemShow>().FromSql("SELECT * FROM View_RItemShow where RItem_Id =" + id);
                //return Ok(result);
                return Ok(_context.ViewRItemShow.Where(x => x.RitemId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        [Route("PutRejectStatus")]
        public IActionResult PutRejectStatus([FromBody] POMaster value)
        {
            try
            {
                var existingPO = _context.Pomaster.Find(value.Poid);
                if (existingPO != null)
                {
                    existingPO.IsApproved = value.IsApproved;   // yahan false aayega reject case me
                    existingPO.ApprovedBy = value.ApprovedBy;
                    existingPO.ApprovedDate = value.ApprovedDate;
                    _context.Pomaster.Update(existingPO);

                    
                    var log = new DelLog_POApproval
                    {
                        Poid = existingPO.Poid,
                        IsApproved = existingPO.IsApproved,   // false
                        ApprovedBy = existingPO.ApprovedBy,
                        ApprovedDate = existingPO.ApprovedDate,
                        ActionDate = DateTime.Now
                    };
                    _context.DelLog_POApproval.Add(log);

                    _context.SaveChanges();
                }
                else
                {
                    return Ok("Record Not Found");
                }
                return Ok("Record Rejected");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpPost]
        [Route("POApprovalList")]
        public IActionResult POApprovalList([FromBody] POSearch _search)
        {
            try
            {
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                IQueryable<ViewPOApprovalList> query = _context.ViewPOApprovalList;
                query = query.OrderByDescending(x => x.POID);
                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, pageSize = pageSize, skip = skip, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


    }
}
