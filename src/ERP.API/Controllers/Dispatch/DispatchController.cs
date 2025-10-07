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

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class DispatchController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public DispatchController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        [Route("GetDispatchForPrint/{id}")]
        public IActionResult GetDispatchForPrint(long id)
        {
            try
            {
                return Ok((_context.ViewDispatchProductListForPrint.Where(x => x.DispatchMasterId == id)).OrderBy(x => x.FinishDisplayLevel).ThenBy(x => x.NumericItemCode).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewDispatchNo")]
        public IActionResult GetNewDispatchNo()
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
                var FirstRecord = _context.DispatchMaster.OrderBy(x => x.DispatchMasterId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "Dispatch").FirstOrDefault();
                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.DispatchMaster.Where(x => x.SessionYear == session).OrderBy(x => x.DispatchSNo).LastOrDefault();
                    Serial = (LastRecord == null ? 1000 : LastRecord.DispatchSNo) + 1;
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

        private long NewDispatchSNo()
        {
            string session = API.Helper.Create_Session();
            long SerialNo = 0;
            var FirstRecord = _context.DispatchMaster.OrderBy(x => x.DispatchMasterId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "Dispatch").FirstOrDefault();
                SerialNo = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.DispatchMaster.Where(x => x.SessionYear == session).OrderBy(x => x.DispatchSNo).LastOrDefault();
                SerialNo = (LastRecord == null ? 0 : LastRecord.DispatchSNo) + 1;
            }
            return SerialNo;
        }

        [Route("PostDispatch")]
        [HttpPost]
        public IActionResult PostDispatch([FromBody] DispatchMaster value)
        {
            int DispatchCompleteStatus = 0;
            long dispatchmasterid = 0;
            var TotalScnnedQR = 0;
            string DispatchNo = "";
            long productid = 0;
            string gradecode = "";
            string productcode = "";
            double currstock = 0;
            int orderqty = 0;
            int qtyfordispatch = 0;
            int BalanceToDispatch = 0;
            double extraper = 0.05;
            //double extraper = 0;
            //bool ScanningDays = false;
            
            try
            {
                //check 
                if (value == null || value.DispatchChild.Count == 0)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "No Data Found" });
                }
                productid = value.DispatchChild.FirstOrDefault().ProductId;
                gradecode = value.DispatchChild.FirstOrDefault().GradeCode;
                qtyfordispatch = value.DispatchChild.FirstOrDefault().Quantity;

                if (value.DispatchChild.FirstOrDefault().ProductId == 0)
                {
                    var qrcheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.DispatchChild.FirstOrDefault().QRCode);                   

                    if (qrcheck == null)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Invalid QRCode" });
                    }
                    if (qrcheck.Verify == 0)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QR code is not verified." });
                    }
                    if (qrcheck.QRDispatchStatus == 1)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QRCode already Scanned." });
                    }
                    if (qrcheck.QRDispatchStatus == 3)
                    {
                        return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "QRCode Scrapped" });
                    }
                    //var currdate = (DateTime.Now.Date);
                    ////var CountDaysDiff = (qrcheck.ProductOpStockEntryDate - DateTime.Now.Date).TotalDays;
                    //if (qrcheck.ProductOpStockEntryDate < currdate)
                    //{
                    //    var CountDaysDiff = (currdate - qrcheck.ProductOpStockEntryDate).TotalDays;
                    //}
                    //else
                    //{
                    //    var CountDaysDiff = (qrcheck.ProductOpStockEntryDate - currdate).TotalDays;
                    //}
                    productid = qrcheck.ProductId;
                    gradecode = qrcheck.GradeCode;
                    qtyfordispatch = qrcheck.Quantity;

                    // Capture old status
                    int oldStatus = qrcheck.QRDispatchStatus;

                    qrcheck.QRDispatchStatus = 1;
                    _context.ProductOpStockDetails.Update(qrcheck);

                    // Log the change
                    var log = new QRDispatchStatusLog
                    {
                        SourceFrom = "PostDispatch", // e.g., "FactoryStockUpdate"
                        QRCode = qrcheck.QRCode,
                        OldQRDispatchStatus = oldStatus,
                        NewQRDispatchStatus = 1,
                        UserId = value.DispatchChild.FirstOrDefault().ScanUserId, // Set this from context or session
                        EntryDateTime = DateTime.Now
                    };
                    _context.QRDispatchStatusLog.Add(log);
                }

                //var orderCheck = _context.ViewBalanceOrderWithScanQty.FirstOrDefault(x => x.FitemId == productid && x.OrderMasterID == value.DispatchChild.FirstOrDefault().OrderMasterId && x.DispatchCompleteStatus != 2);
                var orderCheck = _context.ViewOrderForScan.FirstOrDefault(x => x.FitemId == productid && x.OrderMasterID == value.DispatchChild.FirstOrDefault().OrderMasterId);
                if (orderCheck == null)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"Order/Stock not found for this Item " });
                }
                orderqty = Convert.ToInt32(orderCheck.OrderQty + (orderCheck.OrderQty * extraper));
                BalanceToDispatch = (orderqty - orderCheck.ScanQty);
                if (qtyfordispatch > BalanceToDispatch)//200(Dispatch qty) > 100 (order qty - Total Scan Qty)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"Quantity should be less than order balance - " + BalanceToDispatch.ToString() });
                }

                //var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == productid && x.GradeCode == gradecode);
                //if (CurrStock == null || CurrStock.CurrentStock < qtyfordispatch)
                //{
                //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Quantity should be greater than current stock - " + CurrStock.CurrentStock.ToString() });
                //}
                var CurrStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == productid && x.GradeCode == gradecode);

                if (CurrStock == null)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Stock not found for the given product and grade." });
                }

                if (CurrStock.CurrentStock < qtyfordispatch)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Quantity should be less than or equal to current stock - " + CurrStock.CurrentStock.ToString() });
                }

                productcode = CurrStock.Code;

               // var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.DispatchCompleteStatus != 2);
                var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.DispatchMasterId == value.DispatchMasterId && x.BuyerId == value.BuyerId);

                var duplicateQRInSameDispatch = _context.DispatchChild.Any(x => x.DispatchMasterId == value.DispatchMasterId && x.QRCode == value.DispatchChild.FirstOrDefault().QRCode);
                if (duplicateQRInSameDispatch)
                {  
                    return Ok(new {StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Duplicate QRCode not allowed in the same Dispatch." });
                }

                List<DispatchChild> _lstdispatchchild = new List<DispatchChild>();
                DispatchChild dispatchchild = new DispatchChild();
                if (ExistingDispatch != null)
                {
                    dispatchchild = new DispatchChild();
                    dispatchmasterid = value.DispatchMasterId;
                    DispatchCompleteStatus = ExistingDispatch.DispatchCompleteStatus;
                    DispatchNo = ExistingDispatch.DispatchNo;
                    //Child Entry
                    dispatchchild.DispatchMasterId = dispatchmasterid;
                    dispatchchild.OrderMasterId = value.OrderId;
                    dispatchchild.QRScanDateTime = DateTime.Now;
                    dispatchchild.GradeCode = gradecode;
                    dispatchchild.ProductId = productid;
                    dispatchchild.QRCode = value.DispatchChild.FirstOrDefault().QRCode;
                    dispatchchild.Quantity = qtyfordispatch;
                    dispatchchild.ScanUserId = value.DispatchChild.FirstOrDefault().ScanUserId;
                    _context.DispatchChild.Add(dispatchchild);
                    //int DispatchedQty = _context.DispatchChild.Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId).Sum(x => x.Quantity);
                    //ExistingDispatch.TotalQty = (DispatchedQty + dispatchchild.Quantity);
                    //_context.DispatchMaster.Update(ExistingDispatch);
                }
                else
                {
                    //Master and Child
                    var lastDispatch = _context.DispatchMaster.OrderBy(x => x.DispatchMasterId).LastOrDefault();
                    dispatchmasterid = (lastDispatch == null ? 0 : lastDispatch.DispatchMasterId) + 1;
                    dispatchchild = new DispatchChild();
                    dispatchchild.DispatchMasterId = dispatchmasterid;
                    dispatchchild.OrderMasterId = value.OrderId;
                    dispatchchild.QRScanDateTime = DateTime.Now;
                    dispatchchild.GradeCode = gradecode;
                    dispatchchild.ProductId = productid;
                    dispatchchild.QRCode = value.DispatchChild.FirstOrDefault().QRCode;
                    dispatchchild.Quantity = qtyfordispatch;
                    dispatchchild.ScanUserId = value.DispatchChild.FirstOrDefault().ScanUserId;
                    _lstdispatchchild.Add(dispatchchild);

                    value.DispatchChild = _lstdispatchchild;
                    value.DispatchMasterId = dispatchmasterid;
                    value.TotalQty = 0;
                    value.DispatchSNo = NewDispatchSNo();
                    value.DispatchNo = NewNo();
                    value.DispatchCompleteStatus = 0;
                    value.DispatchDate = DateTime.Now.Date;
                    value.DispatchCompleteDate = DateTime.Now.Date;
                    DispatchNo = "";
                    _context.DispatchMaster.Add(value);
                }
                _context.SaveChanges();
                TotalScnnedQR = _context.ViewDispatchProductListForScanForm.Where(x => x.DispatchMasterId == dispatchmasterid).Sum(x => x.Quantity);
                TotalScnnedQR = (TotalScnnedQR == 0) ? qtyfordispatch : TotalScnnedQR;
                return Ok(new { StatusCode = 200, TotalScannedQR = TotalScnnedQR, DispatchNo, DispatchMasterId = dispatchmasterid, DispatchCompleteStatus = DispatchCompleteStatus, productcode, message = "QRCode Scanned " });
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500, TotalScannedQR = TotalScnnedQR, message = "API failed to get record from server. Try again." });
            }
        }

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

        [Route("PostCompleteDispatch")]
        [HttpPost]
        public IActionResult PostCompleteDispatch([FromBody] DispatchMaster value)
        {
            try
            {
                //var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.OrderId == value.OrderId && x.DispatchCompleteStatus == value.DispatchCompleteStatus);
               // var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.DispatchCompleteStatus == value.DispatchCompleteStatus);
                var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.DispatchMasterId == value.DispatchMasterId && x.DispatchCompleteStatus == value.DispatchCompleteStatus);
                int DispatchCompleteStatus = 0;

                if (ExistingDispatch != null)
                {
                    if (value.DispatchCompleteStatus == 0)
                    {
                        var TotalScnnedQR = _context.DispatchChild.Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId).Sum(x => x.Quantity);
                        ExistingDispatch.VehicleNo = value.VehicleNo;
                        ExistingDispatch.Driver = value.Driver;
                        ExistingDispatch.ContactNo = value.ContactNo;
                        ExistingDispatch.TotalQty = TotalScnnedQR;
                        ExistingDispatch.DispatchCompleteStatus = 1;
                        ExistingDispatch.DispatchCompleteDate = DateTime.Now;
                    }
                    else
                    {
                        ExistingDispatch.DispatchCompleteStatus = 2;
                        ExistingDispatch.DispatchCompleteDate = DateTime.Now;
                        var orders = _context.ViewDispatchOrderString.Where(x => x.DispatchMasterId == value.DispatchMasterId).FirstOrDefault();
                        ExistingDispatch.OrderNo = orders.Orders;
                    }
                    _context.DispatchMaster.Update(ExistingDispatch);

                    DispatchCompleteStatus = ExistingDispatch.DispatchCompleteStatus;
                }
                _context.SaveChanges();
                return Ok(new { StatusCode = 200, DispatchCompleteStatus = DispatchCompleteStatus });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("PostCompleteDispatch2")]
        //[HttpPost]
        //public IActionResult PostCompleteDispatch2([FromBody] DispatchMaster value)
        //{
        //    try
        //    {
        //        //var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.OrderNo == value.OrderNo && x.DispatchCompleteStatus == 1);
        //        var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.BuyerId == value.BuyerId && x.DispatchCompleteStatus == 1);

        //        if (ExistingDispatch != null)
        //        {
        //            //var TotalScnnedQR = _context.DispatchChild.Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId).Sum(x => x.Quantity);
        //            //ExistingDispatch.VehicleNo = value.VehicleNo;
        //            //ExistingDispatch.Driver = value.Driver;
        //            //ExistingDispatch.ContactNo = value.ContactNo;
        //            //ExistingDispatch.TotalQty = TotalScnnedQR;
        //            ExistingDispatch.DispatchCompleteStatus = 2;
        //            _context.DispatchMaster.Update(ExistingDispatch);
        //        }
        //        _context.SaveChanges();
        //        return Ok(new { StatusCode = 200 });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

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

                if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 1)
                    query = query.Where(x => x.DispatchCompleteDate.Date >= (_osearch.DispatchCompleteDateFrom) && x.DispatchCompleteDate.Date <= _osearch.DispatchCompleteDateTo && x.DispatchCompleteStatus == 2);

                if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 0)
                    query = query.Where(x => x.DispatchCompleteDate.Date == (_osearch.DispatchCompleteDateFrom) && x.DispatchCompleteStatus == 2);

                if (_osearch.DispatchStatusId != 3)
                    query = query.Where(x => x.DispatchCompleteStatus == _osearch.DispatchStatusId);

                if (_osearch.DispatchMasterId > 0)
                    query = query.Where(x => x.DispatchMasterId == _osearch.DispatchMasterId);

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
        [Route("DispatchedProductList/{dispatchmasterid}")]
        public IActionResult DispatchedProductList(long dispatchmasterid)
        {
            try
            {
                return Ok((_context.ViewDispatchProductListForScanForm.Where(x => x.DispatchMasterId == dispatchmasterid)).ToList());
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
                                SourceFrom = "DeleteDispatchedProduct", // e.g., "FactoryStockUpdate"
                                QRCode = onerecoed.QRCode,
                                OldQRDispatchStatus = oldStatus,
                                NewQRDispatchStatus = 0,
                                UserId = userid, // Set this from context or session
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

        [Route("DeleteQR")]
        [HttpPost]
        public IActionResult DeleteQR([FromBody] DispatchMaster value)
        {
            try
            {
                var StatusCode = 400;
                var message = "Record not found";
                var CheckDispatch = _context.DispatchMaster.FirstOrDefault(x => x.DispatchMasterId == value.DispatchMasterId && x.DispatchCompleteStatus != 2);
                if(CheckDispatch != null)
                {
                    var existingchildrecord = _context.DispatchChild.FirstOrDefault(x => x.OrderMasterId == value.OrderId && x.QRCode == value.DispatchChild.FirstOrDefault().QRCode);
                    if (existingchildrecord != null)
                    {
                        var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == existingchildrecord.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                        // Capture old status
                        int oldStatus = ExistingOpStock.QRDispatchStatus;

                        ExistingOpStock.QRDispatchStatus = 0;
                        _context.ProductOpStockDetails.Update(ExistingOpStock);
                        // Log the change
                        var log = new QRDispatchStatusLog
                        {
                            SourceFrom = "DeleteQR", // e.g., "FactoryStockUpdate"
                            QRCode = ExistingOpStock.QRCode,
                            OldQRDispatchStatus = oldStatus,
                            NewQRDispatchStatus = 0,
                            UserId = value.DispatchChild.FirstOrDefault().ScanUserId, // Set this from context or session
                            EntryDateTime = DateTime.Now
                        };
                        _context.QRDispatchStatusLog.Add(log);

                        _context.SaveChanges();
                        //existingrecord.TotalQty--;
                        //_context.DispatchMaster.Update(existingrecord);
                        _context.DispatchChild.Remove(existingchildrecord);
                        _context.SaveChanges();
                        var remainingChildRecords = _context.DispatchChild.Where(x => x.DispatchMasterId == value.DispatchMasterId).ToList();
                        if (remainingChildRecords.Count == 0)
                        {
                            var existingrecord = _context.DispatchMaster.FirstOrDefault(x => x.DispatchMasterId == value.DispatchMasterId && x.BuyerId == value.BuyerId && x.DispatchCompleteStatus != 2);
                            if (existingrecord != null)
                            {
                                _context.DispatchMaster.Remove(existingrecord);
                                _context.SaveChanges();
                            }
                        }
                        StatusCode = 200;
                        message = "QR Code Deleted";
                    }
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

                if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 1)
                    query = query.Where(x => x.DispatchCompleteDate.Date >= (_osearch.DispatchCompleteDateFrom) && x.DispatchCompleteDate.Date <= _osearch.DispatchCompleteDateTo && x.DispatchCompleteStatus == 2);

                if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 0)
                    query = query.Where(x => x.DispatchCompleteDate.Date == (_osearch.DispatchCompleteDateFrom) && x.DispatchCompleteStatus == 2);

                if (_osearch.DispatchMasterId > 0)
                    query = query.Where(x => x.DispatchMasterId == _osearch.DispatchMasterId);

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

        //[HttpGet]
        //[Route("GetOrderNoList/{buyerid}")]
        //public IActionResult GetOrderNoList(long buyerid)
        //{
        //    try
        //    {
        //        if (buyerid > 0)
        //        {
        //            var closedorder = _context.OrderSheetClose.Select(x => x.OrderMasterID).ToList();
        //            var ordernolist = _context.ViewBalanceOrderWithScanQty.Where(x => x.BuyerId == buyerid && !closedorder.Contains(x.OrderMasterID) && x.IsApproved == 1 && x.CancelStatus == 0)
        //                                                      .OrderBy(x => x.OrderMasterID)
        //                                                      .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo })
        //                                                      .Distinct().ToList();
        //            return Ok(ordernolist);
        //        }
        //        else
        //        {
        //            var ordernolist = _context.ViewBalanceOrderWithScanQty.Where(x=>x.CancelStatus == 0)
        //                                                      .OrderBy(x => x.OrderMasterID)
        //                                                      .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo  })
        //                                                      .Distinct();
        //            return Ok(ordernolist);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetOrderNoList/{buyerid}")]
        public IActionResult GetOrderNoList(long buyerid)
        {
            try
            {
                if (buyerid > 0)
                {
                    var ordernolist = _context.ViewFillOrderForDispatch.Where(x => x.BuyerId == buyerid)
                                                              .OrderBy(x => x.OrderMasterID)
                                                              .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();
                    return Ok(ordernolist);
                }
                else
                {
                    var ordernolist = _context.ViewFillOrderForDispatch.OrderBy(x => x.OrderMasterID)
                                                              .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();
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
                //var orderrecord = _context.ViewBalanceOrderWithDispatchQty.Where(x => x.OrderMasterID == orderid).OrderByDescending(x=>x.OrderMasterID).ToList();
                var orderrecord = _context.ViewBalanceOrderWithDispatchQty.Where(x => x.OrderMasterID == orderid && x.DispatchWithQR == 0).OrderBy(x => x.FinishDisplayLevel).ThenBy(x => x.THName).ThenBy(x => x.NumericItemCode).ToList();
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
        [Route("DeleteDispatch/{id}/{userid}")]
        public IActionResult DeleteDispatch(long id, int userid)
        {
            try
            {
                var existingDispatch = _context.DispatchMaster
                       .Where(x => x.DispatchMasterId == id && x.DispatchCompleteStatus != 2)
                       .Include(x => x.DispatchChild)
                       .SingleOrDefault();
                if (existingDispatch != null)
                {
                    foreach(var onerecord in existingDispatch.DispatchChild)
                    {
                        var opstockdetails = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == onerecord.QRCode);
                        if(opstockdetails != null)
                        {
                            // Capture old status
                            int oldStatus = opstockdetails.QRDispatchStatus;

                            opstockdetails.QRDispatchStatus = 0;
                            _context.ProductOpStockDetails.Update(opstockdetails);

                            // Log the change
                            var log = new QRDispatchStatusLog
                            {
                                SourceFrom = "DeleteDispatch", // e.g., "FactoryStockUpdate"
                                QRCode = opstockdetails.QRCode,
                                OldQRDispatchStatus = oldStatus,
                                NewQRDispatchStatus = 0,
                                UserId = userid,
                                EntryDateTime = DateTime.Now
                            };
                            _context.QRDispatchStatusLog.Add(log);

                            _context.SaveChanges();
                        }
                    }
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
        public IActionResult GetDispatchData(long buyerid,long orderid)
        {
            try
            {
                int DispatchFoundStatus = 3;
                long DispatchMasterId = 0;
                long TotalQty = 0;
                string DispatchNo = "";
                var checkExistingDispatch = _context.ViewDispatchChild.Where(x => x.BuyerId == buyerid && x.OrderMasterId == orderid && x.DispatchCompleteStatus != 2).ToList();

                if (checkExistingDispatch.Count > 0)
                {
                    DispatchMasterId = checkExistingDispatch.FirstOrDefault().DispatchMasterId;
                    TotalQty = checkExistingDispatch.Sum(x => x.Quantity);
                    DispatchNo = checkExistingDispatch.FirstOrDefault().DispatchNo;
                    DispatchFoundStatus = 1;
                    return Ok(new { DispatchFoundStatus,DispatchMasterId,TotalQty, DispatchNo });
                }
                var existingbuyerdispatch = _context.DispatchMaster.Where(x => x.BuyerId == buyerid && x.DispatchCompleteStatus != 2).ToList();
                if(existingbuyerdispatch.Count > 0)
                {
                    DispatchFoundStatus = 2;
                    var dispatchno= _context.DispatchMaster.Where(x =>x.BuyerId == buyerid && x.DispatchCompleteStatus != 2).Select(x => new { Id = x.DispatchMasterId, Value = x.DispatchNo }).ToList();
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
        [Route("DispatchedQRList/{dispatchmasterid}")]
        public IActionResult DispatchedQRList(long dispatchmasterid)
        {
            try
            {
                return Ok((_context.ViewDispatchQR.Where(x => x.DispatchMasterId == dispatchmasterid)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetDispatchNoList")]
        public IActionResult GetDispatchNoList()
        {
            try
            {
                object productcode = _context.DispatchMaster.OrderBy(c => c.DispatchNo).Select(x => new { Id = x.DispatchMasterId, Value = x.DispatchNo }).ToList();
                return Ok(productcode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("DispatchCompleteReportArticleWise")]
        public IActionResult DispatchCompleteReportArticleWise([FromBody] DispatchSearch _osearch)
        {
            try
            {
                IQueryable<ViewDispatchCompleteProduct> query = _context.ViewDispatchCompleteProduct;

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);

                if (_osearch.CategoryId > 0)
                    query = query.Where(x => x.ProductCategoryID == _osearch.CategoryId);

                if (_osearch.SubCategoryId > 0)
                    query = query.Where(x => x.BelongTo == _osearch.SubCategoryId);

                query = query.OrderBy(x => x.Code);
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

        [Route("PostMultipleDispatch")]
        [HttpPost]
        public IActionResult PostMultipleDispatch([FromBody] DispatchMaster value)
        {
            int DispatchCompleteStatus = 0;
            long dispatchmasterid = 0;
            var TotalScnnedQR = 0;
            string DispatchNo = "";
            string productcode = "";
            long BuyerId = 0;
            string OrderNo = "";
            try
            {
                //check 
                if (value == null || value.DispatchChild.Count == 0)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "No Data Found" });
                }
                //var orderCheck = _context.ViewOrderForScan.FirstOrDefault(x => x.OrderMasterID == value.DispatchChild.FirstOrDefault().OrderMasterId && x.DispatchCompleteStatus != 2);// 5 ; 0
                //if (orderCheck == null)
                //{
                //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = $"This is a Running Dispatch Order" });
                //}
                var orderCheck = _context.ViewOrderForScan.FirstOrDefault(x => x.OrderMasterID == value.DispatchChild.FirstOrDefault().OrderMasterId);
                if (orderCheck == null)
                {
                    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "Order Not Found" });
                }

                //if (orderCheck.DispatchCompleteStatus == 0 && orderCheck.ScanQty > 0)
                //{
                //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "This is a Running Dispatch Order." });
                //}

                //if (orderCheck.DispatchCompleteStatus == 2)
                //{
                //    return Ok(new { StatusCode = 400, TotalScannedQR = TotalScnnedQR, message = "This order is already completed." });
                //}

                BuyerId = value.BuyerId;// orderCheck.BuyerId;
                OrderNo = orderCheck.OrderNo;
                var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x => x.DispatchMasterId == value.DispatchMasterId && x.BuyerId == BuyerId);

                DispatchChild dispatchchild = new DispatchChild();
                if (ExistingDispatch != null)
                {
                    dispatchmasterid = value.DispatchMasterId;
                    List<DispatchChild> _lstdispatchchild = new List<DispatchChild>();

                    foreach (DispatchChild child in value.DispatchChild)
                    {
                        var ExistingDispatchChild = _context.DispatchChild.FirstOrDefault(x => x.DispatchMasterId == value.DispatchMasterId && x.OrderMasterId == child.OrderMasterId && x.ProductId == child.ProductId);
                        if (ExistingDispatchChild != null)
                        {
                            ExistingDispatchChild.Quantity += child.Quantity;
                            _context.DispatchChild.Update(ExistingDispatchChild);
                        }
                        else
                        {
                            child.QRScanDateTime = DateTime.Now;
                            child.DispatchMasterId = value.DispatchMasterId;
                            child.OrderMasterId = child.OrderMasterId;
                            child.GradeCode = child.GradeCode;
                            child.ProductId = child.ProductId;
                            child.Quantity = child.Quantity;
                            _lstdispatchchild.Add(child);
                        }

                    }
                    _context.DispatchChild.AddRange(_lstdispatchchild);
                    // int DispatchedQty = _context.DispatchChild.Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId).Sum(x => x.Quantity);
                }
                else
                {
                    var lastDispatch = _context.DispatchMaster.OrderBy(x => x.DispatchMasterId).LastOrDefault();
                    dispatchmasterid = (lastDispatch == null ? 0 : lastDispatch.DispatchMasterId) + 1;
                    foreach (DispatchChild child in value.DispatchChild)
                    {
                        child.DispatchMasterId = dispatchmasterid;
                        child.QRScanDateTime = DateTime.Now;
                    }

                    value.DispatchMasterId = dispatchmasterid;
                    value.BuyerId = BuyerId;
                    value.OrderId = value.DispatchChild.FirstOrDefault().OrderMasterId;
                    value.OrderNo = OrderNo;
                    value.DispatchSNo = NewDispatchSNo();
                    value.DispatchNo = NewNo();
                    value.DispatchDate = DateTime.Now.Date;
                    value.EntryDate = DateTime.Now.Date;
                    value.DispatchCompleteDate = DateTime.Now.Date;
                    _context.DispatchMaster.Add(value);
                }
                _context.SaveChanges();
                TotalScnnedQR = _context.ViewDispatchProductListForScanForm.Where(x => x.DispatchMasterId == dispatchmasterid).Sum(x => x.Quantity);
                return Ok(new { StatusCode = 200, TotalScannedQR = TotalScnnedQR, DispatchNo, DispatchMasterId = dispatchmasterid, DispatchCompleteStatus = DispatchCompleteStatus, productcode, message = "QRCode Scanned " });
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500, TotalScannedQR = TotalScnnedQR, message = "API failed to get record from server. Try again." });
            }
        }
        [HttpGet]
        [Route("GetCurrStock/{productid}")]
        public IActionResult GetCurrStock(long productid, string grade)
        {
            try
            {
                var currStock = _context.ViewProductStock.FirstOrDefault(x => x.FitemId == productid && x.GradeCode == grade);
                if (currStock == null)
                {
                    return Ok(new { StatusCode = 400, Message = "Stock not found for the given product and grade." });
                }
                return Ok(new { StatusCode = 200, CurrentStock = currStock.CurrentStock });
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500, Message = ex.Message });
            }
        }

    }
}