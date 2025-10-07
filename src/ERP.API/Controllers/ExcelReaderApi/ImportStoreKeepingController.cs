using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace ERP.API
{
    [Route("api/[controller]")]
    public class ImportStoreKeepingController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportStoreKeepingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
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
        [Route("PostStoreKeepingExcel")]
        public IActionResult PostStoreKeepingExcel([FromBody] List<StoreKeepingExcelModel> _lstStoreKeepingExcel)
        {
            StringBuilder ExcelWarningMsg = new StringBuilder();
            APIPostResponse _OAPIPostResponse = new APIPostResponse();

            List<ExcelWarningClass> _lstExcelWarningClass = new List<ExcelWarningClass>();
            ExcelWarningClass _oExcelWarningClass = new ExcelWarningClass();

            try
            {
                int row = 0;
                bool IsAllValid = true;             


                if (_lstStoreKeepingExcel == null || _lstStoreKeepingExcel.Count() <= 0)
                {
                    _oExcelWarningClass = new ExcelWarningClass
                    {
                        Message = "No record in excel to upload. Please check file"
                    };
                    _lstExcelWarningClass.Add(_oExcelWarningClass);

                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Store Keeping";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                StoreKeepingMaster _oStoreKeepingMaster = new StoreKeepingMaster();
                _oStoreKeepingMaster.StoreKeepingDate = DateTime.Now;
                StoreKeepingMaster _StoreKeepingMaster = NewStoreKeepingNO(_oStoreKeepingMaster);
                _StoreKeepingMaster.EntryDate = DateTime.Now.Date;
                _StoreKeepingMaster.StoreKeepingBY = "ERP Excel";
                _StoreKeepingMaster.UserID = _lstStoreKeepingExcel.FirstOrDefault().UserID;
                _StoreKeepingMaster.GRNID = 0;
                _StoreKeepingMaster.Remark = "ERP";
                _StoreKeepingMaster.ReadForReserve = 0;
                List<StoreKeepingChild> _lstStoreKeepingChild = new List<StoreKeepingChild>();
                long StoreKeepingChildId = GetNewStoreKeepingChildId();
                StoreKeepingChild _oStoreKeepingChild;
                foreach (var StoreKeeping in _lstStoreKeepingExcel)
                {

                    _oStoreKeepingChild = new StoreKeepingChild();
                    _oStoreKeepingChild.StoreKeepingID = _StoreKeepingMaster.StoreKeepingID;
                    row++;

                    var ritem = _context.RitemMaster.FirstOrDefault(x => x.Code == StoreKeeping.RMCode);
                    if (ritem == null)
                    {
                        _oExcelWarningClass = new ExcelWarningClass
                        {
                            Message = $"Row {row}: Raw Material {StoreKeeping.RMCode} does not exist."
                        };
                        _lstExcelWarningClass.Add(_oExcelWarningClass);

                        IsAllValid = false;
                    }
                    else
                    {
                        _oStoreKeepingChild.RitemID = ritem.RitemId;
                        _oStoreKeepingChild.RMCategoryId = ritem.MasterBelongTo;
                    }

                    var supplier = _context.SupplierDetails.FirstOrDefault(x => x.SupplierName == StoreKeeping.SupplierName);
                    if (supplier == null)
                    {
                        _oExcelWarningClass = new ExcelWarningClass
                        {
                            Message = $"Row {row}: Supplier {StoreKeeping.SupplierName} does not exist."
                        };
                        _lstExcelWarningClass.Add(_oExcelWarningClass);

                        IsAllValid = false;
                    }
                    else
                    {
                        _oStoreKeepingChild.SupplierID = supplier.SupplierId;
                    }

                    //var store = _context.StoreMasterDetails.FirstOrDefault(x => x.StoreName == opstockdetails.Store);
                    //if (store == null)
                    //{
                    //    ExcelWarningMsg.AppendLine($"Row {row}: Store {opstockdetails.Store} does not exist.");
                    //    IsAllValid = false;
                    //}
                    dynamic rack;
                    if (!string.IsNullOrEmpty(StoreKeeping.Rack))
                    {
                         rack = _context.RackMaster.FirstOrDefault(x => x.RackNo == StoreKeeping.Rack);
                        if (rack == null)
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row}: Rack No. {StoreKeeping.Rack} does not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }
                        else
                        {
                            _oStoreKeepingChild.RackID = rack.RackId;
                        }
                    }
                    else
                    {
                        _oStoreKeepingChild.RackID = 1001;
                    }

                    _oStoreKeepingChild.StoreKeepingChildID = StoreKeepingChildId;
                    _oStoreKeepingChild.StoreKeepingQty = StoreKeeping.StoreKeepingQty;
                    _oStoreKeepingChild.LotNo = StoreKeeping.LotNo;
                    _oStoreKeepingChild.Rate = StoreKeeping.Rate;
                    _oStoreKeepingChild.GRNChildID =0;
                    _oStoreKeepingChild.Side = 0;
                    _oStoreKeepingChild.SerialNo = 0;
                    _oStoreKeepingChild.SNo = 0;
                    _lstStoreKeepingChild.Add(_oStoreKeepingChild);
                    StoreKeepingChildId++;
                }
                _StoreKeepingMaster.StoreKeepingChild = _lstStoreKeepingChild;
                if (IsAllValid)
                {
                    _context.StoreKeepingMaster.Add(_StoreKeepingMaster);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Store Keeping";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                    return Ok(_OAPIPostResponse);
                }
                else
                {
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                    return Ok(_OAPIPostResponse);
                }
            }
            catch (Exception ex)
            {
                _oExcelWarningClass = new ExcelWarningClass
                {
                    Message = $"Validation Fail."
                };
                _lstExcelWarningClass.Add(_oExcelWarningClass);
                _OAPIPostResponse.Message = ex.Message;
                _OAPIPostResponse.Status = 400;
                _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                return BadRequest(_OAPIPostResponse);
            }
        }
        private long GetNewStoreKeepingChildId()
        {
            var StoreKeepingChild = _context.StoreKeepingChild.OrderByDescending(x => x.GRNChildID).FirstOrDefault();
            return (StoreKeepingChild?.GRNChildID ?? 0) + 1;
        }
    }
}
