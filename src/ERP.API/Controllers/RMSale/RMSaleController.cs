using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class RMSaleController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public RMSaleController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] RMSaleMaster value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                RMSaleMaster _oRMSaleMaster = new RMSaleMaster();
                long RMSaleMasterid = 0;
                var lastRMSale = _context.RMSaleMaster.OrderBy(x => x.RMSaleMasterId).LastOrDefault();
                RMSaleMasterid = (lastRMSale == null ? 0 : lastRMSale.RMSaleMasterId) + 1;

                long RMSaleChildid = 0;
                var lastRMSaleChild = _context.RMSaleChild.OrderBy(x => x.RMSaleChildId).LastOrDefault();
                RMSaleChildid = (lastRMSaleChild == null ? 0 : lastRMSaleChild.RMSaleChildId) + 1;

                foreach (RMSaleChild child in value.RMSaleChild)
                {
                    child.RMSaleChildId = RMSaleChildid;
                    child.RMSaleMasterId = RMSaleMasterid;
                    RMSaleChildid++;
                }
                value.RMSaleMasterId = RMSaleMasterid;
                value.RMSaleSNo = NewRMSaleSerialNo();
                _context.RMSaleMaster.Add(value);
                _context.SaveChanges();

                aPIPostResponse.DocType = "RM Sale";
                aPIPostResponse.DocId = RMSaleMasterid;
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

        [HttpPost]
        [Route("RMSaleList")]
        public IActionResult RMSaleList([FromBody] RMSaleSearch _search)
        {
            try
            {
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                IQueryable<ViewRMSale> query = _context.ViewRMSale;
                if (_search.RMCategory_ID > 0)
                    query = query.Where(x => x.CategoryID == _search.RMCategory_ID);
                if (_search.UnitId > 0)
                    query = query.Where(x => x.UnitId == _search.UnitId);
                if (_search.RMSubCategory_ID > 0)
                    query = query.Where(x => x.SubCategoryID == _search.RMSubCategory_ID);
                if (_search.RItem_ID > 0)
                    query = query.Where(x => x.RItemId == _search.RItem_ID);

                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchId == _search.BranchID);

                if (_search.BuyerID > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerID);
                if (_search.RackId > 0)
                    query = query.Where(x => x.RackId == _search.RackId);
                if (_search.BranchID > 0)
                    query = query.Where(x => x.BranchId == _search.BranchID);
                if (_search.SupplierId > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierId);
                if (!string.IsNullOrEmpty(_search.LotNo))
                    query = query.Where(x => x.LotNo.Contains(_search.LotNo));

                if (!string.IsNullOrEmpty(_search.RawMaterial))
                    query = query.Where(x => x.Full_Name.Contains(_search.RawMaterial) || x.Code.Contains(_search.RawMaterial));

                if (_search.ChkRMSaleDateFromInt == 1 && _search.ChkRMSaleDateToInt == 1)
                    query = query.Where(x => x.RMSaleDate >= (_search.RMSaleDateFrom) && x.RMSaleDate <= _search.RMSaleDateFrom);
                if (_search.ChkRMSaleDateFromInt == 1 && _search.ChkRMSaleDateToInt == 0)
                    query = query.Where(x => x.RMSaleDate == (_search.RMSaleDateFrom));

                query = query.OrderByDescending(x => x.RMSaleMasterId).ThenBy(x => x.RMSaleSNo);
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

        [HttpGet]
        [Route("CheckRMSaleNo")]
        public IActionResult CheckRMSaleNo(string rmsaleno)
        {
            try
            {
                RMSaleMaster _oRMSaleMaster = _context.RMSaleMaster.Where(x => x.RMSaleNo == rmsaleno).FirstOrDefault<RMSaleMaster>();
                if (_oRMSaleMaster != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewRMSaleNO")]
        public IActionResult GetNewRMSaleNO()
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
                var FirstRecord = _context.RMSaleMaster.OrderBy(x => x.RMSaleMasterId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "RMSale").FirstOrDefault();
                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.RMSaleMaster.Where(x => x.SessionYear == session).OrderBy(x => x.RMSaleSNo).LastOrDefault();
                    Serial = (LastRecord == null ? 0 : LastRecord.RMSaleSNo) + 1;
                }
                String DisplayString = "RMS" + "/" + sort_session + "/";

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

        private long NewRMSaleSerialNo()
        {

            string session = API.Helper.Create_Session();
            long SerialNo = 0;
            var FirstRecord = _context.RMSaleMaster.OrderBy(x => x.RMSaleMasterId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "RMSale").FirstOrDefault();
                SerialNo = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.RMSaleMaster.Where(x => x.SessionYear == session).OrderBy(x => x.RMSaleSNo).LastOrDefault();
                SerialNo = (LastRecord == null ? 0 : LastRecord.RMSaleSNo) + 1;
            }
            return SerialNo;
        }

        [HttpDelete]
        [Route("DeleteRMSale/{id}")]
        public IActionResult DeleteRMSale(long id)
        {
            try
            {
                
                var existing = _context.RMSaleMaster
                    .Where(x => x.RMSaleMasterId == id)
                    .Include(x => x.RMSaleChild)
                    .ToList();

                if (existing != null && existing.Count > 0)
                {
                    var master = existing.FirstOrDefault();

                    DelLog_RMSaleMaster logMaster = new DelLog_RMSaleMaster
                    {
                        RMSaleMasterId = master.RMSaleMasterId,
                        BranchId = master.BranchId,
                        BuyerId = master.BuyerId,
                        RMSaleNo = master.RMSaleNo,
                        RMSaleSNo = master.RMSaleSNo,
                        RMSaleDate = master.RMSaleDate,
                        NetAmount = master.NetAmount,
                        TotalIGST = master.TotalIGST,
                        TotalCGST = master.TotalCGST,
                        TotalSGST = master.TotalSGST,
                        TotalQty = master.TotalQty,
                        TotalAmountAfterTax = master.TotalAmountAfterTax,
                        Amtwords = master.Amtwords,
                        SessionYear = master.SessionYear,
                        EntryDate = master.EntryDate,
                        UserId = master.UserId,
                        DelUserId = master.UserId,   
                        DelDate = DateTime.Now
                    };

                   
                    List<DelLog_RMSaleChild> logChildren = new List<DelLog_RMSaleChild>();
                    foreach (var child in master.RMSaleChild)
                    {
                        logChildren.Add(new DelLog_RMSaleChild
                        {
                            RMSaleChildId = child.RMSaleChildId,
                            RMSaleMasterId = child.RMSaleMasterId,
                            RItemId = child.RItemId,
                            SupplierId = child.SupplierId,
                            RackId = child.RackId,
                            LotNo = child.LotNo,
                            HSNCode = child.HSNCode,
                            RMSaleQty = child.RMSaleQty,
                            Rate = child.Rate,
                            Amount = child.Amount,
                            IGSTAmt = child.IGSTAmt,
                            SGSTAmt = child.SGSTAmt,
                            CGSTAmt = child.CGSTAmt,
                            AmountAfterTax = child.AmountAfterTax,
                            Tax = child.Tax,
                            DelUserId = master.UserId,
                            DelDate = DateTime.Now
                        });
                    }

                   
                    _context.DelLog_RMSaleMaster.Add(logMaster);
                    _context.DelLog_RMSaleChild.AddRange(logChildren);

                    _context.RMSaleMaster.RemoveRange(existing);

                    _context.SaveChanges();

                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Record not found.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }


    }
}
