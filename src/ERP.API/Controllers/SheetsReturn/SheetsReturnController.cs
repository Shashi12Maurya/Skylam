using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration.Xml;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class SheetsReturnController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public SheetsReturnController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [Route("SheetsReturnNo")]
        public IActionResult SheetsReturnNo()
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
                var FirstRecord = _context.SheetsReturnMaster.OrderBy(x => x.SheetsReturnId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "SheetsReturn").FirstOrDefault();
                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.SheetsReturnMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SheetsReturnSNo).LastOrDefault();
                    Serial = (LastRecord == null ? 1000 : LastRecord.SheetsReturnSNo) + 1;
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

        private long NewSheetsReturnSNo()
        {
            string session = API.Helper.Create_Session();
            long SerialNo = 0;
            var FirstRecord = _context.SheetsReturnMaster.OrderBy(x => x.SheetsReturnId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "SheetsReturn").FirstOrDefault();
                SerialNo = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.SheetsReturnMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SheetsReturnSNo).LastOrDefault();
                SerialNo = (LastRecord == null ? 0 : LastRecord.SheetsReturnSNo) + 1;
            }
            return SerialNo;
        }
        private long NewSheetsReturnId()
        {
            var lastSheetsReturn = _context.SheetsReturnMaster.OrderBy(x => x.SheetsReturnId).LastOrDefault();
            long returnsheetsid = (lastSheetsReturn == null ? 0 : lastSheetsReturn.SheetsReturnId) + 1;
            return returnsheetsid;
        }

        [Route("ReturnEntry")]
        [HttpPost]
        public IActionResult ReturnEntry([FromBody] SheetsReturnMaster value)
        {
            try
            {
                value.SheetsReturnId = NewSheetsReturnId();
                value.SheetsReturnSNo = NewSheetsReturnSNo();
                value.SheetsReturnNo = NewNo();
                value.SheetsReturnStatus = 0;
                value.SheetsReturnCompleteDate = DateTime.Now;
                _context.SheetsReturnMaster.Add(value);
                _context.SaveChanges();
                return Ok(new { StatusCode = 200 });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRefNoList/{buyerid}")]
        public IActionResult GetRefNoList(long buyerid)
        {
            try
            {
                var refnoList = _context.SheetsReturnMaster.Where(x => x.BuyerId == buyerid).Where(x => x.SheetsReturnStatus == 0)
                                                          .OrderBy(x => x.SheetsReturnId)
                                                          .Select(x => new { Id = x.SheetsReturnId, Value = x.RefNo + " @ " + x.SheetsReturnNo })
                                                          .ToList();
                return Ok(refnoList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
       
        [Route("PostSheetsReturn")]
        [HttpPost]
        public IActionResult PostSheetsReturn([FromBody] SheetsReturnMaster value)
        {
            int SheetsReturnStatus = 0;
            long returnsheetsid = 0;
            long dispatchid = 0;
            var TotalScnnedQR = 0;
            string ReturnSheetsNo = "";
            long productid = 0;
            string gradecode = "";
            int returnqty = 0;
            int oldStatus = 0;
            var qrCode = "";
            var DbName = "-";
            try
            {
                //check 
                if (value == null || value.SheetsReturnChild.Count == 0)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "No Data Found" });
                }
                productid = value.SheetsReturnChild.FirstOrDefault().ProductId;
                gradecode = value.SheetsReturnChild.FirstOrDefault().GradeCode;
                returnqty = value.SheetsReturnChild.FirstOrDefault().Quantity;
                if (value.SheetsReturnChild.FirstOrDefault().ProductId == 0)//Working for QR
                {
                    var CheckExistingQR = _context.SheetsReturnChild.FirstOrDefault(x => x.QRCode == value.SheetsReturnChild.FirstOrDefault().QRCode && x.SheetsReturnId == value.SheetsReturnId);
                    if (CheckExistingQR != null)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QR already in Return List." });
                    }
                    var newRecords = new ProductOpStockDetails();
                    var qrcheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.SheetsReturnChild.FirstOrDefault().QRCode);
                    if (qrcheck == null)//NEW Entry
                    {
                        qrCode = value.SheetsReturnChild.FirstOrDefault()?.QRCode;

                        //var result = _context.ProductByQRCodeResult.FromSqlRaw("EXEC usp_GetProductByQRCode @QRCode={0}", qrCode).FirstOrDefault();
                        var result = _context.ProductByQRCodeResult
                      .FromSqlRaw("EXEC usp_GetProductByQRCode @QRCode={0}", qrCode)
                      .AsEnumerable()   // switch to client-side
                      .FirstOrDefault();
                        if(result == null)
                        {
                             return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Invalid QRCode" });
                        }
                        productid = result != null ? result.ProductId : 0;
                        gradecode = result != null ? result.GradeCode : string.Empty;
                        DbName = result != null ? result.DbName : string.Empty;
                        
                        
                    }
                   // if (qrcheck.QRDispatchStatus == 1)
                    else //update existing QR
                    {
                        // Capture old status
                        oldStatus = qrcheck.QRDispatchStatus;

                        qrcheck.QRDispatchStatus = 0;
                        _context.ProductOpStockDetails.Update(qrcheck);
                    }
                    //Log the change
                    var log = new QRDispatchStatusLog
                    {
                        SourceFrom = "PostSheetsReturn",
                        QRCode = qrCode,
                        OldQRDispatchStatus = oldStatus,
                        NewQRDispatchStatus = 0,
                        UserId = value.SheetsReturnChild.FirstOrDefault().ScanUserId,
                        EntryDateTime = DateTime.Now
                    };
                    _context.QRDispatchStatusLog.Add(log);

                    productid = qrcheck != null ? qrcheck.ProductId : productid;
                    gradecode = qrcheck != null ? qrcheck.GradeCode : gradecode;
                    returnqty = qrcheck != null ? qrcheck.Quantity : returnqty;

                    var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
                    long ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId);
                    var newRecord = new ProductOpStockDetails
                    {
                        ProductOpStockId = ++ProductOpStockId,
                        ProductId = productid,
                        RackId = 1,
                        QRCode = value.SheetsReturnChild.FirstOrDefault().QRCode,
                        ProductOpStockEntryDate = DateTime.Now.Date,
                        EntryDate = DateTime.Now,
                        SessionYear = DateTime.Now.Year.ToString(),
                        Verify = 1,
                        UserId = value.SheetsReturnChild.FirstOrDefault().ScanUserId,// value.UserId, // Replace with actual user IDVerify = 0, // Initially set to unverifiedCopy other properties from value if necessary
                        Quantity = 1, // As each record represents one item
                        BatchNo = "Return", // Set the BatchNo for all records
                        GradeCode = gradecode,
                        //Presss = value.Presss,
                        //LoadId = value.LoadId, // Voucher No
                        //Delite = value.Delite,
                        //Reason = value.Reason,
                        //PRDQR= value.PRDQR,
                        Presss = "-",
                        LoadId = "R",// "OP", // Voucher No
                        Delite = 0,
                        Reason = "-",
                        PRDQR = DbName,
                        SNo = 0,
                        VerifiedBy = 0,
                        VerifiedDate = DateTime.Now,
                        ErrorCodeId = 0,
                        BatchSNo = 0,
                        BatchPrefix = "R",
                        PRDId = 0,//If Source Of QR is 2(Return) then PRDId = returnId; ELSE PRDId=0
                        SourceOfQR = 2,
                        OrderMasterId = 0,// value.OrderMasterId,
                        ProductionPlanChildId = 0// value.ProductionPlanChildId
                    };
                    _context.ProductOpStockDetails.Add(newRecord);

                    //var CheckDispatch = _context.ViewDispatchForReturnSheets.FirstOrDefault(x => x.QRCode == value.SheetsReturnChild.FirstOrDefault().QRCode && x.BuyerId == value.BuyerId && x.DispatchCompleteStatus == 2);
                    //if (CheckDispatch == null)
                    //{
                    //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "This QR Not Dispatch To this buyer" });
                    //}                    
                }

                var ExistingSheetsReturn = _context.SheetsReturnMaster.FirstOrDefault(x => x.SheetsReturnId == value.SheetsReturnId && x.BuyerId == value.BuyerId);
                List<SheetsReturnChild> _lstSheetsReturnChild = new List<SheetsReturnChild>();
                SheetsReturnChild sheetsreturnchild = new SheetsReturnChild();
                if (ExistingSheetsReturn != null)
                {
                    sheetsreturnchild = new SheetsReturnChild();
                    sheetsreturnchild.SheetsReturnId = value.SheetsReturnId;
                    sheetsreturnchild.QRCode = value.SheetsReturnChild.FirstOrDefault().QRCode;
                    sheetsreturnchild.GradeCode = gradecode;                   
                    sheetsreturnchild.Quantity = returnqty;
                    sheetsreturnchild.QRScanDateTime = DateTime.Now;
                    sheetsreturnchild.ProductId = productid;
                    sheetsreturnchild.OrderMasterId = value.SheetsReturnChild.FirstOrDefault().OrderMasterId;
                    sheetsreturnchild.ScanUserId = value.SheetsReturnChild.FirstOrDefault().ScanUserId;
                    sheetsreturnchild.GeneratedQR = 0; // for Generated QR = 1 AND for old QR = 0
                    _context.SheetsReturnChild.Add(sheetsreturnchild);
                    _context.SaveChanges();
                }

                TotalScnnedQR = _context.SheetsReturnChild.Where(x => x.SheetsReturnId == value.SheetsReturnId).Sum(x => x.Quantity);
                TotalScnnedQR = (TotalScnnedQR == 0) ? returnqty : TotalScnnedQR;
                //var productcode  = _context.ProductDetails.Where(x => x.FitemId == productid).FirstOrDefault().Code;
                var productcode = _context.ProductDetails.Where(x => x.FitemId == productid).FirstOrDefault()?.Code ?? "-";
                return Ok(new { StatusCode = 200, TotalScannedQR = TotalScnnedQR, ReturnSheetsNo, returnsheetsid, SheetsReturnStatus, productcode, message = "QRCode Scanned " });
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500, TotalScannedQR = TotalScnnedQR, message = "API failed to get record from server. Try again." });
            }
        }

        [Route("PostSheetsReturnStatus")]
        [HttpPost]
        public IActionResult PostSheetsReturnStatus([FromBody] SheetsReturnMaster value)
        {
            try
            {
                var ExistingSheets = _context.SheetsReturnMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.SheetsReturnId == value.SheetsReturnId && x.SheetsReturnStatus == value.SheetsReturnStatus);
                int SheetsReturnStatus = 0;

                if (ExistingSheets != null)
                {
                    if (value.SheetsReturnStatus == 0)
                    {
                        var TotalScnnedQR = _context.SheetsReturnChild.Where(x => x.SheetsReturnId == ExistingSheets.SheetsReturnId).Sum(x => x.Quantity);
                        if (TotalScnnedQR > 0)
                        {
                            ExistingSheets.TotalQty = TotalScnnedQR;
                            ExistingSheets.SheetsReturnStatus = 1;
                            ExistingSheets.SheetsReturnCompleteDate = DateTime.Now;
                        }
                        else
                        {
                            return Ok(new { StatusCode = 400, SheetsReturnStatus });
                        }

                    }
                    _context.SheetsReturnMaster.Update(ExistingSheets);
                    SheetsReturnStatus = ExistingSheets.SheetsReturnStatus;
                }
                _context.SaveChanges();
                return Ok(new { StatusCode = 200, SheetsReturnStatus });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("DeleteQR")]
        [HttpPost]
        public IActionResult DeleteQR([FromBody] SheetsReturnMaster value)
        {
            try
            {
                var StatusCode = 400;
                var message = "Record not found";
                var TotalScnnedQR = 0;
                var existingchildrecord = _context.SheetsReturnChild.FirstOrDefault(x => x.QRCode == value.SheetsReturnChild.FirstOrDefault().QRCode && x.SheetsReturnId == value.SheetsReturnId);
                if (existingchildrecord != null)
                {
                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == existingchildrecord.QRCode && x.SourceOfQR == 2).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                    if (ExistingOpStock != null)
                    {
                        _context.ProductOpStockDetails.Remove(ExistingOpStock);
                        _context.SaveChanges();
                    }

                    var qrcheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.SheetsReturnChild.FirstOrDefault().QRCode);
                    if (qrcheck == null)
                    {
                        return Ok(new { StatusCode = StatusCode, message = message, TotalScnnedQR });
                    }
                    if (qrcheck.QRDispatchStatus == 0)
                    {
                        // Capture old status
                        int oldStatus = qrcheck.QRDispatchStatus;

                        qrcheck.QRDispatchStatus = 1;
                        _context.ProductOpStockDetails.Update(qrcheck);

                        //Log the change
                        var log = new QRDispatchStatusLog
                        {
                            SourceFrom = "DeleteQRInReturn",
                            QRCode = qrcheck.QRCode,
                            OldQRDispatchStatus = oldStatus,
                            NewQRDispatchStatus = 1,
                            UserId = value.SheetsReturnChild.FirstOrDefault().ScanUserId,
                            EntryDateTime = DateTime.Now
                        };
                        _context.QRDispatchStatusLog.Add(log);

                    }
                    var logEntry = new DelLog_SheetsReturnChild
                    {
                        SheetsReturnId = value.SheetsReturnId,                        
                        ProductId = existingchildrecord.ProductId,
                        QRCode = value.SheetsReturnChild.FirstOrDefault().QRCode,
                        ReasonForDelete ="-",
                        QRCodeDeleteDateTime = DateTime.Now,
                        UserId = value.UserId
                    };
                    _context.DelLog_SheetsReturnChild.Add(logEntry);
                    _context.SaveChanges();

                    _context.SheetsReturnChild.Remove(existingchildrecord);
                    _context.SaveChanges();
                    var remainingChildRecords = _context.SheetsReturnChild.Where(x => x.SheetsReturnId == value.SheetsReturnId).ToList();
                    if (remainingChildRecords.Count == 0)
                    {
                        var existingrecord = _context.SheetsReturnMaster.FirstOrDefault(x => x.SheetsReturnId == value.SheetsReturnId && x.BuyerId == value.BuyerId && x.SheetsReturnStatus != 1);
                        if (existingrecord != null)
                        {
                            _context.SheetsReturnMaster.Remove(existingrecord);
                            _context.SaveChanges();
                        }
                    }
                    TotalScnnedQR = _context.SheetsReturnChild.Where(x => x.SheetsReturnId == value.SheetsReturnId).Sum(x => x.Quantity);
                    StatusCode = 200;
                    message = "QR Code Deleted";
                }

                return Ok(new { StatusCode = StatusCode, message = message, TotalScannedQR = TotalScnnedQR });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("SheetsReturnList")]
        public IActionResult SheetsReturnList([FromBody] SheetsReturnSearch _osearch)
        {
            try
            {
                IQueryable<ViewSheetsReturnMaster> query = _context.ViewSheetsReturnMaster;

                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.SheetsReturnDate >= (_osearch.DateFrom) && x.SheetsReturnDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.SheetsReturnDate == (_osearch.DateFrom));

                if (_osearch.SheetsReturnStatusId != 2)
                    query = query.Where(x => x.SheetsReturnStatus == _osearch.SheetsReturnStatusId);

                query = query.OrderByDescending(x => x.SheetsReturnId).ThenBy(x => x.SheetsReturnDate);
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
        [Route("ReturnQRList/{sheetsReturnId}")]
        public IActionResult ReturnQRList(long sheetsReturnId)
        {
            try
            {
                return Ok((_context.ViewSheetsReturnQRList.Where(x => x.SheetsReturnId == sheetsReturnId)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteReturnQR/{SheetsReturnId}/{userId}/{SheetsReturnChildId}")]
        public IActionResult DeleteReturnQR(string QRCode, long SheetsReturnId,int userId,long SheetsReturnChildId)
        {
            try
            {
                var message = "Record not found";
                var existingchildrecord = _context.SheetsReturnChild.FirstOrDefault(x => x.QRCode == QRCode && x.SheetsReturnId == SheetsReturnId && x.SheetsReturnChildId == SheetsReturnChildId);
                if (existingchildrecord != null)
                {
                    var qrcheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == QRCode);
                    if (qrcheck == null)
                    {
                        return Ok(message);
                    }
                    if (qrcheck.QRDispatchStatus == 0)
                    {
                        // Capture old status
                        int oldStatus = qrcheck.QRDispatchStatus;

                        qrcheck.QRDispatchStatus = 1;
                        _context.ProductOpStockDetails.Update(qrcheck);

                        // Log the change
                        var log = new QRDispatchStatusLog
                        {
                            SourceFrom = "DeleteReturnQR", // e.g., ""
                            QRCode = qrcheck.QRCode,
                            OldQRDispatchStatus = oldStatus,
                            NewQRDispatchStatus = 1,
                            UserId = userId, // Set this from context or session
                            EntryDateTime = DateTime.Now
                        };
                        _context.QRDispatchStatusLog.Add(log);

                    }

                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == QRCode && x.SourceOfQR == 2).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                    if (ExistingOpStock != null)
                    {
                        _context.ProductOpStockDetails.Remove(ExistingOpStock);
                        _context.SaveChanges();
                    }
                    var logEntry = new DelLog_SheetsReturnChild
                    {
                        SheetsReturnId = SheetsReturnId,
                        ProductId = existingchildrecord.ProductId,
                        QRCode = QRCode,
                        ReasonForDelete = "-",
                        QRCodeDeleteDateTime = DateTime.Now,
                        UserId = userId
                    };
                    _context.DelLog_SheetsReturnChild.Add(logEntry);
                    _context.SaveChanges();
                    _context.SheetsReturnChild.Remove(existingchildrecord);
                    _context.SaveChanges();
                    var remainingChildRecords = _context.SheetsReturnChild.Where(x => x.SheetsReturnId == SheetsReturnId).ToList();
                    if (remainingChildRecords.Count == 0)
                    {
                        var existingrecord = _context.SheetsReturnMaster.FirstOrDefault(x => x.SheetsReturnId == SheetsReturnId && x.SheetsReturnStatus != 1);
                        if (existingrecord != null)
                        {
                            _context.SheetsReturnMaster.Remove(existingrecord);
                            _context.SaveChanges();
                        }
                    }
                    message = "QR Code Deleted";
                    return Ok(message);
                }
                else
                {
                    return Ok(message);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteAllReturnSheets/{sheetsReturnId}/{userid}")]
        public IActionResult DeleteAllReturnSheets(long sheetsReturnId, int userid)
        {
            try
            {
                var message = "Record not found";
                var existingReturnSheets = _context.SheetsReturnMaster.Where(x => x.SheetsReturnId == sheetsReturnId).FirstOrDefault();
                if (existingReturnSheets != null)
                {
                    var existingQRSheets = _context.SheetsReturnChild.Where(x => x.SheetsReturnId == sheetsReturnId).ToList();
                    if (existingQRSheets.Count > 0)
                    {
                        foreach (var singlesheet in existingQRSheets)
                        {
                            var qrcheck = _context.ProductOpStockDetails.Where(x => x.QRCode == singlesheet.QRCode).FirstOrDefault();
                            if (qrcheck == null)
                            {
                                return Ok(message);
                            }
                            if (qrcheck.QRDispatchStatus == 0)
                            {
                                // Capture old status
                                int oldStatus = qrcheck.QRDispatchStatus;

                                qrcheck.QRDispatchStatus = 1;
                                _context.ProductOpStockDetails.Update(qrcheck);
                                // Log the change
                                var log = new QRDispatchStatusLog
                                {
                                    SourceFrom = "DeleteAllReturnSheets",
                                    QRCode = qrcheck.QRCode,
                                    OldQRDispatchStatus = oldStatus,
                                    NewQRDispatchStatus = 1,
                                    UserId = userid,
                                    EntryDateTime = DateTime.Now
                                };
                                _context.QRDispatchStatusLog.Add(log);
                            }

                            var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == singlesheet.QRCode && x.SourceOfQR == 2).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                            if (ExistingOpStock != null)
                            {
                                _context.ProductOpStockDetails.Remove(ExistingOpStock);
                                _context.SaveChanges();
                            }
                            var logEntry = new DelLog_SheetsReturnChild
                            {
                                SheetsReturnId = existingReturnSheets.SheetsReturnId,
                                ProductId = singlesheet.ProductId,
                                QRCode = singlesheet.QRCode,
                                ReasonForDelete = "-",
                                QRCodeDeleteDateTime = DateTime.Now,
                                UserId = userid
                            };
                            _context.DelLog_SheetsReturnChild.Add(logEntry);
                            _context.SaveChanges();
                        }
                        _context.SheetsReturnChild.RemoveRange(existingQRSheets);
                    }
                    _context.SheetsReturnMaster.Remove(existingReturnSheets);
                    _context.SaveChanges();
                    message = "Sheets Deleted";
                    return Ok(message);
                }
                else
                {
                    return Ok(message);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteQRCode/{id}/{userid}")]
        public IActionResult DeleteQRCode(int id, int userid)
        {
            try
            {
                var existingOpStock = _context.ProductOpStockDetails.Where(x => x.ProductOpStockId == id).FirstOrDefault();
                if (existingOpStock != null)
                {
                    var logEntry = new ProductOpStockLog
                    {
                        BatchNo = existingOpStock.BatchNo,
                        ProductId = existingOpStock.ProductId,
                        RackId = existingOpStock.RackId,
                        GradeCode = existingOpStock.GradeCode,
                        QRCode = existingOpStock.QRCode,
                        DeleteType = "Single",
                        QRCodeDeleteDateTime = DateTime.Now,
                        UserId = userid,
                        ReasonForDelete = "QRCode Delete By User",
                    };
                    _context.ProductOpStockLog.Add(logEntry);
                    _context.SaveChanges();
                    _context.ProductOpStockDetails.Remove(existingOpStock);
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

        //[HttpDelete]
        //[Route("DeleteReturnSheets/{sheetsReturnId}/{productId}")]
        //public IActionResult DeleteDispatchedProduct(long sheetsReturnId, long productId)
        //{
        //    try
        //    {
        //        var TotalQty = 0;
        //        var existingreturnproduct = _context.SheetsReturnChild.Where(x => x.SheetsReturnId == sheetsReturnId && x.ProductId == productId).ToList();
        //        if (existingreturnproduct.Count > 0)
        //        {
        //            foreach (var onerecoed in existingreturnproduct)
        //            {
        //                var qrcheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == onerecoed.QRCode);
        //                if (qrcheck != null)
        //                {
        //                    if (qrcheck.QRDispatchStatus == 0)
        //                    {
        //                        qrcheck.QRDispatchStatus = 1;
        //                        _context.ProductOpStockDetails.Update(qrcheck);
        //                    }
        //                }
        //                else
        //                {
        //                    return Ok("Record Not Deleted");
        //                }


        //                if (onerecoed.QRCode != "-")
        //                {
        //                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == onerecoed.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
        //                    ExistingOpStock.QRDispatchStatus = 0;
        //                    _context.ProductOpStockDetails.Update(ExistingOpStock);
        //                    _context.SaveChanges();
        //                }
        //            }
        //            _context.DispatchChild.RemoveRange(existingdispatchedproduct);
        //            _context.SaveChanges();

        //            var existingrecord = _context.DispatchMaster.FirstOrDefault(x => x.DispatchMasterId == dispatchmasterid);
        //            TotalQty = existingrecord.TotalQty;
        //            existingrecord.TotalQty = (TotalQty - quantity);
        //            _context.DispatchMaster.Update(existingrecord);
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

        //[Route("PostDispatch")]
        //[HttpPost]
        //public IActionResult PostDispatch([FromBody] DispatchMaster value)
        //{
        //    //long dispatchchildid = 0;
        //    int DispatchCompleteStatus = 0;
        //    long dispatchmasterid = 0;
        //    var TotalScnnedQR = 0;
        //    string DispatchNo = "";
        //    long productid = 0;
        //    string gradecode = "";
        //    string productcode = "";
        //    double currstock = 0;
        //    double orderqty = 0;
        //    int qtyfordispatch = 0;
        //    try
        //    {
        //        if (value.DispatchChild.FirstOrDefault().ProductId == 0)
        //        {
        //            var qrcheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.DispatchChild.FirstOrDefault().QRCode);
        //            if (qrcheck == null)
        //            {
        //                return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Invalid QRCode" });
        //            }
        //            productid = qrcheck.ProductId;
        //            gradecode = qrcheck.GradeCode;
        //            qtyfordispatch = qrcheck.Quantity;

        //            productcode = _context.ProductDetails.Where(x => x.FitemId == productid).Select(x => x.Code).FirstOrDefault();
        //            // Check if QRCode already exists
        //            var ExistingQRCode = _context.DispatchChild.FirstOrDefault(x => x.QRCode == value.DispatchChild.FirstOrDefault().QRCode);
        //            if (ExistingQRCode != null)
        //            {
        //                return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QRCode already Scanned." });
        //            }
        //            //var orderCheck = _context.ViewBalanceSaleOrderForScanning.FirstOrDefault(x => x.FitemId == productid && x.OrderMasterID == value.DispatchChild.FirstOrDefault().OrderMasterId);
        //            //orderqty = orderCheck.OrderQty + (orderCheck.OrderQty * .05);
        //            //var checkdispatchqty = _context.DispatchChild.Where(x => x.ProductId == productid && x.OrderMasterId == value.DispatchChild.FirstOrDefault().OrderMasterId).Sum(x => x.Quantity);
        //            //checkdispatchqty += qtyfordispatch;
        //            //if (checkdispatchqty > orderqty)//200(Dispatch qty) > 100 (order qty)
        //            //{
        //            //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"The quantity should be less than order qty " + orderqty.ToString() });
        //            //}
        //            var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == productid && x.GradeCode == gradecode);
        //            if (CurrStock == null || CurrStock.CurrentStock < qtyfordispatch)
        //            {
        //                return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Qty is greater than current stock - " + CurrStock.CurrentStock });
        //            }
        //        }

        //        var lastDispatchChild = _context.DispatchChild.OrderBy(x => x.DispatchChildId).LastOrDefault();
        //        var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.DispatchCompleteStatus != 2);
        //        if (ExistingDispatch != null)
        //        {
        //            dispatchmasterid = ExistingDispatch.DispatchMasterId;
        //            DispatchCompleteStatus = ExistingDispatch.DispatchCompleteStatus;
        //            DispatchNo = ExistingDispatch.DispatchNo;
        //            //Child Entry
        //            List<DispatchChild> _lstDispatchChild = new List<DispatchChild>();
        //            foreach (DispatchChild dispatchchild in value.DispatchChild)
        //            {
        //                dispatchchild.DispatchMasterId = dispatchmasterid;
        //                dispatchchild.OrderMasterId = value.OrderId;
        //                //dispatchchild.DispatchChildId = dispatchchildid;
        //                dispatchchild.QRScanDateTime = DateTime.Now;
        //                if (dispatchchild.ProductId == 0)
        //                {
        //                    dispatchchild.ProductId = productid;
        //                    dispatchchild.GradeCode = gradecode;

        //                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == dispatchchild.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
        //                    ExistingOpStock.QRDispatchStatus = 1;
        //                    _context.ProductOpStockDetails.Update(ExistingOpStock);
        //                }
        //                else
        //                {
        //                    //var orderCheck = _context.ViewBalanceSaleOrderForScanning.FirstOrDefault(x => x.FitemId == dispatchchild.ProductId && x.OrderMasterID == dispatchchild.OrderMasterId);
        //                    //orderqty = orderCheck.OrderQty + (orderCheck.OrderQty * .05);
        //                    //var checkdispatchqty = _context.DispatchChild.Where(x => x.ProductId == dispatchchild.ProductId && x.OrderMasterId == dispatchchild.OrderMasterId).Sum(x => x.Quantity);
        //                    //checkdispatchqty += dispatchchild.Quantity;
        //                    //if (checkdispatchqty > orderqty)//200(Dispatch qty) > 100 (order qty)
        //                    //{
        //                    //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"The quantity should be less than order qty " + orderqty.ToString() });
        //                    //}
        //                    var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == dispatchchild.ProductId && x.GradeCode == dispatchchild.GradeCode);
        //                    if (CurrStock == null || CurrStock.CurrentStock < dispatchchild.Quantity)
        //                    {
        //                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "The quantity should be less than current stock - " + CurrStock.CurrentStock });
        //                    }
        //                    productcode = CurrStock.Code;
        //                    currstock = (CurrStock.CurrentStock - dispatchchild.Quantity);
        //                }
        //                //dispatchchildid++;
        //                int DispatchedQty = _context.DispatchChild.Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId).Sum(x => x.Quantity);
        //                _context.DispatchChild.Add(dispatchchild);
        //                ExistingDispatch.TotalQty = (DispatchedQty + dispatchchild.Quantity);
        //            }
        //            _context.DispatchMaster.Update(ExistingDispatch);
        //        }
        //        else
        //        {
        //            //Master and Child
        //            var lastDispatch = _context.DispatchMaster.OrderBy(x => x.DispatchMasterId).LastOrDefault();
        //            dispatchmasterid = (lastDispatch == null ? 0 : lastDispatch.DispatchMasterId) + 1;
        //            foreach (DispatchChild dispatchchild in value.DispatchChild)
        //            {
        //                dispatchchild.DispatchMasterId = dispatchmasterid;
        //                dispatchchild.OrderMasterId = value.OrderId;
        //                //dispatchchild.DispatchChildId = dispatchchildid;
        //                //dispatchchild.Quantity = 1;
        //                dispatchchild.QRScanDateTime = DateTime.Now;
        //                if (dispatchchild.ProductId == 0)
        //                {
        //                    dispatchchild.ProductId = productid;
        //                    dispatchchild.GradeCode = gradecode;
        //                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == dispatchchild.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
        //                    ExistingOpStock.QRDispatchStatus = 1;
        //                    _context.ProductOpStockDetails.Update(ExistingOpStock);
        //                }
        //                else
        //                {
        //                    //var orderCheck = _context.ViewBalanceSaleOrderForScanning.FirstOrDefault(x => x.FitemId == dispatchchild.ProductId && x.OrderMasterID == dispatchchild.OrderMasterId);
        //                    //orderqty = orderCheck.OrderQty + (orderCheck.OrderQty * .05);
        //                    //var checkdispatchqty = _context.DispatchChild.Where(x => x.ProductId == dispatchchild.ProductId && x.OrderMasterId == dispatchchild.OrderMasterId).Sum(x => x.Quantity);
        //                    //checkdispatchqty += dispatchchild.Quantity;
        //                    //if (checkdispatchqty > orderqty)//200(Dispatch qty) > 100 (order qty)
        //                    //{
        //                    //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"The quantity should be less than order qty " + orderqty.ToString() });
        //                    //}
        //                    var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == dispatchchild.ProductId && x.GradeCode == dispatchchild.GradeCode);
        //                    if (CurrStock == null || CurrStock.CurrentStock < dispatchchild.Quantity)
        //                    {
        //                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Qty is greater than current stock - " + CurrStock.CurrentStock });
        //                    }
        //                    productcode = CurrStock.Code;
        //                    currstock = (CurrStock.CurrentStock - dispatchchild.Quantity);
        //                }
        //                //dispatchchildid++;
        //            }
        //            value.DispatchMasterId = dispatchmasterid;
        //            value.TotalQty = 1;
        //            value.DispatchSNo = NewDispatchSNo();
        //            value.DispatchNo = NewNo();
        //            value.DispatchCompleteStatus = 0;
        //            value.DispatchDate = DateTime.Now.Date;
        //            value.DispatchCompleteDate = DateTime.Now.Date;
        //            DispatchNo = "";
        //            _context.DispatchMaster.Add(value);
        //        }
        //        _context.SaveChanges();
        //        TotalScnnedQR = _context.DispatchChild.Where(x => x.DispatchMasterId == dispatchmasterid).Sum(x => x.Quantity);
        //        return Ok(new { StatusCode = 200, TotalScannedQR = TotalScnnedQR, DispatchNo, DispatchMasterId = dispatchmasterid, DispatchCompleteStatus = DispatchCompleteStatus, productcode, message = "QRCode Scanned " });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(new { StatusCode = 500, TotalScannedQR = TotalScnnedQR, message = "API failed to get record from server. Try again." });
        //    }
        //}

        //[Route("PostDispatch")]
        //[HttpPost]
        //public IActionResult PostDispatch([FromBody] DispatchMaster value)
        //{
        //    //long dispatchchildid = 0;
        //    int DispatchCompleteStatus = 0;
        //    long dispatchmasterid = 0;
        //    var TotalScnnedQR = 0;
        //    string DispatchNo = "";
        //    long productid = 0;
        //    string gradecode = "";
        //    string productcode = "";
        //    double currstock = 0;
        //    double orderqty = 0;
        //    try
        //    {
        //        if (value.DispatchChild.FirstOrDefault().ProductId == 0)
        //        {
        //            var qrcheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.DispatchChild.FirstOrDefault().QRCode);
        //            if (qrcheck == null)
        //            {
        //                return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Invalid QRCode" });
        //            }
        //            productid = qrcheck.ProductId;
        //            gradecode = qrcheck.GradeCode;
        //            //var orderIds = value.OrderIds.Split(',').Select(id => long.Parse(id.Trim())).ToArray(); // convert string orderids  to long type array orderids

        //            // Check item order
        //            //var orderCheck = _context.ViewSaleOrderDetails.FirstOrDefault(x => x.FitemId == productid && orderIds.Contains(x.OrderMasterID));
        //            //var orderCheck = _context.ViewSaleOrderDetails.FirstOrDefault(x => x.FitemId == productid && x.OrderMasterID == value.OrderId);
        //            //if (orderCheck == null)
        //            //{
        //            //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"No orders found for this product." });
        //            //}
        //            //orderqty = orderCheck.Qty;
        //            productcode = _context.ProductDetails.Where(x => x.FitemId == productid).Select(x => x.Code).FirstOrDefault();
        //            // Check if QRCode already exists
        //            var ExistingQRCode = _context.DispatchChild.FirstOrDefault(x => x.QRCode == value.DispatchChild.FirstOrDefault().QRCode);
        //            if (ExistingQRCode != null)
        //            {
        //                return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QRCode already Scanned." });
        //            }
        //        }

        //        var lastDispatchChild = _context.DispatchChild.OrderBy(x => x.DispatchChildId).LastOrDefault();
        //        //dispatchchildid = (lastDispatchChild == null ? 0 : lastDispatchChild.DispatchChildId) + 1;

        //        //var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.OrderNo == value.OrderNo && x.DispatchCompleteStatus != 2);
        //        //var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.OrderNo == value.OrderNo && x.DispatchCompleteStatus != 2);
        //        var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.DispatchCompleteStatus != 2);
        //        if (ExistingDispatch != null)
        //        {
        //            dispatchmasterid = ExistingDispatch.DispatchMasterId;
        //            DispatchCompleteStatus = ExistingDispatch.DispatchCompleteStatus;
        //            DispatchNo = ExistingDispatch.DispatchNo;
        //            //Child Entry
        //            List<DispatchChild> _lstDispatchChild = new List<DispatchChild>();
        //            foreach (DispatchChild dispatchchild in value.DispatchChild)
        //            {
        //                dispatchchild.DispatchMasterId = dispatchmasterid;
        //                dispatchchild.OrderMasterId = value.OrderId;
        //                //dispatchchild.DispatchChildId = dispatchchildid;
        //                dispatchchild.QRScanDateTime = DateTime.Now;
        //                if (dispatchchild.ProductId == 0)
        //                {
        //                    dispatchchild.ProductId = productid;
        //                    dispatchchild.GradeCode = gradecode;
        //                    //var checkdispatchqty = _context.DispatchChild.Where(x => x.ProductId == productid && x.DispatchMasterId == dispatchmasterid).Sum(x => x.Quantity);
        //                    //if (checkdispatchqty > orderqty)//200(Dispatch qty) > 100 (order qty)
        //                    //{
        //                    //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"The quantity should be less than the current stock" });
        //                    //}
        //                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == dispatchchild.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
        //                    ExistingOpStock.QRDispatchStatus = 1;
        //                    _context.ProductOpStockDetails.Update(ExistingOpStock);
        //                }
        //                else
        //                {
        //                    var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == dispatchchild.ProductId && x.GradeCode == dispatchchild.GradeCode);
        //                    if (CurrStock == null || CurrStock.CurrentStock < dispatchchild.Quantity)
        //                    {
        //                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "The quantity should be greater than the current stock - " + CurrStock.CurrentStock });
        //                    }
        //                    productcode = CurrStock.Code;
        //                    currstock = (CurrStock.CurrentStock - dispatchchild.Quantity);
        //                }
        //                //dispatchchildid++;

        //                _context.DispatchChild.Add(dispatchchild);
        //                ExistingDispatch.TotalQty += dispatchchild.Quantity;
        //            }
        //            _context.DispatchMaster.Update(ExistingDispatch);
        //        }
        //        else
        //        {
        //            //Master and Child
        //            var lastDispatch = _context.DispatchMaster.OrderBy(x => x.DispatchMasterId).LastOrDefault();
        //            dispatchmasterid = (lastDispatch == null ? 0 : lastDispatch.DispatchMasterId) + 1;
        //            foreach (DispatchChild dispatchchild in value.DispatchChild)
        //            {
        //                dispatchchild.DispatchMasterId = dispatchmasterid;
        //                dispatchchild.OrderMasterId = value.OrderId;
        //                //dispatchchild.DispatchChildId = dispatchchildid;
        //                //dispatchchild.Quantity = 1;
        //                dispatchchild.QRScanDateTime = DateTime.Now;
        //                if (dispatchchild.ProductId == 0)
        //                {
        //                    dispatchchild.ProductId = productid;
        //                    dispatchchild.GradeCode = gradecode;
        //                    //var checkdispatchqty = _context.DispatchChild.Where(x => x.ProductId == productid && x.DispatchMasterId == dispatchmasterid).Sum(x => x.Quantity);
        //                    //if (checkdispatchqty > orderqty)//200(Dispatch qty) > 100 (order qty)
        //                    //{
        //                    //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"The quantity should be less than the current stock" });
        //                    //}
        //                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == dispatchchild.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
        //                    ExistingOpStock.QRDispatchStatus = 1;
        //                    _context.ProductOpStockDetails.Update(ExistingOpStock);
        //                }
        //                else
        //                {
        //                    var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == dispatchchild.ProductId && x.GradeCode == dispatchchild.GradeCode);
        //                    if (CurrStock == null || CurrStock.CurrentStock < dispatchchild.Quantity)
        //                    {
        //                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Qty is greater than current stock - " + CurrStock.CurrentStock });
        //                    }
        //                    productcode = CurrStock.Code;
        //                    currstock = (CurrStock.CurrentStock - dispatchchild.Quantity);
        //                }
        //                //dispatchchildid++;
        //            }
        //            value.DispatchMasterId = dispatchmasterid;
        //            value.TotalQty = 1;
        //            value.DispatchSNo = NewDispatchSNo();
        //            value.DispatchNo = NewNo();
        //            value.DispatchCompleteStatus = 0;
        //            value.DispatchDate = DateTime.Now.Date;
        //            value.DispatchCompleteDate = DateTime.Now.Date;
        //            DispatchNo = "";
        //            _context.DispatchMaster.Add(value);
        //        }
        //        _context.SaveChanges();
        //        TotalScnnedQR = _context.DispatchChild.Where(x => x.DispatchMasterId == dispatchmasterid).Sum(x => x.Quantity);
        //        return Ok(new { StatusCode = 200, TotalScannedQR = TotalScnnedQR, DispatchNo, DispatchMasterId = dispatchmasterid, DispatchCompleteStatus = DispatchCompleteStatus, productcode, message = "QRCode Scanned " });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(new { StatusCode = 500, TotalScannedQR = TotalScnnedQR, message = "API failed to get record from server. Try again." });
        //        //return StatusCode(500, new
        //        //{
        //        //    message = "An internal server error occurred.",
        //        //    details = ex.Message // Be cautious with exposing sensitive information
        //        //});
        //        //return BadRequest();
        //        //return Ok(ex.InnerException);
        //    }
        //}

        [Route("PostCompleteDispatch2")]
        [HttpPost]
        public IActionResult PostCompleteDispatch2([FromBody] DispatchMaster value)
        {
            try
            {
                //var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.OrderNo == value.OrderNo && x.DispatchCompleteStatus == 1);
                var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.DispatchCompleteStatus == 1);

                if (ExistingDispatch != null)
                {
                    //var TotalScnnedQR = _context.DispatchChild.Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId).Sum(x => x.Quantity);
                    //ExistingDispatch.VehicleNo = value.VehicleNo;
                    //ExistingDispatch.Driver = value.Driver;
                    //ExistingDispatch.ContactNo = value.ContactNo;
                    //ExistingDispatch.TotalQty = TotalScnnedQR;
                    ExistingDispatch.DispatchCompleteStatus = 2;
                    _context.DispatchMaster.Update(ExistingDispatch);
                }
                _context.SaveChanges();
                return Ok(new { StatusCode = 200 });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("DispatchList")]
        public IActionResult DispatchList([FromBody] DispatchSearch _osearch)
        {
            try
            {
                IQueryable<ViewDispatchMasterList> query = _context.ViewDispatchMasterList;

                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                if (!string.IsNullOrEmpty(_osearch.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_osearch.OrderNo));

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.DispatchDate >= (_osearch.DateFrom) && x.DispatchDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.DispatchDate == (_osearch.DateFrom));

                if (_osearch.DispatchStatusId != 3)
                    query = query.Where(x => x.DispatchCompleteStatus == _osearch.DispatchStatusId);

                query = query.OrderByDescending(x => x.DispatchMasterId).ThenBy(x => x.DispatchDate);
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
        [Route("ReturnedSheetsData/{sheetsreturnid}")]
        public IActionResult ReturnedSheetsData(long sheetsreturnid)
        {
            try
            {
                return Ok((_context.ViewSheetsReturnProductList.Where(x => x.SheetsReturnId == sheetsreturnid)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteDispatchedProduct/{dispatchmasterid}/{fitemid}/{quantity}/{userid}")]
        public IActionResult DeleteDispatchedProduct(long dispatchmasterid, long fitemid, int quantity,int userid, string gradecode)
        {
            try
            {
                var TotalQty = 0;
                var existingdispatchedproduct = _context.DispatchChild.Where(x => x.DispatchMasterId == dispatchmasterid && x.ProductId == fitemid && x.GradeCode == gradecode).ToList();
                if (existingdispatchedproduct.Count > 0)
                {
                    foreach (var onerecoed in existingdispatchedproduct)
                    {
                        if (onerecoed.QRCode != "-")
                        {
                            var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == onerecoed.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                            // Capture old status
                            int oldStatus = ExistingOpStock.QRDispatchStatus;

                            ExistingOpStock.QRDispatchStatus = 0;
                            _context.ProductOpStockDetails.Update(ExistingOpStock);
                            // Log the change
                            var log = new QRDispatchStatusLog
                            {
                                SourceFrom = "DeleteDispatchedProductInReturn",
                                QRCode = ExistingOpStock.QRCode,
                                OldQRDispatchStatus = oldStatus,
                                NewQRDispatchStatus = 0,
                                UserId = userid,
                                EntryDateTime = DateTime.Now
                            };
                            _context.QRDispatchStatusLog.Add(log);

                            _context.SaveChanges();
                        }
                    }
                    _context.DispatchChild.RemoveRange(existingdispatchedproduct);
                    _context.SaveChanges();

                    var existingrecord = _context.DispatchMaster.FirstOrDefault(x => x.DispatchMasterId == dispatchmasterid);
                    TotalQty = existingrecord.TotalQty;
                    existingrecord.TotalQty = (TotalQty - quantity);
                    _context.DispatchMaster.Update(existingrecord);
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

        //[HttpDelete]
        //[Route("DeleteQR/{qrcode}")]
        //public IActionResult DeleteQR(string qrcode)
        //{
        //    try
        //    {
        //        var existingqrcode = _context.DispatchChild.FirstOrDefault(x => x.QRCode == qrcode);
        //        if (existingqrcode != null)
        //        {
        //            _context.DispatchChild.Remove(existingqrcode);
        //            _context.SaveChanges();
        //            return Ok("QR Code Deleted");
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

        //[HttpGet]
        //[Route("GetGradeList")]
        //public IActionResult GetGradeList()
        //{
        //    try
        //    {
        //        object productcode = _context.ProductDetails.Where(x => x.MasterBelongTo == 2)
        //            .OrderBy(c => c.Code)
        //            .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
        //        return Ok(productcode);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetDispatchMasterDetails/{buyerid}/{orderid}")]
        public IActionResult GetDispatchMasterDetails(long buyerid, long orderid)
        {
            try
            {
                //var DispatchMasterDetails = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == buyerid && x.OrderId == orderid && x.DispatchCompleteStatus != 2);
                var DispatchMasterDetails = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == buyerid && x.DispatchCompleteStatus != 2);
                //var DispatchMasterDetails = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == buyerid && orderno.Contains(x.OrderNo) && x.DispatchCompleteStatus != 2);
                if (DispatchMasterDetails != null)
                {
                    return Ok(new { StatusCode = 200, DispatchMasterDetails = DispatchMasterDetails });
                }
                else
                {
                    return Ok(new { StatusCode = 404, Message = "Dispatch master not found." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = ex.Message });
            }
        }


        // [HttpGet]
        //[Route("GetDispatchMasterDetails/{buyerid}/orderids/{orderids}")]
        //public IActionResult GetDispatchMasterDetails(long buyerid, string orderids)
        //{
        //    try
        //    {
        //        // Convert the comma-separated string of order IDs into an array
        //        //var orderIdArray = orderids.Split(',').Select(long.Parse).ToArray();

        //        // Fetch dispatch master details based on buyer ID and order IDs
        //        var dispatchMasterDetails = _context.DispatchMaster
        //            .Where(x => x.BuyerId == buyerid && orderids.Contains(x.OrderNo) && x.DispatchCompleteStatus != 2)
        //            .ToList();

        //        if (dispatchMasterDetails.Any())
        //        {
        //            return Ok(new { StatusCode = 200, DispatchMasterDetails = dispatchMasterDetails });
        //        }
        //        else
        //        {
        //            return Ok(new { StatusCode = 404, Message = "Dispatch master not found." });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { StatusCode = 500, Message = ex.Message });
        //    }
        //}
        [HttpPost]
        [Route("DispatchReportArticleWise")]
        public IActionResult DispatchReportArticleWise([FromBody] DispatchSearch _osearch)
        {
            try
            {
                IQueryable<ViewDispatchProductList> query = _context.ViewDispatchProductList;

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.FitemId == _osearch.ProductId);

                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                if (_osearch.BrandId > 0)
                    query = query.Where(x => x.BrandId == _osearch.BrandId);

                if (_osearch.FinishId > 0)
                    query = query.Where(x => x.FinishId == _osearch.FinishId);

                if (_osearch.CategoryId > 0)
                    query = query.Where(x => x.MasterBelongTo == _osearch.CategoryId);

                if (_osearch.SubCategoryId > 0)
                    query = query.Where(x => x.BelongTo == _osearch.SubCategoryId);

                if (!string.IsNullOrEmpty(_osearch.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_osearch.OrderNo));

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.DispatchDate >= (_osearch.DateFrom) && x.DispatchDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.DispatchDate == (_osearch.DateFrom));

                if (_osearch.DispatchStatusId != 3)
                    query = query.Where(x => x.DispatchCompleteStatus == _osearch.DispatchStatusId);

                if (_osearch.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _osearch.ThicknessId);

                if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
                    query = query.Where(x => x.ItemCode == _osearch.MasterCode);

                if (!string.IsNullOrEmpty(_osearch.MasterFinish) && _osearch.MasterFinish != "-- Select --")
                    query = query.Where(x => x.MasterFinish == _osearch.MasterFinish);
                //if (_osearch.ItemCodeId > 0)
                //    query = query.Where(x => x.FitemId == _osearch.ItemCodeId);

                //if (_osearch.MasterFinishId > 0)
                //    query = query.Where(x => x.FinishId == _osearch.MasterFinishId);

                query = query.OrderByDescending(x => x.DispatchMasterId).ThenBy(x => x.DispatchDate);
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
        [Route("GetOrderNoList/{buyerid}")]
        public IActionResult GetOrderNoList(long buyerid)
        {
            try
            {
                if (buyerid > 0)
                {
                    var closedorder = _context.OrderSheetClose.Select(x => x.OrderMasterID).ToList();
                    var ordernolist = _context.ViewBalanceOrderWithScanQty.Where(x => x.BuyerId == buyerid && !closedorder.Contains(x.OrderMasterID) && x.IsApproved == 1)
                                                              .OrderBy(x => x.OrderMasterID)
                                                              .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo })
                                                              .Distinct();
                    return Ok(ordernolist);
                }
                else
                {
                    var ordernolist = _context.ViewBalanceOrderWithScanQty
                                                              .OrderBy(x => x.OrderMasterID)
                                                              .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo })
                                                              .Distinct();
                    return Ok(ordernolist);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetOrderDetails/{orderid}")]
        public IActionResult GetOrderDetails(long orderid)
        {
            try
            {
                //var orderrecord = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == orderid).ToList();
                var orderrecord = _context.ViewBalanceOrderWithScanQty.Where(x => x.OrderMasterID == orderid).ToList();
                return Ok(orderrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("FillProduct")]
        //public IActionResult FillProduct(long[] orderids)
        //{
        //    try
        //    {
        //        var productcode = _context.ViewSaleOrderDetails.Where( x=> orderids.Contains(x.OrderMasterID) && x.DispatchWithQR == 1)
        //            .OrderBy(c => c.Code)
        //            .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
        //        return Ok(productcode);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("FillProduct/{orderid}")]
        public IActionResult FillProduct(long orderid)
        {
            try
            {
                var productcode = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == orderid && x.DispatchWithQR == 1)
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(productcode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteDispatch/{id}")]
        public IActionResult DeleteDispatch(long id)
        {
            try
            {
                var existingDispatch = _context.DispatchMaster
                       .Where(x => x.DispatchMasterId == id && x.DispatchCompleteStatus != 2)
                       .Include(x => x.DispatchChild)
                       .SingleOrDefault();
                if (existingDispatch != null)
                {
                    _context.DispatchMaster.Remove(existingDispatch);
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
        [Route("GetDispatchData/{buyerid}/{orderid}")]
        public IActionResult GetDispatchData(long buyerid, long orderid)
        {
            try
            {
                int DispatchFoundStatus = 3;
                long DispatchMasterId = 0;
                long TotalQty = 0;
                var checkExistingDispatch = _context.ViewDispatchChild.Where(x => x.BuyerId == buyerid && x.OrderMasterId == orderid && x.DispatchCompleteStatus != 2).ToList();

                if (checkExistingDispatch.Count > 0)
                {
                    DispatchMasterId = checkExistingDispatch.FirstOrDefault().DispatchMasterId;
                    TotalQty = checkExistingDispatch.Sum(x => x.Quantity);
                    DispatchFoundStatus = 1;
                    return Ok(new { DispatchFoundStatus, DispatchMasterId, TotalQty });
                }
                var existingbuyerdispatch = _context.DispatchMaster.Where(x => x.BuyerId == buyerid && x.DispatchCompleteStatus != 2).ToList();
                if (existingbuyerdispatch.Count > 0)
                {
                    DispatchFoundStatus = 2;
                    var dispatchno = _context.DispatchMaster.Where(x => x.BuyerId == buyerid && x.DispatchCompleteStatus != 2).Select(x => new { Id = x.DispatchMasterId, Value = x.DispatchNo }).ToList();
                    return Ok(new { DispatchFoundStatus, dispatchno });
                }
                return Ok(new { DispatchFoundStatus });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("ReturnArticleWiseList")]
        public IActionResult ReturnArticleWiseList([FromBody] SheetsReturnSearch _osearch)
        {
            try
            {
                IQueryable<ViewSheetsReturnArticleWise> query = _context.ViewSheetsReturnArticleWise;

                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);
                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);

                if (!string.IsNullOrEmpty(_osearch.SheetsReturnNo))
                    query = query.Where(x => x.SheetsReturnNo.Contains(_osearch.SheetsReturnNo));
                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.SheetsReturnDate >= (_osearch.DateFrom) && x.SheetsReturnDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.SheetsReturnDate == (_osearch.DateFrom));

                query = query.OrderByDescending(x => x.SheetsReturnId);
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
    }
}
