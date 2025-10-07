using ERP.API;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class SaleOrderController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        private readonly OrderWebhookService _webhookService;
        public SaleOrderController(IMemoryCache memoryCache, DBContext context, OrderWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        [HttpGet]
        public IQueryable<ViewSaleOrder> Get()
        {
            return _context.ViewSaleOrder.Where(x => x.CancelStatus == 0)    //list of Not canceled po
               .OrderByDescending(x => x.OrderMasterID).AsQueryable();
        }

        [HttpGet]
        [Route("GetSaleOrder/{id}")]
        public IActionResult GetSaleOrder(long id)
        {
            try
            {
                return Ok(_context.ViewSaleOrder.Where(x => x.OrderMasterID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        //[Route("GetPOForPrint/{id}")]
        //public IQueryable<ViewPOPrint> GetPOForPrint(long id)
        //{
        //    return _context.ViewPOPrint.Where(x => x.Poid == id).AsQueryable();
        //}
        [HttpGet]
        [Route("GetSaleOrderChild/{id}")]
        public IQueryable<ViewSaleOrderDetails> GetSaleOrderChild(long id)
        {
            return _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == id).OrderBy(x => x.OrderChildID).ThenBy(x => x.SNo).AsQueryable();
        }

        [HttpGet]
        [Route("NewOrderMasterID")]
        public IActionResult GetNewOrderMasterID()
        {
            try
            {
                long orderid = 0;
                var lastOrder = _context.SaleOrderMaster.OrderBy(x => x.OrderMasterID).LastOrDefault();
                orderid = (lastOrder == null ? 0 : lastOrder.OrderMasterID) + 1;
                return Ok(orderid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewOrderChildID")]
        public IActionResult GetNewOrderChildID()
        {
            try
            {
                long OrderChildID = GetNextOrderChildID();// 0;
                //var lastOrderChild = _context.SaleOrderChild.OrderBy(x => x.OrderChildID).LastOrDefault();
                //OrderChildID = (lastOrderChild == null ? 0 : lastOrderChild.OrderChildID) + 1;
                return Ok(OrderChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public long GetNextOrderChildID()
        {
            var lastOrderChild = _context.SaleOrderChild.OrderBy(x => x.OrderChildID).LastOrDefault();
            return (lastOrderChild == null ? 0 : lastOrderChild.OrderChildID) + 1;
        }

        [HttpGet]
        [Route("Fillbuyer")]
        public IActionResult fillBuyer()
        {
            try
            {
                object buyerDetails;
                buyerDetails = _context.BuyerDetails
                                         .OrderBy(c => c.BuyerId)
                                         .Select(x => new { Id = x.BuyerId, Value = x.BuyerCode });
                return Ok(buyerDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("FItemShow/{id}")]
        public IActionResult FItemShow(int id)
        {
            try
            {
                object FitemDetails;
                FitemDetails = _context.ViewProductShow.Where(x => x.FitemId == id).FirstOrDefault();
                return Ok(FitemDetails);
                //return Ok(_context.ViewProductShow .Where(x => x.FitemId  == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckDuplicateOrder/{orderNo}")]
        public IActionResult CheckDuplicateOrder(string orderno)
        {
            try
            {
                object OrderNo;
                OrderNo = _context.SaleOrderMaster.Where(x => x.OrderNo == orderno).FirstOrDefault();
                return Ok(OrderNo);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] SaleOrderMaster value)
        {
            try
            {
                SaleOrderMaster _OSaleOrderMaster = NewOrderNo(value);
                value.SNo = _OSaleOrderMaster.SNo;
                value.SessionYear = _OSaleOrderMaster.SessionYear;
                value.OrderNo = _OSaleOrderMaster.OrderNo;
                _context.SaleOrderMaster.Add(value);
                _context.SaveChanges();
                return Ok(new { StatusCode = "200", message = "Record Save", orderid = value.OrderMasterID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPut]
        //public IActionResult Put([FromBody] SaleOrderMaster value)
        //{
        //    try
        //    {
        //        var existingOrder = _context.SaleOrderMaster
        //                .Where(x => x.OrderMasterID == value.OrderMasterID)
        //                .Include(x => x.SaleOrderChild)
        //                .SingleOrDefault();

        //        if (existingOrder != null)
        //        {
        //            // Update parent
        //            _context.Entry(existingOrder).CurrentValues.SetValues(value);
        //            //existingOrder.OrderNo = value.OrderNo;
        //            //existingOrder.RefrenceNo = value.RefrenceNo;
        //            //existingOrder.BuyerId = value.BuyerId;
        //            //existingOrder.IssuedById = value.IssuedById;
        //            //existingOrder.OrderDate = value.OrderDate;
        //            //existingOrder.DeliveryDate = value.DeliveryDate;
        //            //existingOrder.MyDeliveryDate = value.MyDeliveryDate;
        //            //existingOrder.OrderEntryDate = value.OrderEntryDate;
        //            //existingOrder.PRDApprovalDate = value.PRDApprovalDate;
        //            //existingOrder.PRDStartDate = value.PRDStartDate;
        //            //existingOrder.ShipmentSampleDate = value.ShipmentSampleDate;
        //            //existingOrder.FOBCIF = value.FOBCIF;
        //            //existingOrder.TransportId = value.TransportId;
        //            //existingOrder.TransportCommments = value.TransportCommments;
        //            //existingOrder.Remark = value.Remark; 

        //            //existingOrder.TotalQty = value.TotalQty;
        //            //existingOrder.TotalAmount = value.TotalAmount;

        //            //existingOrder.MultipleDeliveryDate = value.MultipleDeliveryDate;
        //            //existingOrder.MultipleTransport = value.MultipleTransport;

        //            //existingOrder.UserID = value.UserID;

        //            // Delete children
        //            foreach (var ExistingOrderChild in existingOrder.SaleOrderChild.ToList())
        //            {
        //                _context.SaleOrderChild.Remove(ExistingOrderChild);
        //            }

        //            // Update and Insert children
        //            foreach (var childSaleOrder in value.SaleOrderChild)
        //            {
        //                // Insert child 1
        //                SaleOrderChild newChild = new SaleOrderChild();
        //                newChild.OrderChildID = childSaleOrder.OrderChildID;
        //                newChild.OrderMasterID = childSaleOrder.OrderMasterID;
        //                newChild.FitemId = childSaleOrder.FitemId;
        //                newChild.Qty = childSaleOrder.Qty;
        //                newChild.Size = childSaleOrder.Size;
        //                newChild.Price = childSaleOrder.Price;
        //                newChild.Amount = childSaleOrder.Amount;
        //                newChild.OrderChildRemark = childSaleOrder.OrderChildRemark;
        //                newChild.TaxId = childSaleOrder.TaxId;
        //                newChild.IGSTPer = childSaleOrder.IGSTPer;
        //                newChild.IGSTAmt = childSaleOrder.IGSTAmt;
        //                newChild.CGSTPer = childSaleOrder.CGSTPer;
        //                newChild.CGSTAmt = childSaleOrder.CGSTAmt;
        //                newChild.SGSTPer = childSaleOrder.SGSTPer;
        //                newChild.SGSTAmt = childSaleOrder.SGSTAmt;
        //                newChild.AmtAfterTax = childSaleOrder.AmtAfterTax;
        //                newChild.SNo = childSaleOrder.SNo;
        //                newChild.DiscountPerSheet = childSaleOrder.DiscountPerSheet;
        //                newChild.GradeCode = childSaleOrder.GradeCode;
        //                newChild.TaxExcludedOrIncluded = childSaleOrder.TaxExcludedOrIncluded;
        //                existingOrder.SaleOrderChild.Add(newChild);
        //            }
        //            _context.SaveChanges();

        //        }
        //        return Ok("Record Updated");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[HttpPut]
        //public IActionResult Put([FromBody] SaleOrderMaster value)
        //{
        //    try
        //    {
        //        var existingOrder = _context.SaleOrderMaster.Include(x => x.SaleOrderChild).SingleOrDefault(x => x.OrderMasterID == value.OrderMasterID);
        //        if (existingOrder != null)
        //        {
        //            var checkOrderInDispatch = _context.DispatchChild.Where(x => x.OrderMasterId == value.OrderMasterID).FirstOrDefault();
        //            var ValidateOrder = ValidateOrderApproval(value.OrderMasterID);
        //            if (ValidateOrder != null)
        //                return ValidateOrder;
        //            if (checkOrderInDispatch != null)
        //            {
        //                return Ok(new {StatusCode="404", message = "You can't update this order because it has a running dispatch.", orderid = value.OrderMasterID });
        //            }
        //            _context.Entry(existingOrder).CurrentValues.SetValues(value);
        //            _context.SaleOrderChild.RemoveRange(existingOrder.SaleOrderChild);
        //            foreach (var childSaleOrder in value.SaleOrderChild)
        //            {
        //                childSaleOrder.OrderMasterID = existingOrder.OrderMasterID;
        //                _context.SaleOrderChild.Add(childSaleOrder);
        //            }
        //            _context.SaveChanges();
        //            return Ok(new { StatusCode = "200", message = "Record Updated", orderid = value.OrderMasterID });
        //        }
        //        else
        //        {
        //            return NotFound("Order not found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPut]
        public IActionResult Put([FromBody] SaleOrderMaster value)
        {
            try
            {
                var existingOrder = _context.SaleOrderMaster
                                             .Include(x => x.SaleOrderChild)
                                             .SingleOrDefault(x => x.OrderMasterID == value.OrderMasterID);

                if (existingOrder != null)
                {
                    var checkOrderInDispatch = _context.DispatchChild
                                                       .FirstOrDefault(x => x.OrderMasterId == value.OrderMasterID);

                    var validateOrder = ValidateOrderApproval(value.OrderMasterID);
                    if (validateOrder != null)
                        return validateOrder;

                    if (checkOrderInDispatch != null)
                    {
                        return Ok(new { StatusCode = 404, message = "You can't update this order because it has a running dispatch.", orderid = value.OrderMasterID });
                    }

                    _context.Entry(existingOrder).CurrentValues.SetValues(value);

                    foreach (var childSaleOrder in value.SaleOrderChild)
                    {
                        var existingChild = existingOrder.SaleOrderChild
                                                         .SingleOrDefault(x => x.OrderChildID == childSaleOrder.OrderChildID);
                        if (existingChild == null)
                        {
                            childSaleOrder.OrderMasterID = existingOrder.OrderMasterID;
                            _context.SaleOrderChild.Add(childSaleOrder);
                        }
                    }

                    var incomingChildIds = value.SaleOrderChild.Select(x => x.OrderChildID).ToList();
                    var childrenToRemove = existingOrder.SaleOrderChild.Where(x => !incomingChildIds.Contains(x.OrderChildID)).ToList();
                    _context.SaleOrderChild.RemoveRange(childrenToRemove);
                    _context.SaveChanges();
                    return Ok(new { StatusCode = 202, message = "Record Updated", orderid = value.OrderMasterID });
                }
                else
                {
                    return NotFound("Order not found");
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions and log if needed
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingorderno = _context.SaleOrderMaster.Where(x => x.OrderNo == value).FirstOrDefault<SaleOrderMaster>();
                if (existingorderno != null)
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

        [Route("UpdateOrder/{id}")]
        public IActionResult UpdateOrder(int id)
        {
            try
            {
                var existingorder = _context.SaleOrderMaster.Where(x => x.OrderMasterID == id).FirstOrDefault<SaleOrderMaster>();
                if (existingorder != null)
                {
                    existingorder.CancelStatus = 1;
                    _context.SaveChanges();
                    return Ok("Record updated");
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
        [Route("PutOrderStatus/{OrderMasterID}")]
        public IActionResult PutOrderStatus(long OrderMasterID)
        {
            try
            {
                var existingorder = _context.SaleOrderMaster.Find(OrderMasterID);
                existingorder.CancelStatus = 1;
                _context.SaleOrderMaster.Update(existingorder);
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
        [Route("GetOrderNoList")]
        public IActionResult GetOrderNoList()
        {
            try
            {
                object ordernolist;
                ordernolist = _context.SaleOrderMaster.Where(x => x.CancelStatus == 0)
                                        .OrderBy(c => c.OrderMasterID)
                                        .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();
                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderNoListForPI/{buyerid}")]
        public IActionResult GetOrderNoListForPI(long buyerid)
        {
            try
            {
                var orderidlist = _context.PIMaster.Select(x => x.OrderId).ToList();
                object ordernolist;
                ordernolist = _context.SaleOrderMaster.Where(x => x.BuyerId == buyerid && !orderidlist.Contains(x.OrderMasterID) && x.CancelStatus == 0)
                                        .OrderBy(c => c.OrderMasterID)
                                        .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();
                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderNoList/{buyerid}")]
        public IActionResult GetOrderNoList(long buyerid)
        {
            try
            {
                var ordernolist = _context.SaleOrderMaster.Where(x => x.BuyerId == buyerid && x.CancelStatus == 0)
                    .OrderBy(x => x.OrderNo)
                    .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo })
                    .ToList();

                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewSaleOrder")]
        public IActionResult GetViewSaleOrder(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                {
                    var SO = _context.ViewSaleOrder.Where(x => x.CancelStatus == 0)    //list of Not canceled po
                                            .OrderByDescending(x => x.OrderMasterID);
                    return Ok(SO);
                }
                else
                {
                    var SO = _context.ViewSaleOrder
                                    .Where(x => (x.CancelStatus == 0) && (x.BuyerName.Contains(search) || x.OrderNo.Contains(search) || x.RefrenceNo.Contains(search) || x.FOBCIF.Contains(search)))
                                    .OrderByDescending(x => x.OrderMasterID);
                    return Ok(SO);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderItems/{orderid}")]
        public IActionResult GetOrderItems(long orderid)
        {
            try
            {
                //if (string.IsNullOrEmpty(search))
                //{ 
                var SO = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == orderid)    //list of Not canceled po
                                        .OrderBy(x => x.Code);
                return Ok(SO);
                //}
                //else
                //{
                //    var SO = _context.ViewSaleOrder
                //                    .Where(x => (x.CancelStatus == 0) && (x.BuyerName.Contains(search) || x.IssuedByName.Contains(search) || x.OrderNo.Contains(search) || x.RefrenceNo.Contains(search) || x.FOBCIF.Contains(search)))
                //                    .OrderByDescending(x => x.OrderMasterID);
                //    return Ok(SO);
                //}
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderItemsPI/{orderid}")]
        public IActionResult GetOrderItemsPI(long orderid)
        {
            try
            {
                //if (string.IsNullOrEmpty(search))
                //{ 
                var SO = _context.ViewSaleOrderDetailsForPI.Where(x => x.OrderMasterID == orderid)    //list of Not canceled po
                                        .OrderBy(x => x.Code);
                return Ok(SO);
                //}
                //else
                //{
                //    var SO = _context.ViewSaleOrder
                //                    .Where(x => (x.CancelStatus == 0) && (x.BuyerName.Contains(search) || x.IssuedByName.Contains(search) || x.OrderNo.Contains(search) || x.RefrenceNo.Contains(search) || x.FOBCIF.Contains(search)))
                //                    .OrderByDescending(x => x.OrderMasterID);
                //    return Ok(SO);
                //}
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderItemsWP/{orderid}")]
        public IActionResult GetOrderItemsWP(long orderid)
        {
            try
            {
                //if (string.IsNullOrEmpty(search))
                //{ 
                var SO = _context.ViewBalanceOrderForWP.Where(x => x.OrderMasterID == orderid)    //list of Not canceled po
                                        .OrderBy(x => x.Code);
                return Ok(SO);
                //}
                //else
                //{
                //    var SO = _context.ViewSaleOrder
                //                    .Where(x => (x.CancelStatus == 0) && (x.BuyerName.Contains(search) || x.IssuedByName.Contains(search) || x.OrderNo.Contains(search) || x.RefrenceNo.Contains(search) || x.FOBCIF.Contains(search)))
                //                    .OrderByDescending(x => x.OrderMasterID);
                //    return Ok(SO);
                //}
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetItems/{id}")]
        public IActionResult GetItems(long id)
        {
            try
            {
                var SO = _context.ViewOrderItemsForPacking.Where(x => x.OrderMasterID == id)    //list of Not canceled po
                                        .OrderByDescending(x => x.OrderMasterID);
                return Ok(SO);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSingleOrderNo/{id}")]
        public IActionResult GetSingleOrderNo(long id)
        {
            try
            {
                object ordernolist;
                ordernolist = _context.SaleOrderMaster.Where(x => x.OrderMasterID == id && x.CancelStatus == 0)
                                        .OrderBy(c => c.OrderMasterID)
                                        .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();
                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewOrderShippingId")]
        public IActionResult GetNewOrderShippingId()
        {
            try
            {
                long OrderShippingID = 0;
                var lastOrderShipping = _context.OrderShippingDetails.OrderBy(x => x.OrderShippingID).LastOrDefault();
                OrderShippingID = (lastOrderShipping == null ? 0 : lastOrderShipping.OrderShippingID) + 1;
                return Ok(OrderShippingID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("{orderid}")]
        public IActionResult GetShippingDetails(long id)
        {
            try
            {
                return Ok(_context.ViewSaleOrder.Where(x => x.OrderMasterID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        //[HttpPost]
        //[Route("SaleOrderList")]
        //public IActionResult SaleOrderList([FromBody]OrderSearch SO)
        //{
        //    try
        //    {
        //        IQueryable<ViewSaleOrderDetails> query = _context.ViewSaleOrderDetails;
        //        if (!string.IsNullOrEmpty(SO.OrderNo))
        //            query = query.Where(x => x.OrderNo.Contains(SO.OrderNo));

        //        if (SO.BuyerId > 0)
        //            query = query.Where(x => x.BuyerId == SO.BuyerId);

        //        //1 All order , 2 Open order Only, 3 close order only
        //        if (SO.CloseStatus == 2)
        //            query = query.Where(x => x.OrderSheetCloseId == 0); // open order only
        //        else if (SO.CloseStatus == 3)
        //            query = query.Where(x => x.OrderSheetCloseId > 0); // close order only


        //        if (SO.IsShoesOrder == 0)
        //            query = query.Where(x => x.IsShoesOrder == SO.IsShoesOrder);

        //        if (!string.IsNullOrEmpty(SO.Code))
        //            query = query.Where(x => x.Code.Contains(SO.Code));

        //        if (SO.ChkOrderDateFromInt == 1 && SO.ChkOrderDateToInt == 1)
        //            query = query.Where(x => x.OrderDate >= (SO.OrderdateFrom) && x.OrderDate <= SO.OrderDateTo);
        //        if (SO.ChkOrderDateFromInt == 1 && SO.ChkOrderDateToInt == 0)
        //            query = query.Where(x => x.OrderDate == (SO.OrderdateFrom));

        //        if (SO.ChkDeliveryDateFromInt == 1 && SO.ChkDeliveryDateToInt == 1)
        //            query = query.Where(x => x.DeliveryDate >= (SO.DeliveryDateFrom) && x.DeliveryDate <= SO.DeliveryDateTo);
        //        if (SO.ChkDeliveryDateFromInt == 1 && SO.ChkDeliveryDateToInt == 0)
        //            query = query.Where(x => x.DeliveryDate == (SO.DeliveryDateFrom));

        //        if (SO.ChkCancelStatusInt == 1)
        //            query = query.Where(x => x.CancelStatus == SO.ChkCancelStatusInt);
        //        //else
        //        //    query = query.Where(x => x.CancelStatus == SO.ChkCancelStatusInt);

        //        //query = query.OrderByDescending(x => x.OrderMasterID).ThenBy(x=> x.SNo);
        //        query = query.OrderBy(x => x.OrderSheetCloseId).ThenBy(x => x.MyDeliveryDate).ThenBy(x => x.OrderMasterID).ThenBy(x => x.SNo);
        //        var record = query.ToList();
        //        return Ok(record);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        [Route("SaleOrderList")]
        public IActionResult SaleOrderList([FromBody] OrderSearch _search)
        {
            try
            {
                //_UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                //var BranchIds = _context.UserBranch.Where(x => x.UserId == _UserTokenInfo.UserID).Select(x => x.BranchID).ToList();
                //var BuyerIds = _context.BuyerBranch.Where(x => BranchIds.Contains(x.BranchID)).Select(x => x.BuyerId).ToList();

                IQueryable<ViewSaleOrderDetails> query = _context.ViewSaleOrderDetails;
                //if (BuyerIds.Count > 0)
                //    query = query.Where(x => BuyerIds.Contains(x.BuyerId));

                if (!string.IsNullOrEmpty(_search.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_search.OrderNo));

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);

                //1 All order , 2 Open order Only, 3 close order only
                //if (_search.CloseStatus == 2)
                //    query = query.Where(x => x.OrderSheetCloseId == 0); // open order only
                //else if (_search.CloseStatus == 3)
                //    query = query.Where(x => x.OrderSheetCloseId > 0); // close order only


                if (_search.IsShoesOrder == 0)
                    query = query.Where(x => x.IsShoesOrder == _search.IsShoesOrder);

                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code));

                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate >= (_search.OrderdateFrom) && x.OrderDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate == (_search.OrderdateFrom));

                //if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
                //    query = query.Where(x => x.DeliveryDate >= (_search.DeliveryDateFrom) && x.DeliveryDate <= _search.DeliveryDateTo);
                //if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
                //    query = query.Where(x => x.DeliveryDate == (_search.DeliveryDateFrom));

                if (_search.ChkCancelStatusInt == 1)
                    query = query.Where(x => x.CancelStatus == _search.ChkCancelStatusInt);

                //query = query.OrderBy(x => x.OrderSheetCloseId).ThenBy(x => x.MyDeliveryDate).ThenBy(x => x.OrderMasterID).ThenBy(x => x.SNo);
                //query = query.OrderBy(x => x.OrderMasterID).ThenBy(x => x.SNo);

                if (_search.FactoryId > 0)
                    query = query.Where(x => x.FactoryId == _search.FactoryId);
                if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode == _search.MasterCode);
                query = query.OrderByDescending(x => x.OrderMasterID);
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
        [Route("GetSizeList/{fitemid}")]
        public IActionResult GetSizeList(long fitemid)
        {
            try
            {
                object List;
                List = _context.ViewProductSize
                                    .Where(x => x.FitemId == fitemid)
                                    .OrderBy(c => c.SizeId)
                                    .Select(x => new { Id = x.SizeId, Value = x.SizeName }).ToList();
                return Ok(List);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSaleOrderPrint/{id}")]
        public IQueryable<ViewSaleOrderDetails> GetSaleOrderPrint(long id)
        {
            return _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == id).OrderBy(x => x.FinishDisplayLevel).ThenBy(x => x.THName).ThenBy(x => x.NumericItemCode).AsQueryable();
        }

        [HttpPut]
        [Route("PutRequestCancelStatus")]
        public IActionResult PutRequestCancelStatus([FromBody] SaleOrderMaster SO)
        {
            try
            {
                var existing = _context.SaleOrderMaster.Find(SO.OrderMasterID);
                existing.CancelStatus = SO.CancelStatus;
                existing.CancelDate = SO.CancelDate;
                existing.CancelByUserId = SO.CancelByUserId;
                existing.CancelRemark = SO.CancelRemark;
                _context.SaleOrderMaster.Update(existing);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutRequestUndoStatus")]
        public IActionResult PutRequestUndoStatus([FromBody] SaleOrderMaster SO)
        {
            try
            {
                var existing = _context.SaleOrderMaster.Find(SO.OrderMasterID);
                existing.CancelStatus = SO.CancelStatus;
                //existing.CancelDate = SO.CancelDate;
                //existing.CancelByUserId = SO.CancelByUserId;
                //existing.CancelRemark = SO.CancelRemark;
                _context.SaleOrderMaster.Update(existing);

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
        [Route("PostShoesSale")]
        public IActionResult PostShoesSale([FromBody] SaleOrderMaster value)
        {
            try
            {
                _context.SaleOrderMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetZOrderItems")]
        //public IActionResult GetZOrderItems()
        //{
        //    try
        //    {
        //        var SOid_in_wplist = _context.WorkPlanChild.Select(x => x.OrderChildId).ToList();
        //        var SO = _context.ViewSaleOrderDetails.Where(x => !SOid_in_wplist.Contains(x.OrderChildID))    //list of Not canceled po
        //                                .OrderByDescending(x => x.OrderMasterID);
        //        return Ok(SO);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPut]
        [Route("PutShoesSale")]
        public IActionResult PutShoesSale([FromBody] SaleOrderMaster value)
        {
            try
            {
                var existingOrder = _context.SaleOrderMaster
                        .Where(x => x.OrderMasterID == value.OrderMasterID)
                        .Include(x => x.SaleOrderChild)
                        .SingleOrDefault();

                if (existingOrder != null)
                {
                    // Update parent
                    _context.Entry(existingOrder).CurrentValues.SetValues(value);
                    //existingOrder.OrderNo = value.OrderNo;
                    //existingOrder.RefrenceNo = value.RefrenceNo;
                    //existingOrder.BuyerId = value.BuyerId;
                    //existingOrder.IssuedById = value.IssuedById;
                    //existingOrder.OrderDate = value.OrderDate;
                    //existingOrder.DeliveryDate = value.DeliveryDate;
                    //existingOrder.MyDeliveryDate = value.MyDeliveryDate;
                    //existingOrder.OrderEntryDate = value.OrderEntryDate;
                    //existingOrder.PRDApprovalDate = value.PRDApprovalDate;
                    //existingOrder.PRDStartDate = value.PRDStartDate;
                    //existingOrder.ShipmentSampleDate = value.ShipmentSampleDate;
                    //existingOrder.FOBCIF = value.FOBCIF;
                    //existingOrder.TransportId = value.TransportId;
                    //existingOrder.TransportCommments = value.TransportCommments;
                    //existingOrder.Remark = value.Remark; 

                    //existingOrder.TotalQty = value.TotalQty;
                    //existingOrder.TotalAmount = value.TotalAmount;

                    //existingOrder.MultipleDeliveryDate = value.MultipleDeliveryDate;
                    //existingOrder.MultipleTransport = value.MultipleTransport;

                    //existingOrder.UserID = value.UserID;

                    // Delete children
                    foreach (var ExistingOrderChild in existingOrder.SaleOrderChild.ToList())
                    {
                        _context.SaleOrderChild.Remove(ExistingOrderChild);
                    }

                    // Update and Insert children
                    foreach (var childSaleOrder in value.SaleOrderChild)
                    {
                        // Insert child 1
                        SaleOrderChild newChild = new SaleOrderChild();
                        newChild.OrderChildID = childSaleOrder.OrderChildID;
                        newChild.OrderMasterID = childSaleOrder.OrderMasterID;
                        newChild.FitemId = childSaleOrder.FitemId;
                        newChild.Qty = childSaleOrder.Qty;
                        newChild.Size = childSaleOrder.Size;
                        newChild.Price = childSaleOrder.Price;
                        newChild.Amount = childSaleOrder.Amount;
                        newChild.OrderChildRemark = childSaleOrder.OrderChildRemark;
                        newChild.ChildDeliveryDate = childSaleOrder.ChildDeliveryDate;
                        newChild.ChildMyDeliveryDate = childSaleOrder.ChildMyDeliveryDate;
                        newChild.TransportId = childSaleOrder.TransportId;
                        newChild.SNo = childSaleOrder.SNo;
                        existingOrder.SaleOrderChild.Add(newChild);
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

        [HttpGet]
        [Route("GetOrderProductList/{ordermasterid}")]
        public IActionResult GetOrderProductList(long ordermasterid)
        {
            try
            {
                var data = _context.SaleOrderChild.Where(x => x.OrderMasterID == ordermasterid)
                                        .OrderBy(x => x.OrderChildID)
                                        .Select(x => new { FitemId = x.FitemId, OrderMasterId = x.OrderMasterID })
                                        .Distinct().ToList();

                //var orderproductlist = data.Select(x => new { FitemId = x.FitemId, Code = x.Code }).Distinct().ToList();
                //return Ok(orderproductlist);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderItemsDetail/{ordermasterid}/{fitemid}")]
        public IActionResult GetOrderItemsDetail(long ordermasterid, long fitemid)
        {
            try
            {
                var data = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == ordermasterid && x.FitemId == fitemid)
                                        .OrderBy(x => x.OrderChildID).ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductSizeList/{fitemid}")]
        public IActionResult GetProductSizeList(long fitemid)
        {
            try
            {
                object List;
                List = _context.ViewProductSize
                                    .Where(x => x.FitemId == fitemid)
                                    .OrderBy(c => c.SizeId);//;
                                                            //.Select(x => new { SizeId = x.SizeId, SizeName = x.SizeName }).ToList();
                return Ok(List);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetFitemSizePrice/{fitemid}/{sizeid}")]
        public IActionResult GetFitemSizePrice(long fitemid, int sizeid)
        {
            try
            {
                double price = 0;
                var sizeprice = _context.ProductMultipleSize.Where(x => x.FitemId == fitemid && x.SizeId == sizeid).FirstOrDefault();
                price = (sizeprice == null ? 0 : sizeprice.SizePrice);
                return Ok(price);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        #region OrderStatus

        [HttpGet]
        [Route("GetOrderItemsDetails/{id}")]
        public IActionResult GetOrderItemsDetails(long id)
        {
            try
            {
                var SO = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == id)    //list of Not canceled po
                                        .OrderByDescending(x => x.OrderMasterID);
                return Ok(SO);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderStatus/{orderid}/{orderchildid}")]
        public IActionResult GetOrderStatus(long orderid, long orderchildid)
        {
            try
            {
                IQueryable<ViewSaleOrderStatus> query = _context.ViewSaleOrderStatus.Where(x => x.OrderMasterID == orderid && x.OrderChildID == orderchildid);

                query = query.OrderBy(x => x.MyDeliveryDate).ThenBy(x => x.PlanChildId);

                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        #endregion

        #region SaleOrderCloseFile
        [HttpGet]
        [Route("GetBuyerOrderNoList/{buyerid}")]
        public IActionResult GetBuyerOrderNoList(long buyerid)
        {
            try
            {
                var orderidlist = _context.OrderSheetClose.Select(x => x.OrderMasterID).ToList();
                object ordernolist;
                ordernolist = _context.SaleOrderMaster.Where(x => x.BuyerId == buyerid && !orderidlist.Contains(x.OrderMasterID) && x.CancelStatus == 0)
                                        .OrderBy(c => c.OrderMasterID)
                                        .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();

                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderNoListForClose/{buyerid}")]
        public IActionResult GetOrderNoListForClose(long buyerid)
        {
            try
            {
                var orderidlist = _context.OrderSheetClose.Select(x => x.OrderMasterID).ToList();
                object ordernolist;
                ordernolist = _context.SaleOrderMaster.Where(x => x.BuyerId == buyerid && !orderidlist.Contains(x.OrderMasterID) && x.CancelStatus == 0)
                                        .OrderBy(c => c.OrderMasterID)
                                        .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo }).ToList();

                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetSaleOrderDetails/{id}")]
        //public IActionResult GetSaleOrderDetails(long id)
        //{
        //    try
        //    {
        //        var SO = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == id)
        //                                .OrderByDescending(x => x.OrderMasterID);
        //        return Ok(SO);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetSaleOrderDetails/{id}")]
        public IActionResult GetSaleOrderDetails(long id)
        {
            try
            {
                var SO = _context.ViewBalanceOrderWithScanQty.Where(x => x.OrderMasterID == id)
                                        .OrderByDescending(x => x.OrderMasterID);
                return Ok(SO);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPost]
        //[Route("PostOrderSheetClose")]
        //public IActionResult PostOrderSheetClose([FromBody] OrderSheetClose value)
        //{
        //    try
        //    {
        //        long id = 0;
        //        var last = _context.OrderSheetClose.OrderBy(x => x.OrderSheetCloseId).LastOrDefault();
        //        id = (last == null ? 0 : last.OrderSheetCloseId) + 1;
        //        value.OrderSheetCloseId = id;
        //        _context.OrderSheetClose.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Record Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost("PostOrderSheetClose")]
        public async Task<IActionResult> PostOrderSheetClose([FromBody] OrderSheetClose value)
        {
            try
            {
                long id = 0;
                var last = _context.OrderSheetClose.OrderBy(x => x.OrderSheetCloseId).LastOrDefault();
                id = (last == null ? 0 : last.OrderSheetCloseId) + 1;
                value.OrderSheetCloseId = id;
                _context.OrderSheetClose.Add(value);
                _context.SaveChanges();
                // Call the Webhook Service
                var result = await _webhookService.SendOrderCloseToAllFactoriesAsync(value);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");

                // return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetViewSaleOrderSheetClose")]
        public IActionResult GetViewSaleOrderSheetClose([FromBody] OrderSearch _search)
        {
            try
            {
                //_UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                var BranchIds = _context.UserBranch.Where(x => x.UserId == _search.UserId).Select(x => x.BranchID).ToList();
                var BuyerIds = _context.BuyerBranch.Where(x => BranchIds.Contains(x.BranchID)).Select(x => x.BuyerId).ToList();
                IQueryable<ViewSaleOrderSheetClose> query = _context.ViewSaleOrderSheetClose;
                if (BuyerIds.Count > 0)
                    query = query.Where(x => BuyerIds.Contains(x.BuyerId));
                if (!string.IsNullOrEmpty(_search.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_search.OrderNo));

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.FactoryId > 0)
                    query = query.Where(x => x.FactoryId == _search.FactoryId);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.CloseDate >= (_search.OrderdateFrom) && x.CloseDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.CloseDate == (_search.OrderdateFrom));

                query = query.OrderByDescending(x => x.OrderSheetCloseId);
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


        [HttpDelete]
        [Route("DeleteOrderSheetClose/{id}")]
        public IActionResult DeleteOrderSheetClose(long id)
        {
            try
            {
                var existing = _context.OrderSheetClose
                     .Where(x => x.OrderSheetCloseId == id)
                     .SingleOrDefault();
                if (existing != null)
                {
                    _context.OrderSheetClose.Remove(existing);
                    _context.SaveChanges();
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

        #endregion

        [HttpPost]
        [Route("GetViewBalanceOrderForWP")]
        public IActionResult GetViewBalanceOrderForWP([FromBody] OrderSearch _search)
        {
            try
            {
                _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                var BranchIds = _context.UserBranch.Where(x => x.UserId == _UserTokenInfo.UserID).Select(x => x.BranchID).ToList();
                var BuyerIds = _context.BuyerBranch.Where(x => BranchIds.Contains(x.BranchID)).Select(x => x.BuyerId).ToList();
                IQueryable<ViewBalanceOrderForWP> query = _context.ViewBalanceOrderForWP.Where(x => x.BalanceQtyForWorkPlan > 0);
                if (BuyerIds.Count > 0)
                    query = query.Where(x => BuyerIds.Contains(x.BuyerId));
                if (!string.IsNullOrEmpty(_search.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_search.OrderNo));

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);

                if (_search.IsShoesOrder == 0)
                    query = query.Where(x => x.IsShoesOrder == _search.IsShoesOrder);

                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code));

                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate >= (_search.OrderdateFrom) && x.OrderDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate == (_search.OrderdateFrom));

                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
                    query = query.Where(x => x.DeliveryDate >= (_search.DeliveryDateFrom) && x.DeliveryDate <= _search.DeliveryDateTo);
                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
                    query = query.Where(x => x.DeliveryDate == (_search.DeliveryDateFrom));
                query = query.OrderBy(x => x.OrderMasterID).ThenBy(x => x.SNo);
                var result = query.ToList();
                //int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                //int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                //int recordsTotal = 0;

                //recordsTotal = query.Count();
                //var record = query.Skip(skip).Take(pageSize).ToList();
                //var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("BalanceOrderForDispatchReport")]
        public IActionResult BalanceOrderForDispatchReport([FromBody] OrderSearch _search)
        {
            try
            {
                _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                var BranchIds = _context.UserBranch.Where(x => x.UserId == _UserTokenInfo.UserID).Select(x => x.BranchID).ToList();
                var BuyerIds = _context.BuyerBranch.Where(x => BranchIds.Contains(x.BranchID)).Select(x => x.BuyerId).ToList();
                IQueryable<ViewBalanceOrderForDispatchReport> query = _context.ViewBalanceOrderForDispatchReport.Where(x => x.BalanceQtyForPacking > 0);
                if (BuyerIds.Count > 0)
                    query = query.Where(x => BuyerIds.Contains(x.BuyerId));
                if (!string.IsNullOrEmpty(_search.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_search.OrderNo));

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);

                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code));

                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate >= (_search.OrderdateFrom) && x.OrderDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate == (_search.OrderdateFrom));

                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 1)
                    query = query.Where(x => x.DeliveryDate >= (_search.DeliveryDateFrom) && x.DeliveryDate <= _search.DeliveryDateTo);
                if (_search.ChkDeliveryDateFromInt == 1 && _search.ChkDeliveryDateToInt == 0)
                    query = query.Where(x => x.DeliveryDate == (_search.DeliveryDateFrom));

                query = query.OrderBy(x => x.BuyerCode).ThenBy(x => x.DeliveryDate);
                var record = query.ToList();
                //int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                //int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                //int recordsTotal = 0;

                //recordsTotal = query.Count();
                //var record = query.Skip(skip).Take(pageSize).ToList();
                //var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderNoListWithBuyer")]
        public IActionResult GetOrderNoListWithBuyer()
        {
            try
            {

                object ordernolist;
                ordernolist = _context.ViewOrderNoWithBuyer
                                        .OrderBy(c => c.BuyerCode)
                                        .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNoWithBuyer }).ToList();
                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("SaleOrderMasterList")]
        public IActionResult SaleOrderMasterList([FromBody] OrderSearch _search)
        {
            try
            {
                IQueryable<ViewSaleOrder> query = _context.ViewSaleOrder;

                if (!string.IsNullOrEmpty(_search.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_search.OrderNo));

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);


                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 1)
                    query = query.Where(x => x.OrderDate >= (_search.OrderdateFrom) && x.OrderDate <= _search.OrderDateTo);
                if (_search.ChkOrderDateFromInt == 1 && _search.ChkOrderDateToInt == 0)
                    query = query.Where(x => x.OrderDate == (_search.OrderdateFrom));

                if (_search.FactoryId > 0)
                    query = query.Where(x => x.FactoryId == _search.FactoryId);

                if (_search.OrderApprovedStatusId == 0 || _search.OrderApprovedStatusId == 1)
                    query = query.Where(x => x.IsApproved == _search.OrderApprovedStatusId);

                if (_search.ChkOrderApprovedDateFromInt == 1 && _search.ChkOrderApprovedDateToInt == 1)
                    query = query.Where(x => x.ApprovedDate.Date >= (_search.OrderApprovedDateFrom) && x.ApprovedDate.Date <= _search.OrderApprovedDateTo && x.IsApproved == 1);
                if (_search.ChkOrderApprovedDateFromInt == 1 && _search.ChkOrderApprovedDateToInt == 0)
                    query = query.Where(x => x.ApprovedDate.Date == (_search.OrderApprovedDateFrom) && x.IsApproved == 1);

                query = query.OrderByDescending(x => x.OrderMasterID);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).OrderByDescending(x => x.OrderMasterID).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetNewOrderNo")]
        public IActionResult GetNewOrderNo([FromBody] SaleOrderMaster _oSaleOrderMaster)
        {
            SaleOrderMaster _SaleOrderMaster = new SaleOrderMaster();
            _SaleOrderMaster = NewOrderNo(_oSaleOrderMaster);
            return Ok(_SaleOrderMaster);
        }

        public SaleOrderMaster NewOrderNo(SaleOrderMaster _oSaleOrderMaster)
        {
            SaleOrderMaster _lastSaleOrderMaster = new SaleOrderMaster();
            SaleOrderMaster _ReturnSaleOrderMaster = new SaleOrderMaster();
            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oSaleOrderMaster.OrderDate));
                //_lastSaleOrderMaster = _context.SaleOrderMaster.Where(x => x.SessionYear == session).OrderBy(x => x.OrderDate).LastOrDefault();
                //DateTime LastDateOfOrder_AgainstSession = (_lastSaleOrderMaster == null ? DateTime.Now.Date : _lastSaleOrderMaster.OrderDate);

                int SerialNo = 0;
                SaleOrderMaster lastOrderSerial = _context.SaleOrderMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                SerialNo = (lastOrderSerial == null ? 0 : lastOrderSerial.SNo) + 1;

                String OrderNo = "SO/" + session + "/";

                switch (3)
                {
                    case 3:
                        OrderNo += string.Format("{0:000}", SerialNo);
                        break;
                    default:
                }
                _ReturnSaleOrderMaster.OrderNo = OrderNo;
                _ReturnSaleOrderMaster.SNo = SerialNo;
                _ReturnSaleOrderMaster.SessionYear = session;
            }
            catch (Exception ex)
            {

            }
            return _ReturnSaleOrderMaster;
        }

        [HttpPut]
        [Route("PutApprovedStatus")]
        //public IActionResult PutApprovedStatus([FromBody] SaleOrderMaster value)
        public async Task<IActionResult> PutApprovedStatus([FromBody] SaleOrderMaster value)
        {
            try
            {
                var existingOrder = _context.SaleOrderMaster.Find(value.OrderMasterID);
                if (existingOrder != null)
                {
                    existingOrder.IsApproved = value.IsApproved;
                    existingOrder.ApprovedBy = value.ApprovedBy;
                    existingOrder.ApprovedDate = value.ApprovedDate;
                    _context.SaleOrderMaster.Update(existingOrder);
                    _context.SaveChanges();

                    SaleOrderMaster _oSaleOrderMaster = new SaleOrderMaster();
                    _oSaleOrderMaster = _context.SaleOrderMaster.Include(x => x.SaleOrderChild).SingleOrDefault(x => x.OrderMasterID == value.OrderMasterID);
                    // Call the Webhook Service
                    var result = await _webhookService.SendOrderToAllFactoriesAsync(_oSaleOrderMaster);

                    return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                }
                else
                {
                    return Ok("Record Not Found");
                }
                //return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("OrderListForApproval")]
        //public IActionResult OrderListForApproval()
        //{
        //    try
        //    {
        //        List<ViewSaleOrder> _lstViewSaleOrder = new List<ViewSaleOrder>();
        //        _lstViewSaleOrder = _context.ViewSaleOrder.Where(x => x.IsApproved == 0 && x.CancelStatus == 0)
        //                                .OrderByDescending(x => x.OrderMasterID).ToList();
        //        return Ok(_lstViewSaleOrder);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("OrderListForApproval")]
        public IActionResult OrderListForApproval([FromBody] OrderSearch _search)
        {
            try
            {
                IQueryable<ViewSaleOrder> query = _context.ViewSaleOrder.Where(x => x.IsApproved == 0 && x.CancelStatus == 0);
                if (_search.FactoryId > 0)
                    query = query = query.Where(x => x.FactoryId == _search.FactoryId);
                query = query.OrderByDescending(x => x.OrderMasterID);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("OrderStockReservation/{OrderId}")]
        public IActionResult OrderStockReservation(long OrderId)
        {
            try
            {
                List<ViewSaleOrderDetails> _lstViewSaleOrderDetails = new List<ViewSaleOrderDetails>();
                _lstViewSaleOrderDetails = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == OrderId)
                                        .OrderByDescending(x => x.OrderChildID).ToList();
                return Ok(_lstViewSaleOrderDetails);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("PostOrderStockReservation")]
        public IActionResult Post([FromBody] OrderStockReservationMaster value)
        {
            try
            {
                long ReservationMasterId = 0;
                var lastOrderStock = _context.OrderStockReservationMaster.OrderBy(x => x.ReservationMasterId).LastOrDefault();
                ReservationMasterId = (lastOrderStock == null ? 0 : lastOrderStock.ReservationMasterId) + 1;
                value.ReservationMasterId = ReservationMasterId;

                long ReservationChildId = 0;
                var lastOrderStockChild = _context.OrderStockReservationChild.OrderBy(x => x.ReservationChildId).LastOrDefault();
                ReservationChildId = (lastOrderStockChild == null ? 0 : lastOrderStockChild.ReservationChildId) + 1;
                foreach (var onerecord in value.OrderStockReservationChild)
                {
                    onerecord.ReservationMasterId = ReservationMasterId;
                    onerecord.ReservationChildId = ReservationChildId;
                    ReservationChildId++;
                }
                _context.OrderStockReservationMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("UnreserveStock/{orderid}/{fitemid}/{buyerid}")]
        public IActionResult UnreserveStock(int orderid, int fitemid, int buyerid)
        {
            try
            {
                if (orderid > 0 && fitemid > 0 && buyerid > 0)
                {
                    var existingreservestock = _context.OrderStockReservationMaster
                        .Where(x => x.OrderId == orderid && x.BuyerId == buyerid)
                        .Select(x => x.ReservationMasterId)
                        .ToList();
                    var existingreservestockchild = _context.OrderStockReservationChild
                        .Where(x => existingreservestock.Contains(x.ReservationMasterId) && x.ProductId == fitemid)
                        .ToList();

                    // Remove child records if they exist
                    if (existingreservestockchild != null)
                    {
                        _context.OrderStockReservationChild.RemoveRange(existingreservestockchild);
                    }

                    // Remove the master records
                    var masterRecordsToDelete = _context.OrderStockReservationMaster
                        .Where(x => existingreservestock.Contains(x.ReservationMasterId))
                        .ToList();

                    if (masterRecordsToDelete != null)
                    {
                        _context.OrderStockReservationMaster.RemoveRange(masterRecordsToDelete);
                    }
                    _context.SaveChanges();
                    return Ok("Unreserved Stock");
                }
                else
                {
                    return Ok("Data Not Found");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("BalanceOrderForProduction")]
        public IActionResult BalanceOrderForProduction([FromBody] OrderSearch _search)
        {
            try
            {
                IQueryable<ViewBalanceOrderForProduction> query = _context.ViewBalanceOrderForProduction.Where(x => x.Planned > 0 && x.OrderSheetCloseId == 0 && x.CancelStatus == 0);
                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.OrderId > 0)
                    query = query.Where(x => x.OrderMasterID == _search.OrderId);
                if (_search.MasterFinishId > 0)
                    query = query.Where(x => x.MasterFinishId == _search.MasterFinishId);
                if (_search.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _search.ThicknessId);
                if (_search.ProductId > 0)
                    query = query.Where(x => x.FitemId == _search.ProductId);
                if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                    query = query.Where(x => x.ItemCode == _search.MasterCode);
                query = query.OrderBy(x => x.OrderNo).ThenBy(x => x.BuyerName);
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
        //[Route("BalanceOrderForProduction")]
        //public async Task<IActionResult> BalanceOrderForProductionAsync([FromBody] OrderSearch _search)
        //{
        //    try
        //    {
        //        IQueryable<ViewBalanceOrderForProduction> query = _context.ViewBalanceOrderForProduction;
        //        if (_search.OrderId > 0)
        //            query = query.Where(x => x.OrderMasterID == _search.OrderId);
        //        if (_search.BuyerId > 0)
        //            query = query.Where(x => x.BuyerId == _search.BuyerId);               
        //        query = query.OrderBy(x => x.OrderNo).ThenBy(x=>x.BuyerName);
        //        var record = await query.ToListAsync();

        //        return Ok(record);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        #region Order Priority
        public long GetNewOrderProductionPriorityId()
        {

            long OrderProductionPriorityId = 0;
            var last = _context.OrderProductionPriority.OrderBy(x => x.OrderProductionPriorityId).LastOrDefault();
            OrderProductionPriorityId = (last == null ? 0 : last.OrderProductionPriorityId) + 1;
            return OrderProductionPriorityId;
        }



        [HttpPost]
        [Route("PostOrderProduction")]
        public IActionResult PostOrderProduction([FromBody] OrderProductionPriority value)
        {
            try
            {
                long OrderProductionPriorityId = GetNewOrderProductionPriorityId();
                value.OrderProductionPriorityId = OrderProductionPriorityId;

                _context.OrderProductionPriority.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("OrderProductionList")]
        public IActionResult OrderProductionList([FromBody] OrderSearch _search)
        {
            try
            {
                IQueryable<ViewOrderProductionPriority> query = _context.ViewOrderProductionPriority;

                if (_search.OrderProductionPriorityId > 0)
                    query = query.Where(x => x.OrderProductionPriorityId == _search.OrderProductionPriorityId);
                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.OrderMasterID > 0)
                    query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);
                if (!string.IsNullOrEmpty(_search.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_search.OrderNo));

                if (_search.ChkOrderProductionPriorityDateFromInt == 1 && _search.ChkOrderProductionPriorityDateToInt == 1)
                    query = query.Where(x => x.OrderProductionPriorityDate >= (_search.OrderProductionPriorityDateFrom) && x.OrderProductionPriorityDate <= _search.OrderProductionPriorityDateTo);
                if (_search.ChkOrderProductionPriorityDateFromInt == 1 && _search.ChkOrderProductionPriorityDateToInt == 0)
                    query = query.Where(x => x.OrderProductionPriorityDate == (_search.OrderProductionPriorityDateFrom));

                query = query.OrderBy(x => x.Priority);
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

        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {
                return Ok(_context.OrderProductionPriority.Where(x => x.OrderProductionPriorityId == id).FirstOrDefault());

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [Route("ViewProductionPriority/{OrderProductionPriorityId}")]
        public IActionResult ViewProductionPriority(long OrderProductionPriorityId)
        {
            try
            {

                var blowing = _context.ViewOrderProductionPriority.Where(x => x.OrderProductionPriorityId == OrderProductionPriorityId)
                                    .OrderByDescending(x => x.OrderProductionPriorityId).FirstOrDefault();
                return Ok(blowing);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        [Route("{PutOrderProduction}")]
        public IActionResult PutOrderProduction([FromBody] OrderProductionPriority value)
        {
            try
            {
                var existingOrder = _context.OrderProductionPriority.Find(value.OrderProductionPriorityId);
                if (existingOrder == null)
                {
                    return Ok("Not Found");
                }
                existingOrder.OrderProductionPriorityDate = value.OrderProductionPriorityDate;
                existingOrder.BuyerId = value.BuyerId;
                existingOrder.OrderMasterID = value.OrderMasterID;
                existingOrder.Priority = value.Priority;


                _context.OrderProductionPriority.Update(existingOrder);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }



        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existing = _context.OrderProductionPriority.Where(x => x.OrderProductionPriorityId == id).FirstOrDefault<OrderProductionPriority>();
                if (existing != null)
                {
                    _context.OrderProductionPriority.Remove(existing);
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
        [Route("OrderProductionPriorityList/{id}")]
        public IActionResult OrderProductionPriorityList(long id)
        {
            try
            {
                return Ok((_context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == id)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpGet]
        [Route("GetOrderProductionNoList/{buyerid}")]
        public IActionResult GetOrderProductionNoList(long buyerid)
        {
            try
            {
                var orderid = _context.OrderProductionPriority.Where(x => x.BuyerId == buyerid).Select(x => x.OrderMasterID).ToList();
                var ordernolist = _context.SaleOrderMaster.Where(x => x.BuyerId == buyerid && x.IsApproved == 1 && !orderid.Contains(x.OrderMasterID) && x.CancelStatus == 0)
                                .OrderBy(x => x.OrderNo)
                                .Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo })
                                .ToList();

                return Ok(ordernolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        #endregion

        //[HttpPost]
        //[Route("OrderVsStocks")]
        //public IActionResult OrderVsStocks([FromBody] OrderSearch _search)
        //{
        //    try
        //    {
        //        IQueryable<ViewBalanceOrderWithStock> query = _context.ViewBalanceOrderWithStock;

        //        //if (_search.OrderMasterID > 0)
        //        //    query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);

        //        if (_search.ProductId > 0)
        //            query = query.Where(x => x.FitemId == _search.ProductId);

        //        //if (!string.IsNullOrEmpty(_search.Code))
        //        //    query = query.Where(x => x.Code.Contains(_search.Code));

        //        query = query.OrderByDescending(x => x.Code);
        //        int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
        //        int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
        //        int recordsTotal = 0;

        //        recordsTotal = query.Count();
        //        var record = query.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        //[HttpPost]
        //[Route("OrderVsStocks")]
        //public IActionResult OrderVsStocks([FromBody] OrderSearch _search)
        //{
        //    try
        //    {
        //        IQueryable<ViewBalanceOrderWithStock> query = _context.ViewBalanceOrderWithStock;

        //        //if (_search.OrderMasterID > 0)
        //        //    query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);

        //        //add archi

        //        if (_search.FItemCategory_ID > 0)
        //            query = query.Where(x => x.ProductCategoryID == _search.FItemCategory_ID);
        //        if (_search.FItemSubCategory_ID > 0)
        //            query = query.Where(x => x.ProductSubCategoryID == _search.FItemSubCategory_ID);
        //        if (_search.ProductId > 0)
        //            query = query.Where(x => x.FitemId == _search.ProductId);

        //        //if (!string.IsNullOrEmpty(_search.Code))
        //        //    query = query.Where(x => x.Code.Contains(_search.Code));

        //        if (_search.ThicknessId > 0)
        //            query = query.Where(x => x.ThicknessId == _search.ThicknessId);
        //        if (_search.FinishId > 0)
        //            query = query.Where(x => x.FinishId == _search.FinishId);
        //        if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
        //            query = query.Where(x => x.ItemCode == _search.MasterCode);
        //        if (_search.Color > 0)
        //            query = query.Where(x => x.Color == _search.Color);
        //        query = query.OrderBy(x => x.NumericItemCode);
        //        int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
        //        int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
        //        int recordsTotal = 0;

        //        recordsTotal = query.Count();
        //        var record = query.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpPost]
        [Route("OrderVsStocks")]
        public async Task<IActionResult> OrderVsStocks([FromBody] OrderSearch _osearch)
        {
            var parameters = new List<SqlParameter>
            {
                // Adding parameters based on the filters
                new SqlParameter("@ProductCategoryID", _osearch.FItemCategory_ID > 0 ? (object)_osearch.FItemCategory_ID : DBNull.Value),
                new SqlParameter("@ProductSubCategoryID", _osearch.FItemSubCategory_ID > 0 ? (object)_osearch.FItemSubCategory_ID : DBNull.Value),
                new SqlParameter("@FitemId", _osearch.ProductId > 0 ? (object)_osearch.ProductId : DBNull.Value),
                new SqlParameter("@ThicknessId", _osearch.ThicknessId > 0 ? (object)_osearch.ThicknessId : DBNull.Value),
                new SqlParameter("@FinishId", _osearch.FinishId > 0 ? (object)_osearch.FinishId : DBNull.Value),
                new SqlParameter("@ItemCode",!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --" ? (object)_osearch.MasterCode : DBNull.Value),
                new SqlParameter("@Color", _osearch.Color > 0 ? (object)_osearch.Color : DBNull.Value)
            };

            // Log the parameters
            Console.WriteLine("Executing SQL Query: EXEC usp_GetBalanceOrderWithStock");
            foreach (var param in parameters)
            {
                Console.WriteLine($"{param.ParameterName}: {param.Value}");
            }

            try
            {
                // Call the stored procedure using FromSqlRaw and map the result to your ViewProductStock model
                var records = await _context.ViewBalanceOrderWithStock
                    .FromSqlRaw("EXEC usp_GetBalanceOrderWithStock @ProductCategoryID, @ProductSubCategoryID, @FitemId, @ThicknessId, @FinishId, @ItemCode,@Color",
                        parameters.ToArray())
                    .ToListAsync();

                //var jsonData = new { data = records };
                //return Ok(jsonData);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = records.Count;

                var paginatedRecords = records.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = records };
                return Ok(jsonData);
            }           
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        //[HttpPost]
        //[Route("BalanceOrderForDispatch")]
        //public IActionResult BalanceOrderForDispatch([FromBody] OrderSearch _search)
        //{
        //    try
        //    {
        //        IQueryable<ViewBalanceOrderWithScanQty> query = _context.ViewBalanceOrderWithScanQty;
        //        if (_search.BuyerId > 0)
        //            query = query.Where(x => x.BuyerId == _search.BuyerId);
        //        if (_search.FitemId > 0)
        //            query = query.Where(x => x.FitemId == _search.FitemId);
        //        if (_search.OrderMasterID > 0)
        //            query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);

        //        if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
        //            query = query.Where(x => x.MasterCode.Contains(_search.MasterCode));

        //        if (!string.IsNullOrEmpty(_search.MasterFinish) && _search.MasterFinish != "-- Select --")
        //            query = query.Where(x => x.MasterFinish.Contains(_search.MasterFinish));

        //        query = query.OrderBy(x => x.OrderNo);
        //        //int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
        //        //int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
        //        //int recordsTotal = 0;

        //        //recordsTotal = query.Count();
        //        //var record = query.Skip(skip).Take(pageSize).ToList();
        //        //var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        var record = query.ToList();
        //        return Ok(record);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("BalanceOrderForDispatch")]
        public async Task<IActionResult> BalanceOrderForDispatch([FromBody] OrderSearch _search)
        {
            try
            {
                var closedorder = _context.OrderSheetClose.Select(x => x.OrderMasterID).ToList();
                IQueryable<ViewBalanceOrderWithScanQty> query = _context.ViewBalanceOrderWithScanQty;

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (_search.OrderMasterID > 0)
                    query = query.Where(x => x.OrderMasterID == _search.OrderMasterID);

                if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode.Contains(_search.MasterCode));

                if (!string.IsNullOrEmpty(_search.MasterFinish) && _search.MasterFinish != "-- Select --")
                    query = query.Where(x => x.MasterFinish.Contains(_search.MasterFinish));

                query = query.OrderBy(x => x.OrderNo);

                var record = await query.ToListAsync();

                return Ok(record);
            }
            catch (Exception ex)
            {
                // Log the exception for more information
                return Ok(ex.InnerException?.Message ?? ex.Message); // Send more informative error
            }
        }

        [HttpPost]
        [Route("UpdateScanQty")]
        public IActionResult UpdateScanQty([FromBody] DispatchChild value)
        {
            try
            {
                int orderqty = 0;
                int BalanceToDispatch = 0;
                int StockBalance = 0;
                var orderCheck = _context.ViewBalanceOrderWithScanQty.FirstOrDefault(x => x.OrderMasterID == value.OrderMasterId && x.FitemId == value.ProductId);
                if (orderCheck == null)
                {
                    return Ok(new { StatusCode = 400, message = $"Order not found for this Item " });
                }
                orderqty = Convert.ToInt32(Math.Ceiling(orderCheck.OrderQty + (orderCheck.OrderQty * .05)));
                if (value.Quantity > orderqty)//200(Dispatch qty) > 100 (order qty - Total Scan Qty)
                {
                    return Ok(new { StatusCode = 400, message = $"Quantity should be less than order qty " });
                }
                StockBalance = value.Quantity - orderCheck.ScanQty;

                //if (value.Quantity > orderCheck.CurrentStock )
                if (StockBalance > orderCheck.CurrentStock)
                {
                    return Ok(new { StatusCode = 400, message = $"Quantity should be greater than current stock " });
                }

                var existingDispatch = _context.DispatchChild.Where(x => x.OrderMasterId == value.OrderMasterId && x.ProductId == value.ProductId).OrderBy(x => x.DispatchChildId).LastOrDefault();
                if (existingDispatch != null)
                {
                    existingDispatch.Quantity = value.Quantity;
                    _context.DispatchChild.Update(existingDispatch);
                    _context.SaveChanges();
                    return Ok(new { StatusCode = 200, message = $"Record Updated" });
                }
                else
                {
                    return Ok(new { StatusCode = 400, message = $"Dispatch Not Found" });
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpDelete]
        //[Route("DeleteSaleOrder/{id}/{userid}")]
        //public IActionResult DeleteSaleOrder(int id, int userid)
        //{
        //    try
        //    {
        //        var existingSaleOrder = _context.SaleOrderMaster.FirstOrDefault(x => x.OrderMasterID == id);
        //        if (existingSaleOrder == null)
        //            return Ok(new { message = "Sale Order not found." });


        //        if (existingSaleOrder.IsApproved == 1 || _context.DispatchChild.Any(x => x.OrderMasterId == id))
        //            return Ok("You can't delete this order because it is approved or dispatched");
        //        _context.SaleOrderDeleteLog.Add(new SaleOrderDeleteLog
        //        {
        //            OrderMasterID = id,
        //            BuyerId = existingSaleOrder.BuyerId,
        //            TotalQty = existingSaleOrder.TotalQty,
        //            SaleOrderDeleteDateTime = DateTime.Now,
        //            UserID = userid
        //        });

        //        var saleOrderChildren = _context.SaleOrderChild.Where(x => x.OrderMasterID == id).ToList();

        //        foreach (var child in saleOrderChildren)
        //        {
        //            _context.SaleOrderChild.Remove(child);
        //        }
        //        _context.SaleOrderMaster.Remove(existingSaleOrder);
        //        _context.SaveChanges();

        //        return Ok("Record Deleted");
        //    }
        //    catch (Exception ex)
        //    {

        //        return Ok(new { message = ex.Message });
        //    }
        //}


        [HttpDelete]
        [Route("Delete/{id}/{userid}")]
        public IActionResult Delete(int id, int userid)
        {
            try
            {
                var existingSaleOrder = _context.SaleOrderMaster.FirstOrDefault(x => x.OrderMasterID == id);
                //var ValidateOrder = ValidateOrderApproval(id);
                //if (ValidateOrder != null)
                //    return ValidateOrder;
                if (existingSaleOrder == null)
                    return Ok(new { message = "Sale Order not found." });

                if (existingSaleOrder.IsApproved == 1)
                    return Ok("You can't delete this order because it is approved");

                _context.DelLog_SaleOrderMaster.Add(new DelLog_SaleOrderMaster
                {
                    OrderMasterID = id,
                    BuyerId = existingSaleOrder.BuyerId,
                    TotalQty = existingSaleOrder.TotalQty,
                    SaleOrderDeleteDateTime = DateTime.Now,
                    UserID = userid
                });
                var saleOrderChildren = _context.SaleOrderChild.Where(x => x.OrderMasterID == id).ToList();

                foreach (var child in saleOrderChildren)
                {
                    _context.SaleOrderChild.Remove(child);
                }
                _context.SaleOrderMaster.Remove(existingSaleOrder);
                _context.SaveChanges();

                return Ok("Record Deleted");
            }
            catch (Exception ex)
            {
                return Ok(new { message = ex.Message });
            }
        }
        [HttpPut]
        [Route("UpdateOrderChild")]
        public IActionResult UpdateOrderChild([FromBody] SaleOrderChild value)
        {
            try
            {
                if (value != null)
                {
                    var existingSaleOrderMaster = _context.SaleOrderMaster.FirstOrDefault(x => x.OrderMasterID == value.OrderMasterID);
                    var ValidateOrder = ValidateOrderApproval(value.OrderMasterID);
                    if (ValidateOrder != null)
                        return ValidateOrder;
                    //if (existingSaleOrderMaster.IsApproved == 1)
                    //    return Ok(new { StatusCode = "201", message = "You can't delete this order because it is approved" });
                    var existingOrder = _context.SaleOrderChild.SingleOrDefault(x => x.OrderMasterID == value.OrderMasterID && x.OrderChildID == value.OrderChildID);

                    long OrderChildID = value.OrderChildID > 0 ? value.OrderChildID : GetNextOrderChildID();
                    if (existingOrder == null)
                    {
                        value.OrderChildID = OrderChildID;
                        _context.SaleOrderChild.Add(value);
                    }
                    else
                    {
                        existingOrder.Qty = value.Qty;
                        existingOrder.Price = value.Price;
                        existingOrder.Amount = value.Amount;
                        existingOrder.IGSTPer = value.IGSTPer;
                        existingOrder.IGSTAmt = value.IGSTAmt;
                        existingOrder.CGSTPer = value.CGSTPer;
                        existingOrder.CGSTAmt = value.CGSTAmt;
                        existingOrder.SGSTPer = value.SGSTPer;
                        existingOrder.SGSTAmt = value.SGSTAmt;
                        existingOrder.AmtAfterTax = value.AmtAfterTax;
                        existingOrder.DiscountPerSheet = value.DiscountPerSheet;
                        //existingOrder.SNo = value.SNo;
                        existingOrder.TaxExcludedOrIncluded = value.TaxExcludedOrIncluded;
                        if (value.OrderChildRemark == "") { existingOrder.OrderChildRemark = "-"; }
                        else { existingOrder.OrderChildRemark = value.OrderChildRemark; }
                        existingOrder.TaxId = value.TaxId;
                        _context.SaleOrderChild.Update(existingOrder);
                    }
                    _context.SaveChanges();
                    return Ok(new { StatusCode = 200, message = "Record Updated Successfully", orderid = value.OrderMasterID });
                }
                else
                {
                    return Ok(new { StatusCode = 404, message = "Record Not Submitted", orderid = 0 });
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpDelete]
        [Route("DeleteSaleOrderChild/{ordermasterid}/{orderchildid}")]
        public IActionResult DeleteSaleOrderChild(int ordermasterid, int orderchildid)
        {
            try
            {
                var existingSaleOrderMaster = _context.SaleOrderMaster.FirstOrDefault(x => x.OrderMasterID == ordermasterid);
                var existingSaleOrderChild = _context.SaleOrderChild.FirstOrDefault(x => x.OrderChildID == orderchildid);
                //if (existingSaleOrderMaster == null)
                //    return Ok(new { StatusCode = "404", message = "Record Not Found" });

                //if (existingSaleOrderMaster.IsApproved == 1)
                //    return Ok(new { StatusCode = "201", message = "You can't delete this order because it is approved"});
                var ValidateOrder = ValidateOrderApproval(ordermasterid);
                if (ValidateOrder != null)
                    return ValidateOrder;
                _context.SaleOrderChild.Remove(existingSaleOrderChild);
                var saleOrderChild = _context.SaleOrderChild.Where(x => x.OrderMasterID == ordermasterid).ToList();
                if (saleOrderChild.Count == 1)
                {
                    _context.SaleOrderMaster.Remove(existingSaleOrderMaster);
                }
                _context.SaveChanges();
                return Ok(new { StatusCode = 200, message = "Sale Order Deleted Successfully", orderid = ordermasterid });
            }
            catch (Exception ex)
            {
                return Ok(new { message = ex.Message });
            }
        }

        private IActionResult ValidateOrderApproval(long ordermasterid)
        {
            var existingSaleOrderMaster = _context.SaleOrderMaster.FirstOrDefault(x => x.OrderMasterID == ordermasterid);
            if (existingSaleOrderMaster == null)
                return Ok(new { StatusCode = 404, message = "Order not found.", orderid = ordermasterid });

            if (existingSaleOrderMaster.IsApproved == 1)
                return Ok(new { StatusCode = 201, message = "You can't perform this action because the order is approved." });

            return null;
        }
        [HttpGet]
        [Route("GetOrderListForPrdPlan")]
        public IActionResult GetOrderListForPrdPlan()
        {
            try
            {
                var ordernolistforprdplan = _context.ViewBalanceOrderForProduction
                    .Where(x => x.OrderSheetCloseId == 0 && x.CancelStatus == 0).OrderBy(c => c.OrderNo).Select(x => new { Id = x.OrderMasterID, Value = x.OrderNo })
                    .Distinct();
                return Ok(ordernolistforprdplan);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostOrderChild")]
        public IActionResult PostOrderChild([FromBody] SaleOrderChild value)
        {
            try
            {
                value.OrderChildID = GetNextOrderChildID();
                _context.SaleOrderChild.Add(value);
                _context.SaveChanges();
                return Ok(new { StatusCode = "200", message = "Record Save", orderid = value.OrderMasterID, OrderChildId = value.OrderChildID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPut]
        //[Route("UpdateSaleOrderMaster")]
        //public IActionResult UpdateSaleOrderMaster([FromBody] SaleOrderMaster value)
        //{
        //    try
        //    {
        //        var existingOrderMaster = _context.SaleOrderMaster.Find(value.OrderMasterID);
        //        existingOrderMaster.BranchId = value.BranchId;
        //        existingOrderMaster.BuyerId = value.BuyerId;
        //        existingOrderMaster.VoucherNo = value.VoucherNo;
        //        existingOrderMaster.RefrenceNo = value.RefrenceNo;
        //        existingOrderMaster.ValidUPTo = value.ValidUPTo;
        //        existingOrderMaster.Consignee = value.Consignee;
        //        existingOrderMaster.OrderDate = value.OrderDate;
        //        existingOrderMaster.TYPE = value.TYPE;
        //        existingOrderMaster.CreditDays = value.CreditDays;
        //        existingOrderMaster.TermsAndConditions = value.TermsAndConditions;
        //        existingOrderMaster.Remark = value.Remark;
        //        existingOrderMaster.TotalIGST = value.TotalIGST;
        //        existingOrderMaster.TotalCGST = value.TotalCGST;
        //        existingOrderMaster.TotalSGST = value.TotalSGST;
        //        existingOrderMaster.AMTWords = value.AMTWords;
        //        existingOrderMaster.TotalQty = value.TotalQty;
        //        existingOrderMaster.RMTotal = value.RMTotal;
        //        existingOrderMaster.TaxAmount = value.TaxAmount;
        //        existingOrderMaster.TotalAmtAfterTax = value.TotalAmtAfterTax;
        //        existingOrderMaster.SH = value.SH;
        //        existingOrderMaster.Freight = value.Freight;
        //        existingOrderMaster.Other = value.Other;
        //        existingOrderMaster.TaxId = value.TaxId;
        //        existingOrderMaster.RoundOff = value.RoundOff;
        //        existingOrderMaster.NetAmount = value.NetAmount;
        //        existingOrderMaster.TotalAmount = value.TotalAmount;
        //        existingOrderMaster.FreightTaxId = value.FreightTaxId;
        //        existingOrderMaster.FreightTaxPer = value.FreightTaxPer;
        //        existingOrderMaster.AfterTaxFreightAmt = value.AfterTaxFreightAmt;
        //        existingOrderMaster.FactoryId = value.FactoryId;
        //        _context.SaleOrderMaster.Update(existingOrderMaster);
        //        _context.SaveChanges();
        //        return Ok(new { StatusCode = "200", message = "Record Save", orderid = value.OrderMasterID });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPut]
        [Route("UpdateSaleOrderMaster")]
        //public IActionResult UpdateSaleOrderMaster([FromBody] SaleOrderMaster value)
        public async Task<IActionResult> UpdateSaleOrderMaster([FromBody] SaleOrderMaster value)
        {
            try
            {
                var existingOrderMaster = _context.SaleOrderMaster.Find(value.OrderMasterID);
                existingOrderMaster.BranchId = value.BranchId;
                existingOrderMaster.BuyerId = value.BuyerId;
                existingOrderMaster.VoucherNo = value.VoucherNo;
                existingOrderMaster.RefrenceNo = value.RefrenceNo;
                existingOrderMaster.ValidUPTo = value.ValidUPTo;
                existingOrderMaster.Consignee = value.Consignee;
                existingOrderMaster.OrderDate = value.OrderDate;
                existingOrderMaster.TYPE = value.TYPE;
                existingOrderMaster.CreditDays = value.CreditDays;
                existingOrderMaster.TermsAndConditions = value.TermsAndConditions;
                existingOrderMaster.Remark = value.Remark;
                existingOrderMaster.TotalIGST = value.TotalIGST;
                existingOrderMaster.TotalCGST = value.TotalCGST;
                existingOrderMaster.TotalSGST = value.TotalSGST;
                existingOrderMaster.AMTWords = value.AMTWords;
                existingOrderMaster.TotalQty = value.TotalQty;
                existingOrderMaster.RMTotal = value.RMTotal;
                existingOrderMaster.TaxAmount = value.TaxAmount;
                existingOrderMaster.TotalAmtAfterTax = value.TotalAmtAfterTax;
                existingOrderMaster.SH = value.SH;
                existingOrderMaster.Freight = value.Freight;
                existingOrderMaster.Other = value.Other;
                existingOrderMaster.TaxId = value.TaxId;
                existingOrderMaster.RoundOff = value.RoundOff;
                existingOrderMaster.NetAmount = value.NetAmount;
                existingOrderMaster.TotalAmount = value.TotalAmount;
                existingOrderMaster.FreightTaxId = value.FreightTaxId;
                existingOrderMaster.FreightTaxPer = value.FreightTaxPer;
                existingOrderMaster.AfterTaxFreightAmt = value.AfterTaxFreightAmt;
                existingOrderMaster.FactoryId = value.FactoryId;
                _context.SaleOrderMaster.Update(existingOrderMaster);
                _context.SaveChanges();
                SaleOrderMaster _oSaleOrderMaster = new SaleOrderMaster();
                _oSaleOrderMaster = _context.SaleOrderMaster.Include(x => x.SaleOrderChild).SingleOrDefault(x => x.OrderMasterID == value.OrderMasterID);
                // Call the Webhook Service
                var result = await _webhookService.SendOrderToAllFactoriesAsync(_oSaleOrderMaster);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                string message = result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed";
                return Ok(new { StatusCode = "200", message = message, orderid = value.OrderMasterID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetFactoryList")]
        public IActionResult GetFactoryList()
        {
            try
            {
                var factorylist = _context.FactoryDetails.OrderBy(x => x.FactoryName).Select(x => new { Id = x.FactoryId, Value = x.FactoryName }).ToList();
                return Ok(factorylist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CancelOrder/{orderid}/{userid}")]
        public async Task<IActionResult> CancelOrder(long orderid, int userid, string remarks)
       // public IActionResult CancelOrder(long orderid, int userid, string remarks)
        {
            try
            {
                var existingOrder = _context.SaleOrderMaster.Find(orderid);
                if (existingOrder != null)
                {
                    //create order cancel log
                    var logEntry = new SaleOrderCancelLog
                    {
                        OrderId = orderid,
                        CancelDate = DateTime.Now,
                        CancelBy = userid
                    };
                    _context.SaleOrderCancelLog.Add(logEntry);
                    existingOrder.CancelStatus = 1;
                    existingOrder.CancelByUserId = userid;
                    existingOrder.CancelRemark = remarks;
                    existingOrder.CancelDate = DateTime.Now;
                    _context.SaleOrderMaster.Update(existingOrder);
                    _context.SaveChanges();
                    //return Ok("Order Cancelled Successfully!");
                    var result = await _webhookService.SendOrderCancelToAllFactoriesAsync(existingOrder);
                    return Ok(result ? "Order Cancelled and Transferred" : "Order Cancelled but Transfer Failed");

                }
                else
                {
                    return Ok("Record Not Found");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateSaleOrderRecord")]
        public IActionResult UpdateSaleOrderRecord([FromBody] SaleOrderMaster value)
        {
            try
            {
                if (value != null)
                {
                    var existingOrderMaster = _context.SaleOrderMaster.FirstOrDefault(x => x.OrderMasterID == value.OrderMasterID);
                    if (existingOrderMaster != null)
                    {
                        existingOrderMaster.BranchId = value.BranchId;
                        existingOrderMaster.BuyerId = value.BuyerId;
                        existingOrderMaster.VoucherNo = value.VoucherNo;
                        existingOrderMaster.RefrenceNo = value.RefrenceNo;
                        existingOrderMaster.ValidUPTo = value.ValidUPTo;
                        existingOrderMaster.Consignee = value.Consignee;
                        existingOrderMaster.OrderDate = value.OrderDate;
                        existingOrderMaster.TYPE = value.TYPE;
                        existingOrderMaster.CreditDays = value.CreditDays;
                        existingOrderMaster.TermsAndConditions = value.TermsAndConditions;
                        existingOrderMaster.Remark = value.Remark;
                        existingOrderMaster.TotalIGST = value.TotalIGST;
                        existingOrderMaster.TotalCGST = value.TotalCGST;
                        existingOrderMaster.TotalSGST = value.TotalSGST;
                        existingOrderMaster.AMTWords = value.AMTWords;
                        existingOrderMaster.TotalQty = value.TotalQty;
                        existingOrderMaster.RMTotal = value.RMTotal;
                        existingOrderMaster.TaxAmount = value.TaxAmount;
                        existingOrderMaster.TotalAmtAfterTax = value.TotalAmtAfterTax;
                        existingOrderMaster.SH = value.SH;
                        existingOrderMaster.Freight = value.Freight;
                        existingOrderMaster.Other = value.Other;
                        existingOrderMaster.TaxId = value.TaxId;
                        existingOrderMaster.RoundOff = value.RoundOff;
                        existingOrderMaster.NetAmount = value.NetAmount;
                        existingOrderMaster.TotalAmount = value.TotalAmount;
                        existingOrderMaster.FreightTaxId = value.FreightTaxId;
                        existingOrderMaster.FreightTaxPer = value.FreightTaxPer;
                        existingOrderMaster.AfterTaxFreightAmt = value.AfterTaxFreightAmt;
                        existingOrderMaster.FactoryId = value.FactoryId;
                        foreach (SaleOrderChild onechild in value.SaleOrderChild)
                        {
                            var existingOrder = _context.SaleOrderChild.FirstOrDefault(x => x.OrderChildID == onechild.OrderChildID);
                            if (existingOrder != null)
                            {
                                existingOrder.Qty = onechild.Qty;
                                existingOrder.Price = onechild.Price;
                                existingOrder.Amount = onechild.Amount;
                                existingOrder.IGSTPer = onechild.IGSTPer;
                                existingOrder.IGSTAmt = onechild.IGSTAmt;
                                existingOrder.CGSTPer = onechild.CGSTPer;
                                existingOrder.CGSTAmt = onechild.CGSTAmt;
                                existingOrder.SGSTPer = onechild.SGSTPer;
                                existingOrder.SGSTAmt = onechild.SGSTAmt;
                                existingOrder.AmtAfterTax = onechild.AmtAfterTax;
                                existingOrder.DiscountPerSheet = onechild.DiscountPerSheet;
                                existingOrder.TaxExcludedOrIncluded = onechild.TaxExcludedOrIncluded;
                                if (onechild.OrderChildRemark == "") { existingOrder.OrderChildRemark = "-"; }
                                else { existingOrder.OrderChildRemark = onechild.OrderChildRemark; }
                                existingOrder.TaxId = value.TaxId;
                                _context.SaleOrderChild.Update(existingOrder);
                                _context.SaveChanges();
                            }
                        }
                        _context.SaleOrderMaster.Update(existingOrderMaster);
                    }
                    _context.SaveChanges();
                }               
                return Ok(new { StatusCode = "200", message = "Record Save", orderid = value.OrderMasterID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetTax/{taxid}")]
        public IActionResult GetTax(int taxid)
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
       
    }
}