using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public InvoiceController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PendingInvoiceDispatchList")]
        public IActionResult PendingInvoiceDispatchList([FromBody] InvoiceSearch _osearch)
        {
            try
            {
                IQueryable<INV_ViewDispatchMasterList> query = _context.INV_ViewDispatchMasterList;

                if (_osearch.BuyerID > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerID);

                if (!string.IsNullOrEmpty(_osearch.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_osearch.OrderNo));

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.DispatchDate >= (_osearch.DateFrom) && x.DispatchDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.DispatchDate == (_osearch.DateFrom));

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

        private long NewDomesticSerial()
        {
            string session = API.Helper.Create_Session();
            long InvoiceSerial = 0;
            var lastInvoice = _context.INV_DomesticInvoiceMaster.Where(x => x.SessionYear == session).OrderBy(x => x.DomesticInvoiceSNo).LastOrDefault();
            InvoiceSerial = (lastInvoice == null ? 0 : lastInvoice.DomesticInvoiceSNo) + 1;
            while (_context.INV_DomesticInvoiceMaster.Any(x => x.SessionYear == session && x.UserInvoiceNo == InvoiceSerial))
            {
                InvoiceSerial++;
            }
            return InvoiceSerial;
        }

        [HttpGet]
        [Route("GetNewDomesticSerial")]
        public IActionResult GetNewDomesticSerial()
        {
            try
            {
                long Serial = NewDomesticSerial();
                return Ok(Serial);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewDomesticNo")]
        public IActionResult GetNewDomesticNo()
        {
            try
            {
                string DisplayString = NewDomesticNo();
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private string NewDomesticNo()
        {
            string session = API.Helper.Create_Session();
            string sort_session = API.Helper.Create_Sort_Session();
            long InvoiceSerial = 0;

            var FirstRecord = _context.INV_DomesticInvoiceMaster.OrderBy(x => x.DomesticInvoiceID).FirstOrDefault();
            var InvoiceSetting = _context.InvoiceSettingDetails.OrderBy(x => x.InvoiceSettingID).FirstOrDefault();
            int NoOfDigits = 3;
            if (FirstRecord == null)
            {
                InvoiceSerial = 1;
            }
            else
            {
                var LastRecord = _context.INV_DomesticInvoiceMaster.Where(x => x.SessionYear == session).OrderBy(x => x.DomesticInvoiceSNo).LastOrDefault();
                InvoiceSerial = (LastRecord == null ? 0 : LastRecord.DomesticInvoiceSNo) + 1;
                while (_context.INV_DomesticInvoiceMaster.Any(x => x.SessionYear == session && x.UserInvoiceNo == InvoiceSerial))
                {
                    InvoiceSerial++;
                }
            }

            String DisplayString = InvoiceSetting.InvoicePrefix + "/" + sort_session + "/";
            //String DisplayString = "DOM/" + sort_session + "/";

            switch (NoOfDigits)
            {
                case 3:
                    DisplayString += string.Format("{0:000}", InvoiceSerial);
                    break;
                case 4:
                    DisplayString += string.Format("{0:0000}", InvoiceSerial);
                    break;
                case 5:
                    DisplayString += string.Format("{0:00000}", InvoiceSerial);
                    break;
                default:
                    break;
            }
            return DisplayString;
        }

        [HttpPost]
        [Route("DomesticPost")]
        public IActionResult DomesticPost([FromBody] INV_DomesticInvoiceMaster value)
        {
            try
            {
                APIPostResponse _oaPIPostResponse = new APIPostResponse();
                long DINVID = 0;
                long DINVCID = 0;
                long DINVDID = 0;
                long id = 0;
                INV_DomesticInvoiceMaster _odomesticInvoicedetais = _context.INV_DomesticInvoiceMaster.Where(x => x.DomesticInvoiceNo == value.DomesticInvoiceNo).OrderBy(x => x.DomesticInvoiceNo).LastOrDefault();
                if (_odomesticInvoicedetais == null)
                {

                    var lastDInovice = _context.INV_DomesticInvoiceMaster.OrderBy(x => x.DomesticInvoiceID).LastOrDefault();
                    DINVID = (lastDInovice == null ? 0 : lastDInovice.DomesticInvoiceID) + 1;

                    var lastchildid = _context.INV_DomesticInvoiceChild.OrderBy(x => x.DomesticInvoiceChildID).LastOrDefault();
                    DINVCID = (lastchildid == null ? 0 : lastchildid.DomesticInvoiceChildID) + 1;
                    foreach (INV_DomesticInvoiceChild child in value.INV_DomesticInvoiceChild)
                    {
                        child.DomesticInvoiceChildID = DINVCID;
                        child.DomesticInvoiceID = DINVID;
                        DINVCID++;
                    }
                    var lastdispatchchildid = _context.INV_DispatchInvoice.OrderBy(x => x.DispatchInvoiceID).LastOrDefault();
                    DINVDID = (lastdispatchchildid == null ? 0 : lastdispatchchildid.DispatchInvoiceID) + 1;
                    foreach (INV_DispatchInvoice child in value.INV_DispatchInvoice)
                    {
                        child.DispatchInvoiceID = DINVDID;
                        child.DomesticInvoiceID = DINVID;
                        DINVDID++;
                    }
                    value.DomesticInvoiceID = DINVID;
                    value.DomesticInvoiceSNo = NewDomesticSerial();
                    //value.DomesticInvoiceNo = NewDomesticNo();
                    _context.INV_DomesticInvoiceMaster.Add(value);
                    _context.SaveChanges();
                    //_context.Database.ExecuteSqlRaw("EXEC SP_UpdateMultiplePackingInDomesticInvoive " + value.DomesticInvoiceID + " ");
                    _oaPIPostResponse.DocType = "Domestic Invoice";
                    _oaPIPostResponse.DocId = DINVID;
                    _oaPIPostResponse.DocDate = value.DomesticInvoiceDate;
                    _oaPIPostResponse.Status = 200;
                    _oaPIPostResponse.Message = "Record Save";
                    return Ok(_oaPIPostResponse);
                }
                else
                {
                    _oaPIPostResponse.DocType = "Domestic Invoice";
                    _oaPIPostResponse.DocId = DINVID;
                    _oaPIPostResponse.DocDate = value.DomesticInvoiceDate;
                    _oaPIPostResponse.Status = 400;
                    _oaPIPostResponse.Message = "This InvoiceNo Is Already Exists";
                    return Ok(_oaPIPostResponse);
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("DomesticPut")]
        public IActionResult DomesticPut([FromBody] INV_DomesticInvoiceMaster value)
        {
            try
            {
                APIPostResponse _oaPIPostResponse = new APIPostResponse();
                long DINVCID = 0;
                long DINVDID = 0;

                // Fetch the existing invoice with both child collections included
                var existingInvoice = _context.INV_DomesticInvoiceMaster
                    .Where(x => x.DomesticInvoiceID == value.DomesticInvoiceID)
                    .Include(x => x.INV_DomesticInvoiceChild)
                    .Include(x => x.INV_DispatchInvoice) // Added this to ensure INV_DispatchInvoice is loaded
                    .SingleOrDefault();

                if (existingInvoice == null)
                {
                    return NotFound("Invoice not found"); // Early return if no invoice exists
                }

                // Update parent entity
                _context.Entry(existingInvoice).CurrentValues.SetValues(value);

                // Delete existing children (INV_DomesticInvoiceChild)
                foreach (var ExistingChild in existingInvoice.INV_DomesticInvoiceChild.ToList())
                {
                    _context.INV_DomesticInvoiceChild.Remove(ExistingChild);
                }

                // Get the last child ID and increment for new children
                var lastChildId = _context.INV_DomesticInvoiceChild
                    .OrderBy(x => x.DomesticInvoiceChildID)
                    .LastOrDefault();
                DINVCID = (lastChildId == null ? 0 : lastChildId.DomesticInvoiceChildID) + 1;

                // Insert new children (INV_DomesticInvoiceChild)
                foreach (var child in value.INV_DomesticInvoiceChild)
                {
                    var newChild = new INV_DomesticInvoiceChild
                    {
                        DomesticInvoiceChildID = DINVCID,
                        DomesticInvoiceID = child.DomesticInvoiceID,
                        FitemId = child.FitemId,
                        Qty = child.Qty,
                        Rate = child.Rate,
                        Amount = child.Amount,
                        SNo = child.SNo,
                        PartyCode = child.PartyCode,
                        Code = child.Code,
                        Color = child.Color,
                        Description = child.Description,
                        ProductSizeId = child.ProductSizeId,
                        ProductSize = child.ProductSize,
                        Unit = child.Unit,
                        HSNId = child.HSNId,
                        HSNCode = child.HSNCode,
                        TaxId = child.TaxId,
                        TaxPer = child.TaxPer,
                        Tax = child.Tax,
                        IGSTPer = child.IGSTPer,
                        IGSTAmt = child.IGSTAmt,
                        CGSTPer = child.CGSTPer,
                        CGSTAmt = child.CGSTAmt,
                        SGSTPer = child.SGSTPer,
                        SGSTAmt = child.SGSTAmt,
                        AmtAfterTax = child.AmtAfterTax,
                        OrderNo = child.OrderNo,
                        FinalRate = child.FinalRate,
                        LineDiscountAmount = child.LineDiscountAmount,
                        LineDiscountPer = child.LineDiscountPer,
                        ActualRate = child.ActualRate
                    };
                    existingInvoice.INV_DomesticInvoiceChild.Add(newChild);
                    DINVCID++;
                }

                // Delete existing dispatch invoices (INV_DispatchInvoice)
                Console.WriteLine($"DispatchInvoice Count: {existingInvoice.INV_DispatchInvoice.Count()}"); // Debug line
                foreach (var ExistingChild in existingInvoice.INV_DispatchInvoice.ToList())
                {
                    _context.INV_DispatchInvoice.Remove(ExistingChild);
                }

                var lastDispatchChildId = _context.INV_DispatchInvoice
                    .OrderBy(x => x.DispatchMasterID)
                    .LastOrDefault();
                DINVDID = (lastDispatchChildId == null ? 0 : lastDispatchChildId.DispatchMasterID) + 1;

                foreach (var child in value.INV_DispatchInvoice)
                {
                    var newChilDispatch = new INV_DispatchInvoice
                    {
                        DispatchInvoiceID = DINVDID,
                        DomesticInvoiceID = child.DomesticInvoiceID,
                        DispatchMasterID = child.DispatchMasterID
                    };
                    existingInvoice.INV_DispatchInvoice.Add(newChilDispatch);
                    DINVDID++;
                }

                // Save all changes to the database
                _context.SaveChanges();

                _oaPIPostResponse.DocType = "Domestic Invoice";
                _oaPIPostResponse.DocId = value.DomesticInvoiceID;
                _oaPIPostResponse.DocDate = value.DomesticInvoiceDate;
                _oaPIPostResponse.Status = 200;
                _oaPIPostResponse.Message = "Record Updated";
                return Ok(_oaPIPostResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message); // Improved error response
            }
        }

        [HttpPost]
        [Route("GetDomesticInvoiceList")]
        public IActionResult GetDomesticInvoiceList([FromBody] InvoiceSearch _oInvoiceSearch)
        {
            try
            {
                IQueryable<INV_ViewDomesticInvoiceList> query = _context.INV_ViewDomesticInvoiceList;
                if (_oInvoiceSearch.BuyerID > 0)
                    query = query.Where(x => x.BuyerID == _oInvoiceSearch.BuyerID);

                if (_oInvoiceSearch.ChkDateFromInt == 1 && _oInvoiceSearch.ChkDateToInt == 1)
                    query = query.Where(x => x.DomesticInvoiceDate >= (_oInvoiceSearch.DateFrom) && x.DomesticInvoiceDate <= _oInvoiceSearch.DateTo);
                if (_oInvoiceSearch.ChkDateFromInt == 1 && _oInvoiceSearch.ChkDateToInt == 0)
                    query = query.Where(x => x.DomesticInvoiceDate == (_oInvoiceSearch.DateFrom));
                if (_oInvoiceSearch.MonthId > 0)
                    query = query.Where(x => x.DomesticInvoiceDate.Month == _oInvoiceSearch.MonthId);
                if (_oInvoiceSearch.YearName > 0)
                    query = query.Where(x => x.DomesticInvoiceDate.Year == _oInvoiceSearch.YearName);
                if (!string.IsNullOrEmpty(_oInvoiceSearch.InvoiceNo))
                    query = query.Where(x => x.DomesticInvoiceNo.Contains(_oInvoiceSearch.InvoiceNo));
                if (_oInvoiceSearch.Session_Year != "-- Select --")
                    query = query.Where(x => x.SessionYear == _oInvoiceSearch.Session_Year);
                if (_oInvoiceSearch.CID > 0)
                    query = query.Where(x => x.CID == _oInvoiceSearch.CID);

                int pageSize = _oInvoiceSearch.length != null ? Convert.ToInt32(_oInvoiceSearch.length) : 0;
                int skip = _oInvoiceSearch.start != null ? Convert.ToInt32(_oInvoiceSearch.start) : 0;
                int recordsTotal = 0;
                query = query.OrderByDescending(x => x.DomesticInvoiceID).ThenBy(x => x.DomesticInvoiceNo);
                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                //var record = query.ToList();
                //return Ok(record);
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
                //var jsonData = new { data = record };
                //return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewDomesticInvoiceList/{id}")]
        public IActionResult GetViewDomesticInvoiceList(long id)
        {
            try
            {
                var record = _context.INV_ViewDomesticInvoiceList.Where(x => x.DomesticInvoiceID == id).OrderBy(x => x.DomesticInvoiceID).LastOrDefault();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewDomesticInvoice/{id}")]
        public IActionResult GetViewDomesticInvoice(long id)
        {
            try
            {
                var record = _context.ViewDomesticInvoice.Where(x => x.DomesticInvoiceID == id).OrderBy(x => x.DomesticInvoiceID).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRecordPackinglistForDomesticInvoice/{id}")]
        public IActionResult GetRecordPackinglistForDomesticInvoice(long id)
        {
            var recordlist = _context.ViewPackingForDomesticInvoice.Where(x => x.DomesticInvoiceId == id)
                                        .OrderBy(x => x.PackingNo)
                                        .ToList();
            return Ok(recordlist);
        }

        [HttpDelete]
        [Route("DomesticInvoiceDelete/{id}")]
        public IActionResult DomesticInvoiceDelete(long id)
        {
            try
            {
                var existingInvoice = _context.INV_DomesticInvoiceMaster.Where(x => x.DomesticInvoiceID == id)
                                                .Include(x => x.INV_DomesticInvoiceChild)
                                                .FirstOrDefault();

                if (existingInvoice != null)
                {
                    _context.INV_DomesticInvoiceMaster.Remove(existingInvoice);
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
        [Route("GetDomesticInvoice/{id}")]
        public IActionResult GetDomesticInvoice(long id)
        {
            var recordlist = _context.ViewDomesticInvoice.Where(x => x.DomesticInvoiceID == id)
                                        .OrderByDescending(x => x.DomesticInvoiceDate)
                                        .OrderByDescending(x => x.DomesticInvoiceSNo)
                                        .ToList();
            return Ok(recordlist);
        }


        [HttpGet]
        [Route("GetDomesticInvoiceNoList")]
        public IActionResult GetDomesticInvoiceNoList()
        {
            try
            {
                object Currency;
                Currency = _context.INV_DomesticInvoiceMaster
                                        .OrderByDescending(c => c.DomesticInvoiceNo).ThenByDescending(c => c.DomesticInvoiceID)
                                        .Select(x => new { Id = x.DomesticInvoiceID, Value = x.DomesticInvoiceNo }).ToList();
                return Ok(Currency);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckDublicateDomesticInvoiceNo")]
        public IActionResult CheckDublicateDomesticInvoiceNo(string value)
        {
            try
            {
                var existingInvoice = _context.INV_DomesticInvoiceMaster.Where(x => x.DomesticInvoiceNo == value).FirstOrDefault<INV_DomesticInvoiceMaster>();
                if (existingInvoice != null)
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


        [HttpGet]
        [Route("GetRecordForInvoice/{id}")]
        public IActionResult GetRecordForInvoice(long id)
        {
            try
            {
                var recordlist = _context.INV_ViewDispatchProductList.Where(x => x.DispatchMasterId == id)
                                   .OrderBy(x => x.OrderNo)
                                   .ThenBy(x => x.Code)
                                   .ToList();
                return Ok(recordlist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewDomesticTaxSummary/{id}")]
        public IActionResult GetViewDomesticTaxSummary(long id)
        {
            var recordlist = _context.ViewDomesticTaxSummary.Where(x => x.DomesticInvoiceID == id)
                                        .OrderBy(x => x.HSNCode)
                                        .ToList();
            return Ok(recordlist);
        }

        [HttpGet]
        [Route("GetBuyerCurrentDomesticInvoiceDetails/{id}/{invoiceid}")]
        public IActionResult GetBuyerCurrentDomesticInvoiceDetails(long id, long invoiceid)
        {
            try
            {
                object record;
                if (invoiceid > 0)
                {
                    record = _context.INV_DomesticInvoiceMaster.Where(x => x.DomesticInvoiceID == invoiceid).OrderBy(x => x.DomesticInvoiceID).LastOrDefault();
                }
                else
                {
                    record = _context.INV_DomesticInvoiceMaster.Where(x => x.BuyerID == id).OrderBy(x => x.DomesticInvoiceID).LastOrDefault();
                }
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckUserDomesticInvoiceNo/{UserInvoiceNo}/{date}")]
        public IActionResult CheckUserDomesticInvoiceNo(int UserInvoiceNo, DateTime date)
        {
            try
            {
                string session = API.Helper.Create_Session_FromDate(Convert.ToDateTime(date));
                INV_DomesticInvoiceMaster _DomesticInvoiceMaster = _context.INV_DomesticInvoiceMaster.Where(x => x.UserInvoiceNo == UserInvoiceNo && x.SessionYear == session || x.DomesticInvoiceSNo == UserInvoiceNo).FirstOrDefault<INV_DomesticInvoiceMaster>();
                if (_DomesticInvoiceMaster != null)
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

        [HttpGet]
        [Route("GetMultiRecordForInvoice")]
        public IActionResult GetMultiRecordForInvoice(long[] DispatchProductId)
        {
            try
            {
                var groupedList = _context.INV_ViewDispatchProductList
                    .Where(x => DispatchProductId.Contains(x.DispatchMasterId))
                    .AsNoTracking() // Performance improvement: Disables EF Core tracking
                    .AsEnumerable()  // Switch to client-side evaluation before GroupBy
                    .GroupBy(x => new
                    {
                        x.OrderMasterId,
                        x.OrderNo,
                        x.Code,
                        x.GradeCode,
                        x.USName,
                        x.Price,
                        x.FitemId,
                        x.ProductTaxId,
                        x.TaxPer,
                        x.ProductHSNCode,
                        x.ProductHSNId
                    })
                    .Select(g => new
                    {
                        OrderNo = g.Key.OrderNo,
                        GradeCode = g.Key.GradeCode,
                        USName = g.Key.USName,
                        Price = g.Key.Price,
                        Quantity = g.Sum(x => x.Quantity),
                        FitemId = g.Key.FitemId,
                        ProductTaxId = g.Key.ProductTaxId,
                        TaxPer = g.Key.TaxPer,
                        ProductHSNCode = g.Key.ProductHSNCode,
                        ProductHSNId = g.Key.ProductHSNId,
                        Code = g.Key.Code,
                        OrderMasterId = g.Key.OrderMasterId,

                        // Use client-side FirstOrDefault after AsEnumerable
                        //TaxName = g.FirstOrDefault().TaxName,
                        //TaxFullName = g.FirstOrDefault().TaxFullName,
                        DispatchMasterId = g.FirstOrDefault().DispatchMasterId,
                        DispatchNo = string.Join(",", g.Select(x => x.DispatchNo.ToString())),
                        //DispatchDate = g.FirstOrDefault().DispatchDate,
                        BuyerId = g.FirstOrDefault().BuyerId,
                        DispatchCompleteStatus = g.FirstOrDefault().DispatchCompleteStatus,
                       // UserId = g.FirstOrDefault().UserId,
                        BuyerName = g.FirstOrDefault().BuyerName,
                        //DispatchCompleteDate = g.FirstOrDefault().DispatchCompleteDate,
                        BuyerStateId = g.FirstOrDefault().BuyerStateId,
                        BuyerStateName = g.FirstOrDefault().BuyerStateName,
                        CID = g.FirstOrDefault().CID,
                        CSName = g.FirstOrDefault().CSName,
                        BuyerAddress = g.FirstOrDefault().BuyerAddress,
                        Declaration1 = g.FirstOrDefault().Declaration1,
                        Declaration2 = g.FirstOrDefault().Declaration2,
                        Declaration3 = g.FirstOrDefault().Declaration3,
                        //BankDetails = g.FirstOrDefault().BankDetails,
                        DispatchOrderNo = string.Join(",", g.Select(x => x.OrderNo.ToString())),
                        VehicleNo = g.FirstOrDefault().VehicleNo,
                        BuyerGSTIN = g.FirstOrDefault().BuyerGSTIN
                    })
                    .ToList();

                return Ok(groupedList);
            }
            catch (Exception ex)
            {
                return Ok(new { Error = ex.Message, InnerException = ex.InnerException?.Message });
            }
        }


        [HttpGet]
        [Route("GetProductList")]
        public IActionResult GetProductList()
        {
            try
            {
                var itemcode = _context.ProductDetails
                                      .OrderBy(c => c.Code)
                                      .Select(x => new { Id = x.FitemId, Value = x.Code })
                                      .ToList();
                return Ok(itemcode);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpPost]
        [Route("GetInvoiceTotalBIllOFBuyer_Session")]
        public IActionResult GetInvoiceTotalBIllOFBuyer_Session([FromBody] INV_DomesticInvoiceMaster _oINVD)
        {
          
            try
            {
                string session = API.Helper.Create_Session_FromDate(Convert.ToDateTime(_oINVD.DomesticInvoiceDate));
                double total = _context.INV_DomesticInvoiceMaster
                .Where(x => x.BuyerID == _oINVD.BuyerID && x.SessionYear == session)
                .Select(x => (double?)x.NetAmount)
                .Sum() ?? 0;
                return Ok(total);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetProductDetails/{fitemid}")]
        public IActionResult GetProductDetails(long fitemid)
        {
            try
            {

                var product = _context.INV_ViewProductDetails.Where(x => x.FitemId == fitemid)
                                    .OrderByDescending(x => x.FitemId).FirstOrDefault();
                return Ok(product);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetDispatchInvoice/{id}")]
        public IActionResult GetDispatchInvoice(long id)
        {
            try
            {
                var record = _context.INV_DispatchInvoice.Where(x => x.DomesticInvoiceID == id).OrderBy(x => x.DomesticInvoiceID).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("InvoiceListForApproval")]
        public IActionResult InvoiceListForApproval()
        {
            try
            {
                List<INV_ViewDomesticInvoicePendingList> _lstViewInvoiceApprovalDetails = new List<INV_ViewDomesticInvoicePendingList>();
                _lstViewInvoiceApprovalDetails = _context.INV_ViewDomesticInvoicePendingList.Where(x => x.IsApproved == 0)
                                        .OrderByDescending(x => x.DomesticInvoiceID).ToList();
                return Ok(_lstViewInvoiceApprovalDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("SaveApprovedStatus")]
        public async Task<IActionResult> SaveApprovedStatus([FromBody] INV_DomesticApproval value)
        {
            try
            {
                var lastApproval = await _context.INV_DomesticApproval
                    .OrderByDescending(x => x.DomesticInvoiceApprovalId)
                    .FirstOrDefaultAsync();

                value.DomesticInvoiceApprovalId = (lastApproval?.DomesticInvoiceApprovalId ?? 0) + 1;
                _context.INV_DomesticApproval.Add(value);
                _context.SaveChanges();
                return Ok("Approved");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }


    }
}
