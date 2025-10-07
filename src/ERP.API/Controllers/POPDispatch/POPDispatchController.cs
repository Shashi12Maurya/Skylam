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

namespace ERP.API.Controllers.POPDispatch
{
    [Route("api/[controller]")]
    public class POPDispatchController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public POPDispatchController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values

        [HttpGet]
        [Route("GetPOPItemsForDispatch")]
        public IActionResult GetPOPItemsForDispatch()
        {
            try
            {
                object productcode = _context.ProductDetails.Where(x=>x.MasterBelongTo == 109).OrderBy(c => c.Code).Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();//109 For POP Category
                return Ok(productcode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [Route("GetNewDispatchNo")]
        public IActionResult GetNewDispatchNo()
        {
            try
            {
                string DisplayString = NewPOPNo();
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private string NewPOPNo()
        {
            try
            {
                string sort_session = API.Helper.Create_Sort_Session();
                string session = API.Helper.Create_Session();
                long Serial = 0;
                var FirstRecord = _context.POPDispatchMaster.OrderBy(x => x.POPDispatchMasterId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "POPDispatch").FirstOrDefault();
                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.POPDispatchMaster.Where(x => x.SessionYear == session).OrderBy(x => x.POPDispatchSNo).LastOrDefault();
                    Serial = (LastRecord == null ? 1000 : LastRecord.POPDispatchSNo) + 1;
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

        private long NewPOPDispatchSNo()
        {
            string session = API.Helper.Create_Session();
            long SerialNo = 0;
            var FirstRecord = _context.POPDispatchMaster.OrderBy(x => x.POPDispatchMasterId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "POPDispatch").FirstOrDefault();
                SerialNo = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.POPDispatchMaster.Where(x => x.SessionYear == session).OrderBy(x => x.POPDispatchSNo).LastOrDefault();
                SerialNo = (LastRecord == null ? 0 : LastRecord.POPDispatchSNo) + 1;
            }
            return SerialNo;
        }

        [Route("PostPOPDispatch")]
        [HttpPost]
        public IActionResult PostPOPDispatch([FromBody] POPDispatchMaster value)
        {
            int DispatchCompleteStatus = 0;
            long dispatchmasterid = 0;
            var TotalScnnedQR = 0;
            string DispatchNo = "";
            long productid = 0;
            string gradecode = "";
            string productcode = "";
            double currstock = 0;
            int qtyfordispatch = 0;
            int BalanceToDispatch = 0;          
            try
            {
                //check 
                if (value == null || value.POPDispatchChild.Count == 0)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "No Data Found" });
                }
                productid = value.POPDispatchChild.FirstOrDefault().ProductId;
                gradecode = value.POPDispatchChild.FirstOrDefault().GradeCode;
                qtyfordispatch = value.POPDispatchChild.FirstOrDefault().Quantity;

                if (value.POPDispatchChild.FirstOrDefault().ProductId == 0)
                {
                    var qrcheck = _context.TblFolderProductionChild.FirstOrDefault(x => x.QRCode == value.POPDispatchChild.FirstOrDefault().QRCode);                   

                    if (qrcheck == null)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Invalid QRCode" });
                    }
                    if (qrcheck.QRDispatchStatus == 1)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QRCode already Scanned." });
                    }
                    if (qrcheck.QRDispatchStatus == 3)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QRCode Scrapped" });
                    }

                    productid = qrcheck.ProductId;
                    gradecode = qrcheck.GradeCode;
                    qtyfordispatch = qrcheck.Quantity;

                    qrcheck.QRDispatchStatus = 1;
                    _context.TblFolderProductionChild.Update(qrcheck);
                }

                var product = _context.ProductDetails.FirstOrDefault(x => x.FitemId == productid);
                //var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == productid && x.GradeCode == gradecode);
                //if (CurrStock == null)
                //{
                //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Stock not found for the given product and grade." });
                //}

                //if (CurrStock.CurrentStock < qtyfordispatch)
                //{
                //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Quantity should be less than or equal to current stock - " + CurrStock.CurrentStock.ToString() });
                //}

                productcode = product.Code;
                var ExistingDispatch = _context.POPDispatchMaster.FirstOrDefault(x => x.POPDispatchMasterId == value.POPDispatchMasterId && x.BuyerId == value.BuyerId);

                List<POPDispatchChild> _lstdispatchchild = new List<POPDispatchChild>();
                POPDispatchChild dispatchchild = new POPDispatchChild();
                if (ExistingDispatch != null)
                {
                    dispatchchild = new POPDispatchChild();
                    dispatchmasterid = value.POPDispatchMasterId;
                    DispatchCompleteStatus = ExistingDispatch.POPDispatchCompleteStatus;
                    DispatchNo = ExistingDispatch.POPDispatchNo;
                    //Child Entry
                    dispatchchild.POPDispatchMasterId = dispatchmasterid;
                    dispatchchild.QRScanDateTime = DateTime.Now;
                    dispatchchild.GradeCode = gradecode;
                    dispatchchild.ProductId = productid;
                    dispatchchild.QRCode = value.POPDispatchChild.FirstOrDefault().QRCode;
                    dispatchchild.Quantity = qtyfordispatch;
                    dispatchchild.ScanUserId = value.POPDispatchChild.FirstOrDefault().ScanUserId;
                    _context.POPDispatchChild.Add(dispatchchild);
                }
                else
                {
                    //Master and Child
                    var lastDispatch = _context.POPDispatchMaster.OrderBy(x => x.POPDispatchMasterId).LastOrDefault();
                    dispatchmasterid = (lastDispatch == null ? 0 : lastDispatch.POPDispatchMasterId) + 1;
                    dispatchchild = new POPDispatchChild();
                    dispatchchild.POPDispatchMasterId = dispatchmasterid;
                    dispatchchild.QRScanDateTime = DateTime.Now;
                    dispatchchild.GradeCode = gradecode;
                    dispatchchild.ProductId = productid;
                    dispatchchild.QRCode = value.POPDispatchChild.FirstOrDefault().QRCode;
                    dispatchchild.Quantity = qtyfordispatch;
                    dispatchchild.ScanUserId = value.POPDispatchChild.FirstOrDefault().ScanUserId;
                    _lstdispatchchild.Add(dispatchchild);

                    value.POPDispatchChild = _lstdispatchchild;
                    value.POPDispatchMasterId = dispatchmasterid;
                    value.TotalQty = 0;
                    value.POPDispatchSNo = NewPOPDispatchSNo();
                    value.POPDispatchNo = NewPOPNo();
                    value.POPDispatchCompleteStatus = 0;
                    value.POPDispatchDate = DateTime.Now.Date;
                    value.POPDispatchCompleteDate = DateTime.Now.Date;
                    DispatchNo = "";
                    _context.POPDispatchMaster.Add(value);
                }
                _context.SaveChanges();
                TotalScnnedQR = _context.POPDispatchChild.Where(x => x.POPDispatchMasterId == dispatchmasterid).Sum(x => x.Quantity);
                TotalScnnedQR = (TotalScnnedQR == 0) ? qtyfordispatch : TotalScnnedQR;
                return Ok(new { StatusCode = 200, TotalScannedQR = TotalScnnedQR, DispatchNo, DispatchMasterId = dispatchmasterid, DispatchCompleteStatus = DispatchCompleteStatus, productcode, message = "QRCode Scanned " });
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500, TotalScannedQR = TotalScnnedQR, message = "API failed to get record from server. Try again." });
            }
        }

        [Route("PostCompletePOPDispatch")]
        [HttpPost]
        public IActionResult PostCompletePOPDispatch([FromBody] POPDispatchMaster value)
        {
            try
            {
                var ExistingDispatch = _context.POPDispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.POPDispatchMasterId == value.POPDispatchMasterId && x.POPDispatchCompleteStatus == value.POPDispatchCompleteStatus);
                int POPDispatchCompleteStatus = 0;

                if (ExistingDispatch != null)
                {
                    if (value.POPDispatchCompleteStatus == 0)
                    {
                        var TotalScnnedQR = _context.POPDispatchChild.Where(x => x.POPDispatchMasterId == ExistingDispatch.POPDispatchMasterId).Sum(x => x.Quantity);
                        ExistingDispatch.VehicleNo = value.VehicleNo;
                        ExistingDispatch.Driver = value.Driver;
                        ExistingDispatch.ContactNo = value.ContactNo;
                        ExistingDispatch.TotalQty = TotalScnnedQR;
                        ExistingDispatch.POPDispatchCompleteStatus = 1;
                        ExistingDispatch.POPDispatchCompleteDate = DateTime.Now;
                    }
                    else
                    {
                        ExistingDispatch.POPDispatchCompleteStatus = 2;
                        ExistingDispatch.POPDispatchCompleteDate = DateTime.Now;
                    }
                    _context.POPDispatchMaster.Update(ExistingDispatch);
                    POPDispatchCompleteStatus = ExistingDispatch.POPDispatchCompleteStatus;
                }
                _context.SaveChanges();
                return Ok(new { StatusCode = 200, DispatchCompleteStatus = POPDispatchCompleteStatus });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("POPDispatchList")]
        public IActionResult POPDispatchList([FromBody] POPDispatchSearch _osearch)
        {
            try
            {
                IQueryable<ViewPOPDispatchMasterList> query = _context.ViewPOPDispatchMasterList;

                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.POPDispatchDate >= (_osearch.DateFrom) && x.POPDispatchDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.POPDispatchDate == (_osearch.DateFrom));

                if (_osearch.POPDispatchStatusId != 3)
                    query = query.Where(x => x.POPDispatchCompleteStatus == _osearch.POPDispatchStatusId);

                if (_osearch.POPDispatchMasterId > 0)
                    query = query.Where(x => x.POPDispatchMasterId == _osearch.POPDispatchMasterId);

                query = query.OrderByDescending(x => x.POPDispatchMasterId).ThenBy(x => x.POPDispatchDate);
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
        [Route("POPDispatchedProductList/{dispatchmasterid}")]
        public IActionResult POPDispatchedProductList(long dispatchmasterid)
        {
            try
            {
                return Ok((_context.ViewPOPDispatchProductListForScanForm.Where(x => x.POPDispatchMasterId == dispatchmasterid)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeletePOPDispatchedProduct/{dispatchmasterid}/{fitemid}/{quantity}")]
        public IActionResult DeletePOPDispatchedProduct(long dispatchmasterid, long fitemid, int quantity, string gradecode)
        {
            try
            {
                var TotalQty = 0;
                var existingdispatchedproduct = _context.POPDispatchChild.Where(x => x.POPDispatchMasterId == dispatchmasterid && x.ProductId == fitemid && x.GradeCode == gradecode).ToList();
                if (existingdispatchedproduct.Count > 0)
                {
                    foreach (var onerecoed in existingdispatchedproduct)
                    {
                        if (onerecoed.QRCode != "-")
                        {
                            var ExistingOpStock = _context.TblFolderProductionChild.Where(x => x.QRCode == onerecoed.QRCode).OrderBy(x => x.FolderProductionChildId).FirstOrDefault();
                            ExistingOpStock.QRDispatchStatus = 0;
                            _context.TblFolderProductionChild.Update(ExistingOpStock);
                            _context.SaveChanges();
                        }
                    }
                    _context.POPDispatchChild.RemoveRange(existingdispatchedproduct);
                    _context.SaveChanges();

                    var existingrecord = _context.POPDispatchMaster.FirstOrDefault(x => x.POPDispatchMasterId == dispatchmasterid);
                    TotalQty = existingrecord.TotalQty;
                    existingrecord.TotalQty = (TotalQty - quantity);
                    _context.POPDispatchMaster.Update(existingrecord);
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

        [Route("DeleteQR")]
        [HttpPost]
        public IActionResult DeleteQR([FromBody] POPDispatchMaster value)
        {
            try
            {
                var StatusCode = 400;
                var message = "Record not found";
                var existingchildrecord = _context.POPDispatchChild.FirstOrDefault(x => x.QRCode == value.POPDispatchChild.FirstOrDefault().QRCode);
                if (existingchildrecord != null)
                {
                    var ExistingOpStock = _context.TblFolderProductionChild.Where(x => x.QRCode == existingchildrecord.QRCode).OrderBy(x => x.FolderProductionChildId).FirstOrDefault();
                    ExistingOpStock.QRDispatchStatus = 0;
                    _context.TblFolderProductionChild.Update(ExistingOpStock);
                    _context.SaveChanges();
                    _context.POPDispatchChild.Remove(existingchildrecord);
                    _context.SaveChanges();
                    var remainingChildRecords = _context.POPDispatchChild.Where(x => x.POPDispatchMasterId == value.POPDispatchMasterId).ToList();
                    if (remainingChildRecords.Count == 0)
                    {
                        var existingrecord = _context.POPDispatchMaster.FirstOrDefault(x => x.POPDispatchMasterId == value.POPDispatchMasterId && x.BuyerId == value.BuyerId && x.POPDispatchCompleteStatus != 2);
                        if (existingrecord != null)
                        {
                            _context.POPDispatchMaster.Remove(existingrecord);
                            _context.SaveChanges();
                        }
                    }
                    StatusCode = 200;
                    message = "QR Code Deleted";
                }
               
                return Ok(new { StatusCode = StatusCode, message = message });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductList")]
        public IActionResult GetProductList()
        {
            try
            {
                object productcode = _context.ProductDetails.Where(x => x.BelongTo == 2)
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(productcode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        //[HttpDelete]
        //[Route("DeletePOPDispatch/{id}")]
        //public IActionResult DeletePOPDispatch(long id)
        //{
        //    try
        //    {
        //        var existingDispatch = _context.POPDispatchMaster.Where(x => x.POPDispatchMasterId == id && x.POPDispatchCompleteStatus != 2).Include(x => x.POPDispatchChild).SingleOrDefault();
        //        if (existingDispatch != null)
        //        {
        //            foreach(var onerecord in existingDispatch.POPDispatchChild)
        //            {
        //                var opstockdetails = _context.TblFolderProductionChild.FirstOrDefault(x => x.QRCode == onerecord.QRCode);
        //                if(opstockdetails != null)
        //                {
        //                    opstockdetails.QRDispatchStatus = 0;
        //                    _context.TblFolderProductionChild.Update(opstockdetails);
        //                    _context.SaveChanges();
        //                }
        //            }
        //            _context.POPDispatchMaster.Remove(existingDispatch);
        //            _context.SaveChanges();
        //            return Ok("Record Deleted");
        //        }
        //        else
        //        {
        //            return Ok("Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetPOPDispatchData/{buyerid}")]
        public IActionResult GetPOPDispatchData(long buyerid)
        {
            try
            {
                int DispatchFoundStatus = 3;
                long POPDispatchMasterId = 0;
                long TotalQty = 0;
                var checkExistingDispatch = _context.ViewPOPDispatchChild.Where(x => x.BuyerId == buyerid && x.POPDispatchCompleteStatus != 2).ToList();

                if (checkExistingDispatch.Count > 0)
                {
                    POPDispatchMasterId = checkExistingDispatch.FirstOrDefault().POPDispatchMasterId;
                    TotalQty = checkExistingDispatch.Sum(x => x.Quantity);
                    DispatchFoundStatus = 1;
                    return Ok(new { DispatchFoundStatus, POPDispatchMasterId, TotalQty});
                }
                var existingbuyerdispatch = _context.POPDispatchMaster.Where(x => x.BuyerId == buyerid && x.POPDispatchCompleteStatus != 2).ToList();
                if(existingbuyerdispatch.Count > 0)
                {
                    DispatchFoundStatus = 2;
                    var dispatchno= _context.POPDispatchMaster.Where(x =>x.BuyerId == buyerid && x.POPDispatchCompleteStatus != 2).Select(x => new { Id = x.POPDispatchMasterId, Value = x.POPDispatchNo }).ToList();
                    return Ok(new { DispatchFoundStatus, dispatchno });
                }
                return Ok(new { DispatchFoundStatus });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("POPDispatchedQRList/{dispatchmasterid}")]
        public IActionResult POPDispatchedQRList(long dispatchmasterid)
        {
            try
            {
                return Ok((_context.ViewPOPDispatchQR.Where(x => x.POPDispatchMasterId == dispatchmasterid)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPOPDispatchNoList")]
        public IActionResult GetPOPDispatchNoList()
        {
            try
            {
                object popdispatch = _context.POPDispatchMaster.OrderBy(c => c.POPDispatchNo).Select(x => new { Id = x.POPDispatchMasterId, Value = x.POPDispatchNo }).ToList();
                return Ok(popdispatch);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("POPStockList")]
        public IActionResult POPStockList([FromBody] POPDispatchSearch _osearch)
        {
            try
            {
                IQueryable<ViewPOPStock> query = _context.ViewPOPStock;

                if (_osearch.CategoryId > 0)
                    query = query.Where(x => x.ProductCategoryID == _osearch.CategoryId);

                if (_osearch.SubCategoryId > 0)
                    query = query.Where(x => x.ProductSubCategoryID == _osearch.SubCategoryId);

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.FitemId == _osearch.ProductId);

                query = query.OrderBy(x => x.ProductCategoryName).ThenBy(x => x.ProductSubCategoryName).ThenBy(x=>x.Code);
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

        [HttpDelete]
        [Route("DeletePOPDispatch/{id}")]
        public IActionResult DeletePOPDispatch(long id)
        {
            try
            {
                var existingDispatch = _context.POPDispatchMaster
                    .Where(x => x.POPDispatchMasterId == id && x.POPDispatchCompleteStatus != 2)
                    .Include(x => x.POPDispatchChild)
                    .SingleOrDefault();

                if (existingDispatch != null)
                {
                    // ✅ Step 1: Log master before delete
                    DelLog_POPDispatchMaster logMaster = new DelLog_POPDispatchMaster
                    {
                        POPDispatchMasterId = existingDispatch.POPDispatchMasterId,
                        BuyerId = existingDispatch.BuyerId,
                        POPDispatchNo = existingDispatch.POPDispatchNo,
                        POPDispatchSNo = existingDispatch.POPDispatchSNo,
                        POPDispatchDate = existingDispatch.POPDispatchDate,
                        VehicleNo = existingDispatch.VehicleNo,
                        Driver = existingDispatch.Driver,
                        ContactNo = existingDispatch.ContactNo,
                        TotalQty = existingDispatch.TotalQty,
                        POPDispatchCompleteStatus = existingDispatch.POPDispatchCompleteStatus,
                        SessionYear = existingDispatch.SessionYear,
                        UserId = existingDispatch.UserId,
                        EntryDate = existingDispatch.EntryDate,
                        POPDispatchCompleteDate = existingDispatch.POPDispatchCompleteDate,
                        DelDate = DateTime.Now,
                        DelUserId = existingDispatch.UserId
                    };

                    // ✅ Step 2: Log child
                    List<DelLog_POPDispatchChild> logChildren = new List<DelLog_POPDispatchChild>();
                    foreach (var onerecord in existingDispatch.POPDispatchChild)
                    {
                        var logChild = new DelLog_POPDispatchChild
                        {
                            POPDispatchChildId = onerecord.POPDispatchChildId,
                            POPDispatchMasterId = onerecord.POPDispatchMasterId,
                            QRCode = onerecord.QRCode,
                            Quantity = onerecord.Quantity,
                            QRScanDateTime = onerecord.QRScanDateTime,
                            GradeCode = onerecord.GradeCode,
                            ProductId = onerecord.ProductId,
                            ScanUserId = onerecord.ScanUserId,
                            DelUserId = existingDispatch.UserId,
                            DelDate = DateTime.Now
                        };
                        logChildren.Add(logChild);
                    }

                    // ✅ Step 3: Update QR Dispatch Status
                    foreach (var onerecord in existingDispatch.POPDispatchChild)
                    {
                        var opstockdetails = _context.TblFolderProductionChild.FirstOrDefault(x => x.QRCode == onerecord.QRCode);
                        if (opstockdetails != null)
                        {
                            opstockdetails.QRDispatchStatus = 0;
                            _context.TblFolderProductionChild.Update(opstockdetails);
                        }
                    }

                    // ✅ Step 4: Save logs and delete
                    _context.DelLog_POPDispatchMaster.Add(logMaster);
                    _context.DelLog_POPDispatchChild.AddRange(logChildren);
                    _context.POPDispatchMaster.Remove(existingDispatch);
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
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

    }
}