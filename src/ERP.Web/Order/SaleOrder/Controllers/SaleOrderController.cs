using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ProductPO.Models;
using ERP.Web.Areas.SaleOrder.Models;
using FastMember;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.SaleOrder.Controllers
{
    [AuthLogin]
    [Area("SaleOrder")]
    public class SaleOrderController : Controller
    {
        SaleOrderModel SO = new SaleOrderModel();

        IHostingEnvironment _env;
        ISaleOrderContract _isaleorder;

        public SaleOrderController(IHostingEnvironment env, ISaleOrderContract saleorder)
        {
            _env = env;
            _isaleorder = saleorder;
        }

        public ActionResult SaleOrderList()
        {
            try
            {
                char c = 'A';
                int abc = char.ToUpper(c) - 64; // 1
                int yr = DateTime.Now.Year;
                string yr3digit = yr.ToString().Substring(2, 1);
                string yr4digit = yr.ToString().Substring(3, 1);
                string yrcode = "";
                Char c1;
                Char c2;
                c1 = (Char)((64) + Convert.ToInt16(yr3digit));
                c2 = (Char)((64) + Convert.ToInt16(yr4digit));
                yrcode += c1.ToString() + c2.ToString();

                SO = new Models.SaleOrderModel();
                SO.PartyList = Helper.FillDropDownList_Empty();
                SO.OrderCloseStatusList = Helper.FillDropDownList_OrderCloseStatus();
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                SO.DeliveryDateFrom = DateTime.Now.Date;
                SO.DeliveryDateTo = DateTime.Now.Date;
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                SO.MasterCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetMasterCodeList().Result);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }

        //[HttpPost, ActionName("SaleOrderList_Partial")]
        //public ActionResult SaleOrderList_Partial(OrderSearch so)
        //{
        //    try
        //    {
        //        so.IsShoesOrder = 1; // view all order
        //        var data = _isaleorder.GetViewSaleOrder(so).Result;
        //        return PartialView("_SaleOrderDetailsList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("SaleOrderList_Partial " + ex.Message);
        //    }
        //}

        [HttpPost]
        public ActionResult LoadData(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadPo(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        //public ActionResult SaleOrderListPRD()
        //{
        //    try
        //    {
        //        SO = new Models.SaleOrderModel();
        //        SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
        //        SO.OrderdateFrom = DateTime.Now.Date;
        //        SO.OrderDateTo = DateTime.Now.Date;
        //        SO.DeliveryDateFrom = DateTime.Now.Date;
        //        SO.DeliveryDateTo = DateTime.Now.Date;
        //        return View(SO);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("SaleOrderListPRD " + ex.Message);
        //    }
        //}

        //[HttpPost, ActionName("SaleOrderListPRD_Partial")]
        //public ActionResult SaleOrderListPRD_Partial(OrderSearch so)
        //{
        //    try
        //    {
        //        so.IsShoesOrder = 0;  // view only tack order
        //        var data = _isaleorder.GetViewSaleOrder(so).Result;
        //        return PartialView("_SaleOrderDetailsListPRD", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("SaleOrderListPRD_Partial " + ex.Message);
        //    }
        //}

        //public ActionResult OrderItems(long orderid)
        //{
        //    try
        //    {
        //        List<ViewSaleOrderDetails> _orderitems = new List<ViewSaleOrderDetails>();
        //        _orderitems = _isaleorder.GetOrderItems(orderid).Result;

        //        return PartialView("_OrderItems", _orderitems);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderItems " + ex.Message);
        //    }
        //}

        //public JsonResult GetProSubCategory(long id)
        //{
        //    try
        //    {
        //        return Json(_isaleorder.GetProSubCategoryList(id).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetProSubCategory " + ex.Message);
        //    }
        //}

        //public JsonResult GetProSubCategoryFromBuyer(long buyerid)
        //{
        //    try
        //    {
        //        return Json(_isaleorder.GetProSubCategoryFromBuyer(buyerid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetProSubCategoryFromBuyer " + ex.Message);
        //    }
        //}

        public JsonResult GetProductList(int id)
        {
            try
            {
                return Json(_isaleorder.GetProductList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductList " + ex.Message);
            }
        }

        public JsonResult GetProductDetails(int fitemid)
        {
            try
            {
                return Json(_isaleorder.GetProductDetails(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductDetails " + ex.Message);
            }
        }

        public JsonResult GetFItemCodeList(long id)
        {
            try
            {
                return Json(_isaleorder.GetFItemCodeList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetFItemCodeList " + ex.Message);
            }
        }

        public JsonResult GetPartyFItemList(long Partyid)
        {
            try
            {
                return Json(_isaleorder.GetPartyFItemList(Partyid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBuyerFItemList " + ex.Message);
            }
        }

        public JsonResult GetFitemDetails(long fitemid)
        {
            try
            {
                var productdetails = _isaleorder.GetFitemDetails(fitemid).Result;
                return Json(productdetails);
            }
            catch (Exception ex)
            {
                return Json("GetFitemDetails" + ex.Message);
            }
        }

        public JsonResult CheckDuplicateOrder(string OrderNo)
        {
            try
            {
                return Json(_isaleorder.CheckDuplicateOrder(OrderNo).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckDuplicateOrder " + ex.Message);
            }
        }

        [HttpGet]
        public JsonResult GetIssuedByList(int Partyid)
        {
            try
            {
                return Json(_isaleorder.GetIssuedByList(Partyid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetIssuedByList " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult CreateSale()
        {
            try
            {
                SO = new SaleOrderModel();
                SO.EditMode = 0;
                SO.BrandList = Helper.ConvertObjectToSelectList(_isaleorder.BrandList().Result);
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.BuyerList().Result);
                //SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.FitemCategoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetProCategoryList().Result);
                SO.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                //SO.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                //SO.PartyList = Helper.FillDropDownList_Empty();
                SO.IssuedByList = Helper.FillDropDownList_Empty();
                SO.FOBCIFList = Helper.ConvertObjectToSelectList_WithText(_isaleorder.FOBCIFList().Result);
                // SO.TransportList = Helper.ConvertObjectToSelectList(_isaleorder.TransportList().Result);
                //SO.ProductCodeList = Helper.FillDropDownList_Empty();
                SO.ProductCodeList = Helper.FillDropDownList_Empty(); // Helper.ConvertObjectToSelectList(_isaleorder.GetProductList(0).Result);
                SO.OrderDate = DateTime.Now.Date;
                //SO.DeliveryDate = DateTime.Now.Date;
                //SO.MyDeliveryDate = DateTime.Now.Date;
                SO.OrderEntryDate = DateTime.Now.Date;
                SO.PRDApprovalDate = DateTime.Now.Date;
                SO.OrderEntryDate = DateTime.Now.Date;
                //SO.PRDStartDate = DateTime.Now.Date;
                //SO.ShipmentSampleDate = DateTime.Now.Date;
                //SO.ChildDeliveryDate = DateTime.Now.Date;
                SO.OrderMasterID = 0;
                SO.ProductSizeList = Helper.FillDropDownList_Empty();
                SO.ValidUPTo = DateTime.Now.Date;
                SO.BranchList = Helper.ConvertObjectToSelectList(_isaleorder.GetBranchList().Result);
                SO.GradeCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetGradeCodeList().Result);
                SO.TaxList = Helper.ConvertObjectToSelectList(_isaleorder.FillTax().Result);
                SaleOrderMaster _oSaleOrderMaster = new SaleOrderMaster();
                _oSaleOrderMaster.OrderDate = DateTime.Now.Date;
                _oSaleOrderMaster = _isaleorder.GetOrderNo_Session(_oSaleOrderMaster).Result;
                SO.OrderNo = _oSaleOrderMaster.OrderNo;
                SO.SNo = _oSaleOrderMaster.SNo;
                SO.BranchId = 1;
                SO.GradeCode = "A";
                SO.FreightTaxId = 1;
                ViewBranchDetails _branch = new ViewBranchDetails();
                _branch = _isaleorder.GetBranchDetails(SO.BranchId).Result;
                SO.BranchState = _branch.StateName;
                SO.BranchStateId = _branch.StateId;
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                SO.ThicknessList = Helper.ConvertObjectToSelectList(_isaleorder.GetThicknessList().Result);
                return View("SaleOrder", SO);
            }
            catch (Exception ex)
            {
                return Json("CreateSale " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] SaleOrderModel SoM)
        {
            try
            {
                bool status = false;
                SaleOrderMaster saleorder = new SaleOrderMaster();
                //if (SoM.EditMode == 1)
                //{
                //    saleorder.OrderMasterID = SoM.OrderMasterID;
                //    saleorder.SNo = SoM.SNo;
                //}
                //else
                //{
                //    saleorder.OrderMasterID = _isaleorder.GetNewOrderMasterID().Result;
                //}
                saleorder.OrderMasterID = _isaleorder.GetNewOrderMasterID().Result;
                saleorder.OrderNo = SoM.OrderNo;
                saleorder.RefrenceNo = SoM.RefrenceNo;
                saleorder.BuyerId = SoM.BuyerId;
                saleorder.IssuedById = SoM.IssuedById;
                saleorder.OrderDate = SoM.OrderDate;
                saleorder.DeliveryDate = DateTime.Now.Date;// SoM.DeliveryDate;
                saleorder.MyDeliveryDate = DateTime.Now.Date;// SoM.MyDeliveryDate;
                saleorder.OrderEntryDate = DateTime.Now;
                saleorder.PRDApprovalDate = DateTime.Now.Date;// DateTime.Now.Date;// SoM.PRDApprovalDate;
                saleorder.PRDStartDate = DateTime.Now.Date;//SoM.PRDStartDate;
                saleorder.ShipmentSampleDate = DateTime.Now.Date;//SoM.ShipmentSampleDate;
                saleorder.FOBCIF = "-";// SoM.FOBCIF;
                saleorder.TransportId = 0;// SoM.TransportId;
                saleorder.TransportCommments = "-";
                //if (SoM.TransportCommments == "") { saleorder.TransportCommments = "-"; }
                //else { saleorder.TransportCommments = SoM.TransportCommments; }
                if (SoM.Remark == "") { saleorder.Remark = "-"; }
                else { saleorder.Remark = SoM.Remark; }
                saleorder.TotalQty = SoM.TotalQty;
                saleorder.TotalAmount = SoM.TotalAmount;
                saleorder.CancelStatus = 0;
                saleorder.SessionYear = Helper.Create_Sort_Session();
                saleorder.UserID = HttpContext.Session.GetInt32("userid").Value;
                saleorder.EntryDate = DateTime.Now;
                saleorder.MultipleDeliveryDate = 0;// SoM.MultipleDeliveryDate;
                saleorder.MultipleTransport = 0;/// SoM.MultipleTransport;
                saleorder.CancelDate = DateTime.Now.Date;
                saleorder.CancelRemark = "-";
                //saleorder.IsShoesOrder = SoM.IsShoesOrder;
                saleorder.BranchId = SoM.BranchId;
                saleorder.Consignee = SoM.Consignee;
                saleorder.VoucherNo = SoM.VoucherNo;
                saleorder.ValidUPTo = SoM.ValidUPTo;
                saleorder.TYPE = SoM.Type;
                saleorder.CreditDays = SoM.CreditDays;
                saleorder.TermsAndConditions = SoM.TermsAndCondition;
                saleorder.TotalIGST = SoM.TotalIGST;
                saleorder.TotalCGST = SoM.TotalCGST;
                saleorder.TotalSGST = SoM.TotalSGST;
                saleorder.AMTWords = SoM.Amtwords;
                saleorder.RMTotal = SoM.RMTotal;
                saleorder.TaxAmount = SoM.TaxAmount;
                saleorder.TotalAmtAfterTax = SoM.TotalAmtAfterTax;
                saleorder.SH = SoM.SH;
                saleorder.Freight = SoM.Freight;
                saleorder.Other = SoM.Other;
                saleorder.TaxId = SoM.TaxId;
                saleorder.RoundOff = SoM.RoundOff;
                saleorder.NetAmount = SoM.NetAmount;
                saleorder.AMTWords = SoM.Amtwords;// Helper.ConvertDoubletoWords((SoM.NetAmount).ToString());
                saleorder.FreightTaxId = SoM.FreightTaxId;
                saleorder.FreightTaxPer = SoM.FreightTaxPer;
                saleorder.AfterTaxFreightAmt = SoM.AfterTaxFreightAmt;
                saleorder.IsApproved = 0;
                saleorder.ApprovedBy = 0;
                saleorder.ApprovedDate = DateTime.Now.Date;
                saleorder.FactoryId = SoM.FactoryId;

                SaleOrderChild _orderchild;
                List<SaleOrderChild> icollection = new List<SaleOrderChild>();
                long OrderChildID = _isaleorder.GetOrderChildID().Result;
                for (int i = 0; i < SoM.SaleOrderChildModel.Count; i++)
                {
                    _orderchild = new SaleOrderChild();
                    _orderchild.OrderChildID = OrderChildID;
                    _orderchild.OrderMasterID = SoM.OrderMasterID;
                    _orderchild.FitemId = SoM.SaleOrderChildModel[i].FitemId;
                    _orderchild.Qty = SoM.SaleOrderChildModel[i].Qty;
                    _orderchild.Size = 0;// SoM.SaleOrderChildModel[i].SizeId;
                    _orderchild.Price = SoM.SaleOrderChildModel[i].Price;
                    _orderchild.Amount = SoM.SaleOrderChildModel[i].Amount;
                    _orderchild.ChildDeliveryDate = DateTime.Now.Date;//SoM.SaleOrderChildModel[i].Amount;
                    _orderchild.ChildMyDeliveryDate = DateTime.Now.Date;//SoM.SaleOrderChildModel[i].Amount;
                    _orderchild.TransportId = 0;// SoM.SaleOrderChildModel[i].Amount;

                    _orderchild.TaxId = SoM.SaleOrderChildModel[i].TaxId;
                    _orderchild.IGSTPer = SoM.SaleOrderChildModel[i].IGSTPer;
                    _orderchild.IGSTAmt = SoM.SaleOrderChildModel[i].IGSTAmt;
                    _orderchild.CGSTPer = SoM.SaleOrderChildModel[i].CGSTPer;
                    _orderchild.CGSTAmt = SoM.SaleOrderChildModel[i].CGSTAmt;
                    _orderchild.SGSTPer = SoM.SaleOrderChildModel[i].SGSTPer;
                    _orderchild.SGSTAmt = SoM.SaleOrderChildModel[i].SGSTAmt;
                    _orderchild.AmtAfterTax = SoM.SaleOrderChildModel[i].AmtAfterTax;
                    _orderchild.DiscountPerSheet = SoM.SaleOrderChildModel[i].DiscountPerSheet;
                    _orderchild.GradeCode = SoM.SaleOrderChildModel[i].GradeCode;
                    _orderchild.TaxExcludedOrIncluded = SoM.SaleOrderChildModel[i].TaxExcludedOrIncluded;

                    if (SoM.SaleOrderChildModel[i].OrderChildRemark == "") { _orderchild.OrderChildRemark = "-"; }
                    else { _orderchild.OrderChildRemark = SoM.SaleOrderChildModel[i].OrderChildRemark; }

                    _orderchild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_orderchild);
                    }
                    OrderChildID++;
                }
                saleorder.SaleOrderChild = icollection;
                string result = "";
                //if (SoM.EditMode == 1)
                //{
                //    result = _isaleorder.Put(saleorder).Result;
                //}
                //else
                //{
                //    result = _isaleorder.Post(saleorder).Result;
                //}
                result = _isaleorder.Post(saleorder).Result;
                //return new JsonResult { Data = new { status = status } };
                //status = true;
                //return Json(new { status = status });
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        //public ActionResult UpdateOrder(int id)
        //{
        //    try
        //    {
        //        _isaleorder.UpdateOrder(id);
        //        return RedirectToAction("UnitList");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("UpdateOrder " + ex.Message);
        //    }
        //}

        public JsonResult PutOrderStatus(long OrderMasterID)
        {
            try
            {
                return Json(_isaleorder.PutOrderStatus(OrderMasterID).Result);
            }
            catch (Exception ex)
            {
                return Json("PutOrderStatus " + ex.Message);
            }
        }

        public ActionResult EditSaleOrder(long id)
        {
            try
            {
                ViewSaleOrder _saleorderdetails = new ViewSaleOrder();
                _saleorderdetails = _isaleorder.Get(id).Result;
                SO = new SaleOrderModel();
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.BuyerList().Result);
                //SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                //SO.FOBCIFList = Helper.ConvertObjectToSelectList_WithText(_isaleorder.FOBCIFList().Result);
                //SO.TransportList = Helper.ConvertObjectToSelectList(_isaleorder.TransportList().Result);
                SO.ProductCategoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetProCategoryList().Result);
                SO.IssuedByList = Helper.ConvertObjectToSelectList(_isaleorder.GetIssuedByList(Convert.ToInt32(_saleorderdetails.BuyerId)).Result);
                SO.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                SO.MainProductList = Helper.FillDropDownList_Empty();
                //SO.ProductCodeList = Helper.FillDropDownList_Empty();
                //SO.ProductCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetPartyFItemList(_saleorderdetails.BuyerId).Result);
                SO.ProductCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetProductList(0).Result);
                SO.ProductSizeList = Helper.FillDropDownList_Empty();
                SO.BranchId = _saleorderdetails.BranchId;
                SO.OrderMasterID = _saleorderdetails.OrderMasterID;
                SO.OrderNo = _saleorderdetails.OrderNo;
                SO.BuyerId = _saleorderdetails.BuyerId;
                SO.OrderDate = _saleorderdetails.OrderDate;
                SO.DeliveryDate = _saleorderdetails.DeliveryDate;
                SO.Remark = _saleorderdetails.Remark;
                SO.TotalQty = _saleorderdetails.TotalQty;
                SO.TotalAmount = _saleorderdetails.TotalAmount;
                SO.CancelStatus = _saleorderdetails.CancelStatus;
                //SO.IssuedById = _saleorderdetails.IssuedById;
                SO.OrderDate = _saleorderdetails.OrderDate;
                SO.Consignee = _saleorderdetails.Consignee;
                SO.VoucherNo = _saleorderdetails.VoucherNo;
                SO.ValidUPTo = _saleorderdetails.ValidUPTo;
                SO.Type = _saleorderdetails.TYPE;
                SO.CreditDays = _saleorderdetails.CreditDays;
                SO.TermsAndCondition = _saleorderdetails.TermsAndConditions;
                SO.BranchStateId = _saleorderdetails.BranchStateId;
                SO.BuyerStateId = _saleorderdetails.BuyerStateId;
                SO.BranchState = _saleorderdetails.BranchStateName;
                SO.BuyerState = _saleorderdetails.BuyerStateName;
                SO.BuyerAddress = _saleorderdetails.BuyerAddress;
                SO.BranchId = _saleorderdetails.BranchId;
                //SO.DeliveryDate = _saleorderdetails.DeliveryDate;
                //SO.MyDeliveryDate = _saleorderdetails.MyDeliveryDate;
                SO.OrderEntryDate = _saleorderdetails.OrderEntryDate;
                SO.SNo = _saleorderdetails.SNo;
                //SO.PRDApprovalDate = _saleorderdetails.PRDApprovalDate;
                //SO.PRDStartDate = _saleorderdetails.PRDStartDate;
                //SO.ShipmentSampleDate = _saleorderdetails.ShipmentSampleDate;
                //SO.FOBCIF = _saleorderdetails.FOBCIF;
                //SO.TransportId = _saleorderdetails.TransportId;
                //SO.TransportCommments = _saleorderdetails.TransportCommments;
                SO.RefrenceNo = _saleorderdetails.RefrenceNo;
                SO.BrandList = Helper.ConvertObjectToSelectList(_isaleorder.BrandList().Result);
                SO.ThicknessList = Helper.ConvertObjectToSelectList(_isaleorder.GetThicknessList().Result);
                SO.BranchList = Helper.ConvertObjectToSelectList(_isaleorder.GetBranchList().Result);
                SO.GradeCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetGradeCodeList().Result);
                SO.TaxList = Helper.ConvertObjectToSelectList(_isaleorder.FillTax().Result);
                SO.GradeCode = "A";
                //SO.MultipleDeliveryDate = _saleorderdetails.MultipleDeliveryDate;
                //if (_saleorderdetails.MultipleDeliveryDate == 1) { SO.ChkMultipleDeliveryDate = true; }
                //else { SO.ChkMultipleDeliveryDate = false; }

                //SO.MultipleTransport = _saleorderdetails.MultipleTransport;
                //if (_saleorderdetails.MultipleTransport == 1) { SO.ChkMultipleTransport = true; }
                //else { SO.ChkMultipleTransport = false; }

                //SO.IsShoesOrder = _saleorderdetails.IsShoesOrder;
                SO.EditMode = 1;
                //SO.ChildDeliveryDate = DateTime.Now.Date;
                ViewBranchDetails _branch = new ViewBranchDetails();
                _branch = _isaleorder.GetBranchDetails(SO.BranchId).Result;
                SO.BranchState = _branch.StateName;
                SO.BranchStateId = _branch.StateId;
                SO.BranchId = _saleorderdetails.BranchId;
                SO.TotalIGST = _saleorderdetails.TotalIGST;
                SO.TotalCGST = _saleorderdetails.TotalCGST;
                SO.TotalSGST = _saleorderdetails.TotalSGST;
                SO.RMTotal = _saleorderdetails.RMTotal;
                SO.TaxAmount = _saleorderdetails.TaxAmount;
                SO.TotalAmtAfterTax = _saleorderdetails.TotalAmtAfterTax;
                SO.SH = _saleorderdetails.SH;
                SO.Freight = _saleorderdetails.Freight;
                SO.Other = _saleorderdetails.Other;
                SO.RoundOff = _saleorderdetails.RoundOff;
                SO.NetAmount = _saleorderdetails.NetAmount;
                SO.Amtwords = _saleorderdetails.AMTWords;
                SO.TaxId = _saleorderdetails.TaxId;
                SO.GSTN = _saleorderdetails.GSTN;
                SO.OrderMasterID = _saleorderdetails.OrderMasterID;
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                SO.FactoryId = _saleorderdetails.FactoryId;                
               // SO.TaxList = Helper.ConvertObjectToSelectList(_isaleorder.GetTax(SO.FreightTaxId).Result);
                SO.FreightTaxId = _saleorderdetails.FreightTaxId;
                SO.TaxList = Helper.ConvertObjectToSelectList(_isaleorder.FillTax().Result);
                SO.FreightTaxId = _saleorderdetails.FreightTaxId;
                SaleOrderChildModel _salechildmodel;
                List<SaleOrderChildModel> _salechildmodelList = new List<SaleOrderChildModel>();
                List<ViewSaleOrderDetails> icollection = new List<ViewSaleOrderDetails>();
                icollection = _isaleorder.GetSaleOrderChild(id).Result;
                for (int i = 0; i < icollection.Count; i++)
                {
                    _salechildmodel = new SaleOrderChildModel();
                    _salechildmodel.OrderChildID = icollection[i].OrderChildID;
                    _salechildmodel.OrderMasterID = icollection[i].OrderMasterID;
                    _salechildmodel.FitemId = icollection[i].FitemId;
                    _salechildmodel.Qty = icollection[i].Qty;
                    //_salechildmodel.Size =  icollection[i].ProductSizeName;
                    // _salechildmodel.SizeId = icollection[i].Size;
                    _salechildmodel.Price = icollection[i].Price;
                    _salechildmodel.DiscountPerSheet = icollection[i].DiscountPerSheet;
                    _salechildmodel.Amount = icollection[i].Amount;
                    //_salechildmodel.Color = icollection[i].CLName;
                    _salechildmodel.Name = icollection[i].Name;
                    //_salechildmodel.Code = icollection[i].Code + " ## " + icollection[i].PartyCode; ;
                    _salechildmodel.Code = icollection[i].Code;
                    _salechildmodel.Barcode = icollection[i].Barcode;
                    _salechildmodel.PartyCode = icollection[i].PartyCode;
                    _salechildmodel.Logo = icollection[i].Logo;
                    //_salechildmodel.Description  = icollection[i].Description;
                    _salechildmodel.OrderChildRemark = icollection[i].OrderChildRemark;
                    _salechildmodel.BrandName = icollection[i].BrandName;
                    _salechildmodel.BrandId = icollection[i].BrandId;
                    _salechildmodel.ProductStatusId = icollection[i].ProductStatusId;
                    _salechildmodel.ProductStatusName = icollection[i].ProductStatusName;
                    _salechildmodel.GradeCode = icollection[i].GradeCode;
                    _salechildmodel.TaxExcludedOrIncluded = icollection[i].TaxExcludedOrIncluded;
                    //_salechildmodel.ChildDeliveryDate = icollection[i].ChildDeliveryDate;
                    //_salechildmodel.ChildTransportName = icollection[i].ChildTranportName;
                    //_salechildmodel.TransportId = icollection[i].ChildTransportId;
                    //_salechildmodel.TaxList = Helper.ConvertObjectToSelectList(_isaleorder.FillTax().Result);
                    _salechildmodel.TaxList = Helper.ConvertObjectToSelectList(_isaleorder.FillTax().Result);
                    _salechildmodel.TaxId = icollection[i].TaxId;
                    _salechildmodel.TaxPer = icollection[i].TaxPer;
                    _salechildmodel.TaxFullName = icollection[i].TaxFullName;

                    _salechildmodel.IGSTPer = icollection[i].IGSTPer;
                    _salechildmodel.IGSTAmt = icollection[i].IGSTAmt;
                    _salechildmodel.CGSTPer = icollection[i].CGSTPer;
                    _salechildmodel.CGSTAmt = icollection[i].CGSTAmt;
                    _salechildmodel.SGSTPer = icollection[i].SGSTPer;
                    _salechildmodel.SGSTAmt = icollection[i].SGSTAmt;
                    _salechildmodel.AmtAfterTax = icollection[i].AmtAfterTax;
                    _salechildmodel.OrderChildID = icollection[i].OrderChildID;
                    _salechildmodel.OrderMasterID = icollection[i].OrderMasterID;
                    _salechildmodel.SNo = icollection[i].SNo;

                    _salechildmodel.ThicknessName = icollection[i].THName;
                    _salechildmodel.ThicknessId = icollection[i].ThicknessId;

                    lock (_salechildmodelList)
                    {
                        _salechildmodelList.Add(_salechildmodel);
                    }
                }
                SO.SaleOrderChildModel = _salechildmodelList;
                return View("SaleOrder", SO);
            }
            catch (Exception ex)
            {
                return Json("EditSaleOrder " + ex.Message);
            }
        }

        [HttpGet]
        public JsonResult GetProSubCategoryList(long catid)
        {
            try
            {
                return Json(_isaleorder.GetMultiLevelSubCat(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProSubCategoryList " + ex.Message);
            }
        }

        public ActionResult CreateOrderShipping(long id)
        {
            try
            {
                ViewSaleOrder _SO = new ViewSaleOrder();
                _SO = _isaleorder.GetShippingDetails(id).Result;
                OrderShippingModel _ordershippingmodel = new OrderShippingModel();
                //_ordershippingmodel.OrderShippingID = _SO.OrderShippingID;
                _ordershippingmodel.Order_ID = _SO.OrderMasterID;
                _ordershippingmodel.OrderNo = _SO.OrderNo;
                _ordershippingmodel.OrderDate = _SO.OrderDate;
                //_ordershippingmodel.TransportName = _SO.TransportName;
                //_ordershippingmodel.ShippingDate = _SO.ShippingDate;
                //_ordershippingmodel.TrackingNo = _SO.TrackingNo;
                //_ordershippingmodel.Remark = _SO.ShippingRemark;
                if (_ordershippingmodel.TransportName == "-" && _ordershippingmodel.TrackingNo == "-" && _ordershippingmodel.Remark == "-")
                {
                    _ordershippingmodel.TransportName = "";
                    _ordershippingmodel.ShippingDate = DateTime.Now.Date;
                    _ordershippingmodel.TrackingNo = "";
                    _ordershippingmodel.Remark = "";
                    _ordershippingmodel.Edit = false;
                }
                else
                {
                    _ordershippingmodel.Edit = true;
                }
                return View(_ordershippingmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateOrderShipping " + ex.Message);
            }
        }

        [HttpPost, ActionName("CreateOrderShipping")]
        public ActionResult CreateOrderShipping(OrderShippingModel OShipModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    OrderShippingDetails _OShip = new OrderShippingDetails();
                    if (OShipModel.Edit == true)
                    {
                        _OShip.OrderShippingID = OShipModel.OrderShippingID;
                    }
                    else
                    {
                        _OShip.OrderShippingID = _isaleorder.GetNewOrderShippingId().Result;
                    }
                    _OShip.Order_ID = OShipModel.Order_ID;
                    _OShip.TransportName = OShipModel.TransportName;
                    _OShip.ShippingDate = OShipModel.ShippingDate;
                    _OShip.TrackingNo = OShipModel.TrackingNo;
                    _OShip.Remark = OShipModel.Remark;
                    _OShip.EntryDate = DateTime.Now.Date;
                    string result;
                    if (OShipModel.Edit == true)
                    {
                        result = _isaleorder.Put(_OShip).Result;
                    }
                    else
                    {
                        result = _isaleorder.Post(_OShip).Result;
                    }
                    ModelState.Clear();
                    return Ok(result);
                }
                return RedirectToAction("SaleOrderList");
            }
            catch (Exception ex)
            {
                return Json("CreateOrderShipping " + ex.Message);
            }
        }

        public JsonResult GetSizeList(long fitemid)
        {
            try
            {
                return Json(_isaleorder.GetSizeList(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSizeList " + ex.Message);
            }
        }

        public ActionResult SaleOrderPrint(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewSaleOrderDetails> data = _isaleorder.GetSaleOrderPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewSaleOrderDetails";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewSaleOrderDetails.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/SaleOrderPrint.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");

                //ReportClass rptH = new ReportClass();
                //IEnumerable<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                //IEnumerable<ViewCostingEL> data_element = _icosting.GetCostingEL(id).Result;
                //IEnumerable<ViewCostingCurrencyEdit> data_child = _icosting.GetCostCurrEdit(id).Result;

                //DataTable table = new DataTable();
                //DataTable table_element = new DataTable();
                //DataTable table_child = new DataTable();
                //table.TableName = "ViewCostingRMPrint";
                //table_element.TableName = "ViewCostingEL";
                //table_child.TableName = "ViewCostingCurrencyEdit";
                //using (var reader = ObjectReader.Create(data))
                //{
                //    table.Load(reader);
                //}
                //using (var readerelement = ObjectReader.Create(data_element))
                //{
                //    table_element.Load(readerelement);
                //}
                //using (var readerchild = ObjectReader.Create(data_child))
                //{
                //    table_child.Load(readerchild);
                //}

                //table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingRMPrint.xml"), XmlWriteMode.WriteSchema);
                //table_element.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingEL.xml"), XmlWriteMode.WriteSchema);
                //table_child.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingCurrencyEdit.xml"), XmlWriteMode.WriteSchema);
                //rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/CostSheet.rpt");
                //rptH.Load();
                //rptH.SetDataSource(table);
                //rptH.Subreports["CostingElement"].SetDataSource(table_element);
                //rptH.Subreports["CurrencyReport"].SetDataSource(table_child);
                //Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                //return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("SaleOrderPrint " + ex.Message);
            }
        }

        public JsonResult PutRequestCancelStatus(long id)
        {
            try
            {
                SaleOrderMaster saleorder = new SaleOrderMaster();
                saleorder.OrderMasterID = id;
                saleorder.CancelStatus = 1;
                saleorder.CancelDate = DateTime.Now.Date;
                saleorder.CancelByUserId = HttpContext.Session.GetInt32("userid").Value;
                saleorder.CancelRemark = "-";
                return Json(_isaleorder.PutRequestCancelStatus(saleorder).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRequestCancelStatus " + ex.Message);
            }
        }

        public JsonResult PutRequestUndoStatus(long id)
        {
            try
            {
                SaleOrderMaster saleorder = new SaleOrderMaster();
                saleorder.OrderMasterID = id;
                saleorder.CancelStatus = 0;
                //saleorder.CancelDate = DateTime.Now.Date;
                //saleorder.CancelByUserId = HttpContext.Session.GetInt32("userid").Value;
                //saleorder.CancelRemark = "-";
                return Json(_isaleorder.PutRequestUndoStatus(saleorder).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRequestUndoStatus " + ex.Message);
            }
        }

        #region ShoesSaleOrder
        [HttpGet]
        public ActionResult CreateShoesSale()
        {
            try
            {
                SO = new SaleOrderModel();
                SO.EditMode = 0;
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.FitemCategoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetProCategoryList().Result);
                SO.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                //SO.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                SO.IssuedByList = Helper.FillDropDownList_Empty();
                SO.FOBCIFList = Helper.ConvertObjectToSelectList_WithText(_isaleorder.FOBCIFList().Result);
                SO.TransportList = Helper.ConvertObjectToSelectList(_isaleorder.TransportList().Result);
                SO.ProductCodeList = Helper.FillDropDownList_Empty();
                SO.OrderDate = DateTime.Now.Date;
                SO.DeliveryDate = DateTime.Now.Date;
                SO.MyDeliveryDate = DateTime.Now.Date;
                SO.OrderEntryDate = DateTime.Now.Date;
                SO.PRDApprovalDate = DateTime.Now.Date;
                SO.PRDStartDate = DateTime.Now.Date;
                SO.ShipmentSampleDate = DateTime.Now.Date;
                SO.ChildDeliveryDate = DateTime.Now.Date;
                SO.OrderMasterID = 0;
                SO.ProductSizeList = Helper.FillDropDownList_Empty();
                return View("ShoesSaleOrder", SO);
            }
            catch (Exception ex)
            {
                return Json("CreateShoesSale " + ex.Message);
            }
        }

        public ActionResult EditShoesSaleOrder(long id)
        {
            try
            {
                ViewSaleOrder _saleorderdetails = new ViewSaleOrder();
                _saleorderdetails = _isaleorder.Get(id).Result;

                SO = new SaleOrderModel();
                //SO.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.IssuedByList = Helper.ConvertObjectToSelectList(_isaleorder.GetIssuedByList(Convert.ToInt32(_saleorderdetails.BuyerId)).Result);

                SO.FitemCategoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetProCategoryList().Result);
                SO.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                SO.ProductCodeList = Helper.FillDropDownList_Empty();

                SO.FOBCIFList = Helper.ConvertObjectToSelectList_WithText(_isaleorder.FOBCIFList().Result);
                SO.TransportList = Helper.ConvertObjectToSelectList(_isaleorder.TransportList().Result);

                //SO.ProductSizeList = Helper.FillDropDownList_Empty();

                SO.OrderMasterID = _saleorderdetails.OrderMasterID;
                SO.OrderNo = _saleorderdetails.OrderNo;
                SO.BuyerId = _saleorderdetails.BuyerId;
                SO.OrderDate = _saleorderdetails.OrderDate;
                SO.DeliveryDate = _saleorderdetails.DeliveryDate;
                SO.Remark = _saleorderdetails.Remark;
                SO.TotalQty = _saleorderdetails.TotalQty;
                SO.TotalAmount = _saleorderdetails.TotalAmount;
                SO.CancelStatus = _saleorderdetails.CancelStatus;
                //SO.IssuedById = _saleorderdetails.IssuedById;
                SO.OrderDate = _saleorderdetails.OrderDate;
                SO.DeliveryDate = _saleorderdetails.DeliveryDate;
                SO.MyDeliveryDate = _saleorderdetails.MyDeliveryDate;
                SO.OrderEntryDate = _saleorderdetails.OrderEntryDate;
                SO.PRDApprovalDate = _saleorderdetails.PRDApprovalDate;
                SO.PRDStartDate = _saleorderdetails.PRDStartDate;
                SO.ShipmentSampleDate = _saleorderdetails.ShipmentSampleDate;
                SO.FOBCIF = _saleorderdetails.FOBCIF;
                SO.TransportId = _saleorderdetails.TransportId;
                SO.TransportCommments = _saleorderdetails.TransportCommments;
                SO.RefrenceNo = _saleorderdetails.RefrenceNo;
                SO.MultipleDeliveryDate = _saleorderdetails.MultipleDeliveryDate;
                if (_saleorderdetails.MultipleDeliveryDate == 1) { SO.ChkMultipleDeliveryDate = true; }
                SO.MultipleTransport = _saleorderdetails.MultipleTransport;
                if (_saleorderdetails.MultipleTransport == 1) { SO.ChkMultipleTransport = true; }
                SO.IsShoesOrder = _saleorderdetails.IsShoesOrder;
                SO.EditMode = 1;

                List<SaleOrderChildModel> _SaleOrderChildModelList = new List<SaleOrderChildModel>();
                var orderproductlist = _isaleorder.GetOrderProductList(id).Result;

                SaleOrderChildModel _SaleOrderChildModel = new SaleOrderChildModel();
                List<OrderItemsSize> _OrderItemsSizeList = new List<OrderItemsSize>();
                OrderItemsSize _OrderItemsSize;

                for (int i = 0; i < orderproductlist.Count; i++)
                {
                    _SaleOrderChildModel = new SaleOrderChildModel();
                    _SaleOrderChildModel.FitemId = orderproductlist[i].FitemId;

                    _OrderItemsSizeList = new List<OrderItemsSize>();
                    var productsizelist = _isaleorder.GetProductSizeList(orderproductlist[i].FitemId).Result;
                    var db_orderproductlist = _isaleorder.GetOrderItemsDetail(orderproductlist[i].OrderMasterID, orderproductlist[i].FitemId).Result;
                    _SaleOrderChildModel.Code = db_orderproductlist[0].Code;

                    int rowtotalqty = 0;
                    double rowprice = 0;

                    for (int j = 0; j < productsizelist.Count; j++)
                    {
                        _OrderItemsSize = new OrderItemsSize();
                        _OrderItemsSize.Size = productsizelist[j].SizeName;
                        _OrderItemsSize.SizeId = productsizelist[j].SizeId;
                        _OrderItemsSize.FitemId = orderproductlist[i].FitemId;
                        for (int k = 0; k < db_orderproductlist.Count; k++)
                        {
                            //if (productsizelist[j].SizeId == db_orderproductlist[k].Size)
                            //{
                            //    _OrderItemsSize.Qty = db_orderproductlist[k].Qty;
                            //    rowtotalqty += db_orderproductlist[k].Qty;
                            //    rowprice = db_orderproductlist[k].Price;
                            //    //_OrderItemsSize.Price = db_orderproductlist[j].Price;
                            //    //_OrderItemsSize.Amount = db_orderproductlist[j].Amount;
                            //    break;
                            //}
                            //else { _OrderItemsSize.Qty = 0; }
                        }

                        lock (_OrderItemsSizeList)
                        {
                            _OrderItemsSizeList.Add(_OrderItemsSize);
                        }
                    }

                    _SaleOrderChildModel.RowTotalQty = rowtotalqty;
                    _SaleOrderChildModel.RowPrice = rowprice;
                    _SaleOrderChildModel.RowAmount = rowtotalqty * rowprice;
                    _SaleOrderChildModel.OrderItemsSize = _OrderItemsSizeList;
                    lock (_SaleOrderChildModelList)
                    {
                        _SaleOrderChildModelList.Add(_SaleOrderChildModel);
                    }
                }

                // last record close
                SO.SaleOrderChildModel = _SaleOrderChildModelList;

                return View("ShoesSaleOrder", SO);
            }
            catch (Exception ex)
            {
                return Json("EditShoesSaleOrder " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveShoesSale([FromBody] SaleOrderModel SoM)
        {
            try
            {
                bool status = false;
                SaleOrderMaster saleorder = new SaleOrderMaster();
                if (SoM.EditMode == 1)
                {
                    saleorder.OrderMasterID = SoM.OrderMasterID;
                }
                else
                {
                    saleorder.OrderMasterID = _isaleorder.GetNewOrderMasterID().Result;
                }

                saleorder.OrderNo = SoM.OrderNo;
                saleorder.RefrenceNo = SoM.RefrenceNo;
                saleorder.BuyerId = SoM.BuyerId;
                saleorder.IssuedById = SoM.IssuedById;
                saleorder.OrderDate = SoM.OrderDate;
                saleorder.DeliveryDate = SoM.DeliveryDate;
                saleorder.MyDeliveryDate = SoM.MyDeliveryDate;
                saleorder.OrderEntryDate = SoM.OrderEntryDate;
                saleorder.PRDApprovalDate = SoM.PRDApprovalDate;
                saleorder.PRDStartDate = SoM.PRDStartDate;
                saleorder.ShipmentSampleDate = SoM.ShipmentSampleDate;
                saleorder.FOBCIF = SoM.FOBCIF;
                saleorder.TransportId = SoM.TransportId;
                saleorder.TransportCommments = SoM.TransportCommments;
                saleorder.Remark = SoM.Remark;
                saleorder.TotalQty = SoM.TotalQty;
                saleorder.TotalAmount = SoM.TotalAmount;
                saleorder.CancelStatus = 0;
                saleorder.SessionYear = Helper.Create_Session();
                saleorder.UserID = HttpContext.Session.GetInt32("userid").Value;
                saleorder.EntryDate = DateTime.Now.Date;
                saleorder.MultipleDeliveryDate = SoM.MultipleDeliveryDate;
                saleorder.MultipleTransport = SoM.MultipleTransport;
                saleorder.CancelDate = DateTime.Now.Date;
                saleorder.CancelRemark = "-";
                saleorder.IsShoesOrder = SoM.IsShoesOrder;

                SaleOrderChild _orderchild;
                List<SaleOrderChild> icollection = new List<SaleOrderChild>();
                long OrderChildID = _isaleorder.GetOrderChildID().Result;
                for (int i = 0; i < SoM.SaleOrderChildModel.Count; i++)
                {
                    _orderchild = new SaleOrderChild();
                    _orderchild.OrderChildID = OrderChildID;
                    _orderchild.OrderMasterID = SoM.OrderMasterID;
                    _orderchild.FitemId = SoM.SaleOrderChildModel[i].FitemId;
                    _orderchild.Qty = SoM.SaleOrderChildModel[i].Qty;
                    _orderchild.Size = SoM.SaleOrderChildModel[i].SizeId;
                    _orderchild.Price = SoM.SaleOrderChildModel[i].Price;
                    _orderchild.Amount = SoM.SaleOrderChildModel[i].Qty * SoM.SaleOrderChildModel[i].Price;//SoM.SaleOrderChildModel[i].Amount;
                    _orderchild.OrderChildRemark = "-"; // SoM.SaleOrderChildModel[i].OrderChildRemark;

                    if (SoM.MultipleDeliveryDate == 1)
                    {
                        _orderchild.ChildDeliveryDate = SoM.SaleOrderChildModel[i].ChildDeliveryDate;
                        _orderchild.ChildMyDeliveryDate = SoM.SaleOrderChildModel[i].ChildDeliveryDate.AddDays(-10);
                    }
                    else
                    {
                        _orderchild.ChildDeliveryDate = SoM.DeliveryDate;
                        _orderchild.ChildMyDeliveryDate = SoM.MyDeliveryDate;
                    }
                    if (SoM.MultipleTransport == 1)
                    {
                        _orderchild.TransportId = SoM.SaleOrderChildModel[i].TransportId;
                    }
                    else { _orderchild.TransportId = SoM.TransportId; }
                    _orderchild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_orderchild);
                    }
                    OrderChildID++;
                }
                saleorder.SaleOrderChild = icollection;
                string result = "";
                if (SoM.EditMode == 1)
                {
                    result = _isaleorder.PutShoesSale(saleorder).Result;
                }
                else
                {
                    result = _isaleorder.PostShoesSale(saleorder).Result;
                }
                //return new JsonResult { Data = new { status = status } };
                //status = true;
                //return Json(new { status = status });
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveShoesSale " + ex.Message);
            }
        }

        public ActionResult ShoesSaleOrderPrint(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewSaleOrderDetails> data = _isaleorder.GetSaleOrderPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewSaleOrderDetails";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewSaleOrderDetails.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/ShoesSaleOrderPrint.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("SaleOrderPrint " + ex.Message);
            }
        }

        public JsonResult GetFitemSizePrice(long fitemid, int sizeid)
        {
            try
            {
                return Json(_isaleorder.GetFitemSizePrice(fitemid, sizeid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetFitemSizeDetails " + ex.Message);
            }
        }
        #endregion

        #region refresh Button

        public JsonResult RefreshBuyer()
        {
            try
            {
                return Json(_isaleorder.BuyerList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBuyer " + ex.Message);
            }
        }

        public JsonResult RefreshTransport()
        {
            try
            {
                return Json(_isaleorder.TransportList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshTransport " + ex.Message);
            }
        }

        #endregion

        #region OrderStatus

        public JsonResult GetOrderNoList(long buyerid)
        {
            try
            {
                //return Json(_isaleorder.GetOrderNoList(buyerid).Result);
                return Json(_isaleorder.GetSaleOrderList(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetOrderNoList " + ex.Message);
            }
        }

        public ActionResult OrderStatus()
        {
            try
            {
                SO = new SaleOrderModel();

                SO.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.OrderNoList = Helper.FillDropDownList_Empty();

                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("CreatePacking " + ex.Message);
            }
        }

        public ActionResult OrderStatusList_Partial(long orderid)
        {
            try
            {
                List<ViewSaleOrderDetails> _viewsaleorder = new List<ViewSaleOrderDetails>();
                _viewsaleorder = _isaleorder.GetOrderItemsDetails(orderid).Result;

                return PartialView("_OrderStatusList", _viewsaleorder);
            }
            catch (Exception ex)
            {
                return Json("OrderStatusList_Partial " + ex.Message);
            }
        }

        public ActionResult OrderStatusDetails_Partial(long orderid, long orderchildid)
        {
            try
            {
                var data = _isaleorder.GetOrderStatus(orderid, orderchildid).Result;
                if (data.Count != 0)
                {
                    return PartialView("_OrderStatusDetails", data);
                }
                else
                {
                    return Json("Record not found");
                }
            }
            catch (Exception ex)
            {
                return Json("OrderStatusDetails_Partial " + ex.Message);
            }
        }

        #endregion

        #region SaleorderCloseFile

        //public JsonResult GetOrderNoList(long buyerid)
        //{
        //    try
        //    {
        //        return Json(_isaleorder.GetOrderNoList(buyerid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetOrderNoList " + ex.Message);
        //    }
        //}
        //public ActionResult GetSaleOrderDetails(long orderid)
        //{
        //    try
        //    {
        //        List<ViewSaleOrderList> _order = new List<ViewSaleOrderList>();
        //        _order = _isaleorder.GetSaleOrderDetails(orderid).Result;
        //        return PartialView("_SaleOrderDetails", _order);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetSaleOrderDetails " + ex.Message);
        //    }
        //}

        [HttpPost]
        public IActionResult PostOrderSheetClose([FromBody] SaleOrderModel som)
        {
            try
            {
                OrderSheetClose _ordersheetclose = new OrderSheetClose();

                if (ModelState.IsValid)
                {
                    _ordersheetclose.OrderSheetCloseId = 0;
                    _ordersheetclose.OrderMasterID = som.OrderMasterID;
                    _ordersheetclose.BuyerId = som.BuyerId;
                    _ordersheetclose.CloseDate = som.CloseDate;
                    _ordersheetclose.CloseRemark = som.CloseRemark;
                    _ordersheetclose.FactoryId = som.FactoryId;
                    _ordersheetclose.EntryDate = DateTime.Now;
                    _ordersheetclose.SessionYear = Helper.Create_Session();
                    _ordersheetclose.UserId = HttpContext.Session.GetInt32("userid").Value;

                    string result = _isaleorder.PostOrderSheetClose(_ordersheetclose).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(som);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderConversation " + ex.Message);
            }
        }

        public ActionResult OrderSheetCloseList()
        {
            try
            {
                SO = new Models.SaleOrderModel();
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("OrderSheetCloseList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataCloseList(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();
                _Obj.UserId = HttpContext.Session.GetInt32("userid").Value;
                var result = _isaleorder.LoadDataCloseList(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //[HttpPost, ActionName("OrderSheetCloseList_Partial")]
        //public ActionResult OrderSheetCloseList_Partial(OrderSearch so)
        //{
        //    try
        //    {
        //        var data = _isaleorder.GetViewSaleOrderSheetClose(so).Result;
        //        return PartialView("_OrderSheetCloseList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderSheetCloseList_Partial " + ex.Message);
        //    }
        //}

        public JsonResult DeleteOrderSheetClose(int id)
        {
            try
            {
                var result = _isaleorder.DeleteOrderSheetClose(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteOrderSheetClose " + ex.Message);
            }
        }

        public ActionResult OrderSheetClose()
        {
            try
            {
                SO = new Models.SaleOrderModel();
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.OrderNoList = Helper.FillDropDownList_Empty();
                SO.CloseDate = DateTime.Now.Date;
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("OrderSheetClose " + ex.Message);
            }
        }
        public ActionResult GetSaleOrderDetails(long orderid)
        {
            try
            {
                //List<ViewSaleOrderDetails> _order = new List<ViewSaleOrderDetails>();
                List<ViewBalanceOrderWithScanQty> _order = new List<ViewBalanceOrderWithScanQty>();
                _order = _isaleorder.GetSaleOrderDetails(orderid).Result;
                return PartialView("_SaleOrderDetails", _order);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderDetails " + ex.Message);
            }
        }

        public JsonResult GetOrderNoListForClose(long buyerid)
        {
            try
            {
                return Json(_isaleorder.GetOrderNoListForClose(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetOrderNoList " + ex.Message);
            }
        }
        #endregion

        public ActionResult BalanceOrderForWP()
        {
            try
            {
                SO = new Models.SaleOrderModel();
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.OrderCloseStatusList = Helper.FillDropDownList_OrderCloseStatus();
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                SO.DeliveryDateFrom = DateTime.Now.Date;
                SO.DeliveryDateTo = DateTime.Now.Date;
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataBalWP(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadDataBalWP(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForWP_Partial " + ex.Message);
            }
        }

        [HttpPost, ActionName("BalanceOrderForWP_Partial")]
        public ActionResult BalanceOrderForWP_Partial(OrderSearch so)
        {
            try
            {
                so.IsShoesOrder = 1; // view all order
                var data = _isaleorder.GetViewBalanceOrderForWP(so).Result;
                return PartialView("_BalanceOrderForWP", data);
            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForWP_Partial " + ex.Message);
            }
        }

        //[Route("BalanceOrderForDispatchReport/{id}")]
        public ActionResult BalanceOrderForDispatchReport(int id)
        {
            try
            {
                SO = new SaleOrderModel();
                SO.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                SO.DeliveryDateFrom = DateTime.Now.Date;
                SO.DeliveryDateTo = DateTime.Now.Date;
                SO.ReportType = id;
                HttpContext.Session.SetInt32("ReportType", id);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForDispatchReport " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataBalDispatch(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadDataBalDispatch(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForWP_Partial " + ex.Message);
            }
        }
        [HttpPost, ActionName("BalanceOrderForDispatchReport_Partial")]
        public ActionResult BalanceOrderForDispatchReport_Partial(OrderSearch so)
        {
            try
            {
                var data = _isaleorder.GetViewBalanceOrderForDispatchReport(so).Result;
                HttpContext.Session.SetInt32("ReportType", so.ReportType);
                return PartialView("_BalanceOrderForDispatchReport", data);
            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForDispatchReport_Partial " + ex.Message);
            }
        }
        public JsonResult RefreshModeOfShipment()
        {
            try
            {
                return Json(_isaleorder.FOBCIFList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshModeOfShipment " + ex.Message);
            }
        }
        //public JsonResult GetPartyCodeList(long branchid)
        //{
        //    try
        //    {
        //        return Json(_isaleorder.GetPartyCodeList(branchid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetSizeList " + ex.Message);
        //    }
        //}

        public ActionResult SaleOrderMasterList()
        {
            try
            {
                char c = 'A';
                int abc = char.ToUpper(c) - 64; // 1
                int yr = DateTime.Now.Year;
                string yr3digit = yr.ToString().Substring(2, 1);
                string yr4digit = yr.ToString().Substring(3, 1);
                string yrcode = "";
                Char c1;
                Char c2;
                c1 = (Char)((64) + Convert.ToInt16(yr3digit));
                c2 = (Char)((64) + Convert.ToInt16(yr4digit));
                yrcode += c1.ToString() + c2.ToString();


                SO = new Models.SaleOrderModel();
                SO.PartyList = Helper.FillDropDownList_Empty();
                SO.OrderCloseStatusList = Helper.FillDropDownList_OrderCloseStatus();
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                SO.DeliveryDateFrom = DateTime.Now.Date;
                SO.DeliveryDateTo = DateTime.Now.Date;
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerNameList().Result);
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);

                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadMasterData(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadMasterData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        public ActionResult GetBuyerDetails(long buyerid)
        {
            try
            {
                ViewBuyerDetails _buyer = new ViewBuyerDetails();
                _buyer = _isaleorder.GetBuyerDetails(buyerid).Result;
                return Json(new { Success = true, _buyer });
            }
            catch (Exception ex)
            {
                // Return error as JSON
                return Json(new { Success = false, ErrorMessage = "GetBuyerDetails: " + ex.Message });
            }
        }

        public ActionResult GetBranchDetails(long branchid)
        {
            try
            {
                ViewBranchDetails _branch = new ViewBranchDetails();
                _branch = _isaleorder.GetBranchDetails(branchid).Result;
                return Json(new { Success = true, _branch });
            }
            catch (Exception ex)
            {
                // Return error as JSON
                return Json(new { Success = false, ErrorMessage = "GetBuyerDetails: " + ex.Message });
            }
        }

        //public JsonResult GetRMDetails(int ritemid)
        //{
        //    try
        //    {
        //        return Json(_ipo.GetRMDetails(ritemid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetRMDetails " + ex.Message);
        //    }
        //}
        public JsonResult GetTaxRate(int taxid)
        {
            try
            {
                return Json(_isaleorder.GetTaxRate(taxid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetTaxRate " + ex.Message);
            }
        }
        public JsonResult GetAmtinWords(string value)
        {
            try
            {
                return Json(Helper.ConvertDoubletoWords(value));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }

        public JsonResult RefreshBranch()
        {
            try
            {
                return Json(_isaleorder.GetBranchList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBranch " + ex.Message);
            }
        }

        public JsonResult GetProductCodesByBrand(long brandid)
        {
            try
            {
                return Json(_isaleorder.GetProductCodesByBrand(brandid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCodesByBrand " + ex.Message);
            }
        }
        public JsonResult GetProductCodesByThickness(long thicknessid)
        {
            try
            {
                return Json(_isaleorder.GetProductCodesByThickness(thicknessid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCodesByThickness " + ex.Message);
            }
        }

        public JsonResult GetProductCodesByBrandAndThick(long brandid, long thicknessid)
        {
            try
            {
                return Json(_isaleorder.GetProductCodesByBrandAndThick(brandid, thicknessid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCodesByThickness " + ex.Message);
            }
        }

        //public ActionResult OrderListForApproval()
        //{
        //    try
        //    {
        //        List<ViewSaleOrder> _lstViewSaleOrder = new List<ViewSaleOrder>();
        //        _lstViewSaleOrder = _isaleorder.OrderListForApproval().Result;
        //        return View(_lstViewSaleOrder);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderListForApproval " + ex.Message);
        //    }
        //}
        public ActionResult OrderListForApproval()
        {
            try
            {
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("OrderListForApproval " + ex.Message);
            }
        }

        public ActionResult OrderListForApproval_Partial(OrderSearch _Obj)
        {
            try
            {
                List<ViewSaleOrder> _lstViewSaleOrder = _isaleorder.OrderListForApproval(_Obj).Result;
                return View("_OrderListForApproval", _lstViewSaleOrder);
            }
            catch (Exception ex)
            {
                return Json("_OrderListForApproval" + ex.Message);
            }
        }

        //public ActionResult OrderListForApproval_Partial()
        //{
        //    try
        //    {
        //        List<ViewSaleOrder> _lstViewSaleOrder = new List<ViewSaleOrder>();
        //        _lstViewSaleOrder = _isaleorder.OrderListForApproval().Result;
        //        return View(_lstViewSaleOrder);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderListForApproval" + ex.Message);
        //    }
        //}
        public JsonResult PutApprovedStatus(long orderid)
        {
            try
            {
                SaleOrderMaster _SaleOrderMaster = new SaleOrderMaster();
                _SaleOrderMaster.OrderMasterID = orderid;
                _SaleOrderMaster.IsApproved = 1;
                _SaleOrderMaster.ApprovedBy = HttpContext.Session.GetInt32("userid").Value;
                _SaleOrderMaster.ApprovedDate = DateTime.Now;
                return Json(_isaleorder.PutApprovedStatus(_SaleOrderMaster).Result);
            }
            catch (Exception ex)
            {
                return Json("PutPOStatus " + ex.Message);
            }
        }
        public ActionResult OrderStockReservation()
        {
            try
            {
                OrderReservationModel _oOrderReservationModel = new OrderReservationModel();
                _oOrderReservationModel.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerNameList().Result);
                _oOrderReservationModel.OrderNoList = Helper.FillDropDownList_Empty();
                return View(_oOrderReservationModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }
        public JsonResult GetSaleOrderList(long BuyerId)
        {
            try
            {
                return Json(_isaleorder.GetSaleOrderList(BuyerId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }
        public ActionResult OrderStockReservation_Partial(long OrderId)
        {
            try
            {
                List<ViewSaleOrderDetails> _lstViewSaleOrderDetails = new List<ViewSaleOrderDetails>();
                _lstViewSaleOrderDetails = _isaleorder.OrderStockReservation(OrderId).Result;
                return PartialView("_OrderStockReservation", _lstViewSaleOrderDetails);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderDetails " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult SaveStockReservation([FromBody] OrderReservationModel ORM)
        {
            try
            {
                bool status = false;
                OrderStockReservationMaster _oOrderStockReservationMaster = new OrderStockReservationMaster();

                _oOrderStockReservationMaster.OrderId = ORM.OrderId;
                _oOrderStockReservationMaster.BuyerId = ORM.BuyerId;
                _oOrderStockReservationMaster.SessionYear = Helper.Create_Sort_Session();
                _oOrderStockReservationMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oOrderStockReservationMaster.EntryDate = DateTime.Now.Date;
                _oOrderStockReservationMaster.OrderStockReservationDate = DateTime.Now.Date;

                OrderStockReservationChild _oOrderStockReservationChild;
                List<OrderStockReservationChild> icollection = new List<OrderStockReservationChild>();
                for (int i = 0; i < ORM.OrderReservationChildModel.Count; i++)
                {
                    _oOrderStockReservationChild = new OrderStockReservationChild();
                    _oOrderStockReservationChild.ReservationChildId = 0;
                    _oOrderStockReservationChild.ReservationMasterId = 0;
                    _oOrderStockReservationChild.ProductId = ORM.OrderReservationChildModel[i].ProductId;
                    _oOrderStockReservationChild.BrandId = ORM.OrderReservationChildModel[i].BrandId;
                    _oOrderStockReservationChild.GradeCode = ORM.OrderReservationChildModel[i].GradeCode;
                    _oOrderStockReservationChild.OrderQuantity = ORM.OrderReservationChildModel[i].OrderQuantity;
                    _oOrderStockReservationChild.ReserveQuantity = ORM.OrderReservationChildModel[i].ReserveQuantity;
                    _oOrderStockReservationChild.Balance = ORM.OrderReservationChildModel[i].Balance;

                    lock (icollection)
                    {
                        icollection.Add(_oOrderStockReservationChild);
                    }
                }
                _oOrderStockReservationMaster.OrderStockReservationChild = icollection;
                string result = "";
                result = _isaleorder.Post(_oOrderStockReservationMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult UnreserveStock(int orderid, int fitemid, int buyerid)
        {
            try
            {
                var result = _isaleorder.UnreserveStock(orderid, fitemid, buyerid);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("" + ex.Message);
            }
        }

        public ActionResult BalanceOrderForProduction()
        {
            try
            {
                SaleOrderModel _oSaleOrderModel = new SaleOrderModel();
                _oSaleOrderModel.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerNameList().Result);
                _oSaleOrderModel.OrderNoList = Helper.ConvertObjectToSelectList(_isaleorder.GetOrderListForPrdPlan().Result);
                _oSaleOrderModel.ProductCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetProductList(0).Result);
                _oSaleOrderModel.ThicknessList = Helper.ConvertObjectToSelectList(_isaleorder.GetThicknessList().Result);
                _oSaleOrderModel.MasterFinishList = Helper.ConvertObjectToSelectList(_isaleorder.GetMasterFinish().Result);
                _oSaleOrderModel.MasterCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetMasterCodeList().Result);
                return View(_oSaleOrderModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }

        //public ActionResult BalanceOrderForProduction_Partial(OrderSearch _Obj)
        //{
        //    try
        //    {
        //        //List<ViewOrderStockReservation> result = _isaleorder.BalanceOrderForProduction(_Obj).Result;
        //        List<ViewBalanceOrderForProduction> result = _isaleorder.BalanceOrderForProduction(_Obj).Result;
        //        return View("_BalanceOrderForProduction", result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_BalanceOrderForProduction" + ex.Message);
        //    }
        //}

        [HttpPost]
        public ActionResult LoadDataBalanceOrderForProduction(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.BalanceOrderForProduction(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        #region Order Priority
        public ActionResult CreateOrderProductionPriority()
        {
            try
            {
                OrderProductionPriorityModel _oOrderProductionPriorityModel = new OrderProductionPriorityModel();
                _oOrderProductionPriorityModel.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                _oOrderProductionPriorityModel.OrderNoList = Helper.FillDropDownList_Empty();


                //SO.OrderCloseStatusList = Helper.FillDropDownList_OrderCloseStatus();

                _oOrderProductionPriorityModel.OrderProductionPriorityDate = DateTime.Now.Date;

                return View(_oOrderProductionPriorityModel);
            }
            catch (Exception ex)
            {
                return Json("CreateOrderProductionPriority " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateOrderProductionPriority(OrderProductionPriorityModel _oOrderProductionPriorityModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    OrderProductionPriority _oOrderProductionPriority = new OrderProductionPriority();

                    _oOrderProductionPriority.SessionYear = Helper.Create_Session();
                    _oOrderProductionPriority.UserID = HttpContext.Session.GetInt32("userid").Value;
                    _oOrderProductionPriority.EntryDate = DateTime.Now.Date;
                    _oOrderProductionPriority.BuyerId = _oOrderProductionPriorityModel.BuyerId;
                    _oOrderProductionPriority.OrderMasterID = _oOrderProductionPriorityModel.OrderMasterID;
                    _oOrderProductionPriority.Priority = _oOrderProductionPriorityModel.Priority;
                    _oOrderProductionPriority.OrderProductionPriorityDate = _oOrderProductionPriorityModel.OrderProductionPriorityDate;

                    string result = _isaleorder.PostOrderProduction(_oOrderProductionPriority).Result;
                    ModelState.Clear();
                    return Ok(result);

                }
                return View();
            }
            catch (Exception ex)
            {
                return Json("CreateOrderProductionPriority " + ex.Message);
            }
        }
        public JsonResult GetOrderProductionList(long buyerid)
        {
            try
            {
                return Json(_isaleorder.GetOrderProductionList(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetOrderProductionList " + ex.Message);
            }
        }

        public ActionResult OrderProductionList()
        {
            try
            {
                OrderProductionPriorityModel _oOrderProductionPriorityModel = new OrderProductionPriorityModel();
                _oOrderProductionPriorityModel.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                _oOrderProductionPriorityModel.OrderNoList = Helper.FillDropDownList_Empty();


                _oOrderProductionPriorityModel.OrderProductionPriorityDateFrom = DateTime.Now.Date;
                _oOrderProductionPriorityModel.OrderProductionPriorityDateTo = DateTime.Now.Date;

                return View(_oOrderProductionPriorityModel);
            }
            catch (Exception ex)
            {
                return Json("OrderProductionList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataOrder(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadDataOrder(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(new { recordsFiltered = 0, recordsTotal = 0, data = "" });

            }
        }
        public ActionResult EditOrderProductionPriority(int id)
        {
            try
            {
                OrderProductionPriorityModel _oOrderProductionPriorityModel = new OrderProductionPriorityModel();

                ViewOrderProductionPriority _oViewOrderProductionPriority = new ViewOrderProductionPriority();
                _oViewOrderProductionPriority = _isaleorder.ViewProductionPriority(id).Result;
                _oOrderProductionPriorityModel.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                //_oOrderProductionPriorityModel.OrderNoList = Helper.FillDropDownList_Empty();
                _oOrderProductionPriorityModel.OrderNoList = Helper.ConvertObjectToSelectList(_isaleorder.OrderNoList(_oViewOrderProductionPriority.BuyerId).Result);


                _oOrderProductionPriorityModel.OrderProductionPriorityId = _oViewOrderProductionPriority.OrderProductionPriorityId;
                _oOrderProductionPriorityModel.BuyerId = _oViewOrderProductionPriority.BuyerId;
                _oOrderProductionPriorityModel.OrderMasterID = _oViewOrderProductionPriority.OrderMasterID;
                _oOrderProductionPriorityModel.OrderProductionPriorityDate = _oViewOrderProductionPriority.OrderProductionPriorityDate;
                _oOrderProductionPriorityModel.Priority = _oViewOrderProductionPriority.Priority;

                return View(_oOrderProductionPriorityModel);
            }
            catch (Exception ex)
            {
                return Json("EditOrderProductionPriority " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditOrderProductionPriority")]
        public IActionResult EditOrderProductionPriority(OrderProductionPriorityModel _oOrderProductionPriorityModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    OrderProductionPriority _oOrderProductionPriority = new OrderProductionPriority();
                    _oOrderProductionPriority.OrderProductionPriorityId = _oOrderProductionPriorityModel.OrderProductionPriorityId;
                    _oOrderProductionPriority.OrderProductionPriorityDate = _oOrderProductionPriorityModel.OrderProductionPriorityDate;
                    _oOrderProductionPriority.BuyerId = _oOrderProductionPriorityModel.BuyerId;
                    _oOrderProductionPriority.OrderMasterID = _oOrderProductionPriorityModel.OrderMasterID;
                    _oOrderProductionPriority.Priority = _oOrderProductionPriorityModel.Priority;

                    string result = _isaleorder.PutOrderProduction(_oOrderProductionPriority).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_oOrderProductionPriorityModel);
            }
            catch (Exception ex)
            {
                return Json("EditOrderProductionPriority " + ex.Message);
            }
        }

        public ActionResult DeleteOrderProduction(int id)
        {
            try
            {
                _isaleorder.Delete(id);
                return RedirectToAction("OrderProductionList");
            }
            catch (Exception ex)
            {
                return Json("DeleteOrderProduction " + ex.Message);
            }
        }
        public ActionResult OrderProductionPriority_Partial(long id)
        {
            try
            {
                List<ViewSaleOrderDetails> _lstViewSaleOrderDetails = new List<ViewSaleOrderDetails>();
                _lstViewSaleOrderDetails = _isaleorder.OrderProductionPriorityList(id).Result;
                return View("_OrderProductionPriorityList", _lstViewSaleOrderDetails);
            }
            catch (Exception ex)
            {
                return Json("OrderProductionPriority_Partial" + ex.Message);
            }
        }
        #endregion
        //Order Vs stocks
        public ActionResult OrderVsStocks()
        {
            try
            {
                BalanceSaleOrderListForProductionModel _oBalanceSaleOrderListForProductionModel = new BalanceSaleOrderListForProductionModel();
                _oBalanceSaleOrderListForProductionModel.OrderNoList = Helper.ConvertObjectToSelectList(_isaleorder.GetOrderNoList(0).Result);
                _oBalanceSaleOrderListForProductionModel.ProductCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetProductList(0).Result);
                _oBalanceSaleOrderListForProductionModel.ColorList = Helper.ConvertObjectToSelectList(_isaleorder.GetColorList().Result);

                _oBalanceSaleOrderListForProductionModel.FitemCategoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetProCategoryList().Result);
                //   _oBalanceSaleOrderListForProductionModel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetAllProSubCategoryList().Result);
                _oBalanceSaleOrderListForProductionModel.FitemSubCategoryList = Helper.FillDropDownList_Empty();

                _oBalanceSaleOrderListForProductionModel.FinishsList = Helper.ConvertObjectToSelectList(_isaleorder.GetFinishList().Result);
                _oBalanceSaleOrderListForProductionModel.ItemCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetItemCodeList().Result);
                _oBalanceSaleOrderListForProductionModel.ThicknessList = Helper.ConvertObjectToSelectList(_isaleorder.GetThicknessList().Result);
                return View(_oBalanceSaleOrderListForProductionModel);
            }
            catch (Exception ex)
            {
                return Json("OrderVsStocks" + ex.Message);
            }
        }
        //public ActionResult OrderVsStocks()
        //{
        //    try
        //    {
        //        BalanceSaleOrderListForProductionModel _oBalanceSaleOrderListForProductionModel = new BalanceSaleOrderListForProductionModel();
        //        _oBalanceSaleOrderListForProductionModel.OrderNoList = Helper.ConvertObjectToSelectList(_isaleorder.GetOrderNoList(0).Result);
        //        _oBalanceSaleOrderListForProductionModel.ProductCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetProductList(0).Result);
        //        return View(_oBalanceSaleOrderListForProductionModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderVsStocks" + ex.Message);
        //    }
        //}

        [HttpPost]
        public ActionResult LoadDataOrderVsStocks(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadDataOrderVsStocks(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(new { recordsFiltered = 0, recordsTotal = 0, data = "" });
            }
        }
        public ActionResult SaleOrderSummary()
        {
            try
            {
                SO = new Models.SaleOrderModel();

                SO.BrandList = Helper.ConvertObjectToSelectList(_isaleorder.GetBrandList().Result);
                SO.OrderNoList = Helper.ConvertObjectToSelectList(_isaleorder.GetOrderNoList().Result);
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.ThicknessList = Helper.ConvertObjectToSelectList(_isaleorder.GetThicknessList().Result);
                SO.ProductCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetProductList(0).Result);
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderSummary " + ex.Message);
            }
        }
        public ActionResult BalanceOrderForDispatch()
        {
            try
            {
                SO = new SaleOrderModel();
                SO.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                // SO.OrderNoList = Helper.ConvertObjectToSelectList(_isaleorder.GetOrderNoList().Result);
                SO.OrderNoList = Helper.FillDropDownList_Empty();
                SO.ProductCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetProductList(0).Result);
                SO.MasterFinishList = Helper.ConvertObjectToSelectList(_isaleorder.GetMasterFinishList().Result);
                SO.MasterCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetMasterCodeList().Result);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForDispatch " + ex.Message);
            }
        }

        public ActionResult BalanceOrderForDispatch_Partial(OrderSearch _Obj)
        {
            try
            {
                List<ViewBalanceOrderWithScanQty> result = _isaleorder.LoadDataBalForDispatch(_Obj).Result;
                return PartialView("_BalanceOrderForDispatch", result);
            }
            catch (Exception ex)
            {
                return Json("_BalanceOrderForDispatch" + ex.Message);
            }
        }
        //[HttpPost]
        //public ActionResult LoadDataBalForDispatch(OrderSearch _Obj)
        //{
        //    try
        //    {
        //        _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
        //        _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
        //        _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
        //        _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
        //        _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
        //        _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

        //        var result = _isaleorder.LoadDataBalDispatch(_Obj).Result;
        //        return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("BalanceOrderForWP_Partial " + ex.Message);
        //    }
        //}
        [HttpPost]
        public JsonResult UpdateScanQty([FromBody] DispatchChild _model)
        {
            try
            {
                string result = "";
                result = _isaleorder.UpdateScanQty(_model).Result;
                return Json(new { StatusCode = 200, message = result });
                //return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save" + ex.Message);
            }
        }
        public ActionResult DeleteSaleOrder(int id)
        {
            try
            {
                var userid = HttpContext.Session.GetInt32("userid").Value;
                var result = _isaleorder.Delete(id, userid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteSaleOrder " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult UpdateOrderChild([FromBody] SaleOrderChild model)
        {
            try
            {
                string result = "";
                result = _isaleorder.UpdateOrderChild(model).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        [HttpDelete]
        public ActionResult DeleteSaleOrderChild(int ordermasterid, int orderchildid)
        {
            try
            {
                var result = _isaleorder.DeleteSaleOrderChild(ordermasterid, orderchildid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteSaleOrder " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult SaveOrderChild([FromBody] SaleOrderChildModel SoCM)
        {
            try
            {
                SaleOrderChild _orderchild = new SaleOrderChild();
                _orderchild.OrderChildID = SoCM.OrderChildID;
                _orderchild.OrderMasterID = SoCM.OrderMasterID;
                _orderchild.FitemId = SoCM.FitemId;
                _orderchild.Qty = SoCM.Qty;
                _orderchild.Size = 0;
                _orderchild.Price = SoCM.Price;
                _orderchild.Amount = SoCM.Amount;
                _orderchild.ChildDeliveryDate = DateTime.Now.Date;
                _orderchild.ChildMyDeliveryDate = DateTime.Now.Date;
                _orderchild.TransportId = 0;
                _orderchild.TaxId = SoCM.TaxId;
                _orderchild.IGSTPer = SoCM.IGSTPer;
                _orderchild.IGSTAmt = SoCM.IGSTAmt;
                _orderchild.CGSTPer = SoCM.CGSTPer;
                _orderchild.CGSTAmt = SoCM.CGSTAmt;
                _orderchild.SGSTPer = SoCM.SGSTPer;
                _orderchild.SGSTAmt = SoCM.SGSTAmt;
                _orderchild.AmtAfterTax = SoCM.AmtAfterTax;
                _orderchild.DiscountPerSheet = SoCM.DiscountPerSheet;
                _orderchild.GradeCode = SoCM.GradeCode;
                _orderchild.TaxExcludedOrIncluded = SoCM.TaxExcludedOrIncluded;
                if (SoCM.OrderChildRemark == "") { _orderchild.OrderChildRemark = "-"; }
                else { _orderchild.OrderChildRemark = SoCM.OrderChildRemark; }
                _orderchild.SNo = SoCM.SNo;

                string result = "";
                result = _isaleorder.PostOrderChild(_orderchild).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        [HttpPost]
        [Route("UpdateOrderMaster")]
        public JsonResult UpdateOrderMaster([FromBody] SaleOrderModel SoM)
        {
            try
            {
                SaleOrderMaster saleorder = new SaleOrderMaster();
                saleorder.OrderMasterID = SoM.OrderMasterID;
                saleorder.SNo = SoM.SNo;
                saleorder.BranchId = SoM.BranchId;
                saleorder.BuyerId = SoM.BuyerId;
                saleorder.VoucherNo = SoM.VoucherNo;
                saleorder.RefrenceNo = SoM.RefrenceNo;
                saleorder.ValidUPTo = SoM.ValidUPTo;
                saleorder.Consignee = SoM.Consignee;
                saleorder.OrderDate = SoM.OrderDate;
                saleorder.TYPE = SoM.Type;
                saleorder.CreditDays = SoM.CreditDays;
                saleorder.TermsAndConditions = SoM.TermsAndCondition;
                saleorder.Remark = SoM.Remark;
                saleorder.TotalIGST = SoM.TotalIGST;
                saleorder.TotalCGST = SoM.TotalCGST;
                saleorder.TotalSGST = SoM.TotalSGST;
                saleorder.AMTWords = Helper.ConvertDoubletoWords((SoM.NetAmount).ToString());
                saleorder.TotalQty = SoM.TotalQty;
                saleorder.RMTotal = SoM.RMTotal;
                saleorder.TaxAmount = SoM.TaxAmount;
                saleorder.TotalAmtAfterTax = SoM.TotalAmtAfterTax;
                saleorder.SH = SoM.SH;
                saleorder.Freight = SoM.Freight;
                saleorder.Other = SoM.Other;
                saleorder.TaxId = SoM.TaxId;
                saleorder.RoundOff = SoM.RoundOff;
                saleorder.NetAmount = SoM.NetAmount;
                saleorder.TotalAmount = SoM.TotalAmount;
                saleorder.FreightTaxId = SoM.FreightTaxId;
                saleorder.FreightTaxPer = SoM.FreightTaxPer;
                saleorder.AfterTaxFreightAmt = SoM.AfterTaxFreightAmt;
                saleorder.FactoryId = SoM.FactoryId;
                string result = "";
                result = _isaleorder.UpdateSaleOrderMaster(saleorder).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult SaleOrderMasterListForUser()
        {
            try
            {
                SO = new SaleOrderModel();
                SO.PartyList = Helper.FillDropDownList_Empty();
                SO.OrderCloseStatusList = Helper.FillDropDownList_OrderCloseStatus();
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                SO.OrderApprovedDateFrom = DateTime.Now.Date;
                SO.OrderApprovedDateTo = DateTime.Now.Date;
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerNameList().Result);
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                SO.OrderApprovedStatusList = Helper.FillDropDownList_ApprovedStatusList();
                SO.OrderApprovedStatusId = 2;
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderMasterListForUser" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadMasterDataForUser(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadMasterData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        public ActionResult SaleOrderListForUser()
        {
            try
            {
                SO = new SaleOrderModel();
                SO.PartyList = Helper.FillDropDownList_Empty();
                SO.OrderCloseStatusList = Helper.FillDropDownList_OrderCloseStatus();
                SO.OrderdateFrom = DateTime.Now.Date;
                SO.OrderDateTo = DateTime.Now.Date;
                SO.DeliveryDateFrom = DateTime.Now.Date;
                SO.DeliveryDateTo = DateTime.Now.Date;
                SO.PartyList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                SO.FactoryList = Helper.ConvertObjectToSelectList(_isaleorder.GetFactoryList().Result);
                SO.MasterCodeList = Helper.ConvertObjectToSelectList(_isaleorder.GetMasterCodeList().Result);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataForUserList(OrderSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isaleorder.LoadPo(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        public JsonResult CancelOrder(long orderid,string remarks)
        {
            try
            {
                var userid = HttpContext.Session.GetInt32("userid").Value;
                return Json(_isaleorder.CancelOrder(orderid, userid, remarks).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRMReviewStatus " + ex.Message);
            }
        }
        public ActionResult UpdatedOrderList()
        {
            try
            {
                SO = new SaleOrderModel();
                SO.BuyerList = Helper.ConvertObjectToSelectList(_isaleorder.GetBuyerCodeList().Result);
                return View(SO);
            }
            catch (Exception ex)
            {
                return Json("UpdatedOrderList " + ex.Message);
            }
        }

        public JsonResult GetSubCategoryList(long catid)
        {
            try
            {
                return Json(_isaleorder.GetProSubCategoryList(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategoryList " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult UpdateSaleOrderRecord([FromBody] SaleOrderModel SoM)
        {
            try
            {
                SaleOrderMaster saleorder = new SaleOrderMaster();
                saleorder.OrderMasterID = SoM.OrderMasterID;
                saleorder.RefrenceNo = SoM.RefrenceNo;
                saleorder.BuyerId = SoM.BuyerId;
                saleorder.IssuedById = SoM.IssuedById;
                saleorder.OrderDate = SoM.OrderDate;
                saleorder.DeliveryDate = DateTime.Now.Date;
                saleorder.MyDeliveryDate = DateTime.Now.Date;
                saleorder.OrderEntryDate = DateTime.Now;
                saleorder.PRDApprovalDate = DateTime.Now.Date;
                saleorder.PRDStartDate = DateTime.Now.Date;
                saleorder.TotalQty = SoM.TotalQty;
                saleorder.TotalAmount = SoM.TotalAmount;
                saleorder.CancelStatus = 0;
                saleorder.SessionYear = Helper.Create_Sort_Session();
                saleorder.UserID = HttpContext.Session.GetInt32("userid").Value;
                saleorder.EntryDate = DateTime.Now;
                saleorder.BranchId = SoM.BranchId;
                saleorder.Consignee = SoM.Consignee;
                saleorder.VoucherNo = SoM.VoucherNo;
                saleorder.ValidUPTo = SoM.ValidUPTo;
                saleorder.TYPE = SoM.Type;
                saleorder.CreditDays = SoM.CreditDays;
                saleorder.TermsAndConditions = SoM.TermsAndCondition;
                saleorder.TotalIGST = SoM.TotalIGST;
                saleorder.TotalCGST = SoM.TotalCGST;
                saleorder.TotalSGST = SoM.TotalSGST;
                saleorder.AMTWords = SoM.Amtwords;
                saleorder.RMTotal = SoM.RMTotal;
                saleorder.TaxAmount = SoM.TaxAmount;
                saleorder.TotalAmtAfterTax = SoM.TotalAmtAfterTax;
                saleorder.SH = SoM.SH;
                saleorder.Freight = SoM.Freight;
                saleorder.Other = SoM.Other;
                saleorder.TaxId = SoM.TaxId;
                saleorder.RoundOff = SoM.RoundOff;
                saleorder.NetAmount = SoM.NetAmount;
                saleorder.AMTWords = SoM.Amtwords;
                saleorder.FreightTaxId = SoM.FreightTaxId;
                saleorder.FreightTaxPer = SoM.FreightTaxPer;
                saleorder.AfterTaxFreightAmt = SoM.AfterTaxFreightAmt;
                saleorder.FactoryId = SoM.FactoryId;

                SaleOrderChild _orderchild;
                List<SaleOrderChild> icollection = new List<SaleOrderChild>();
                for (int i = 0; i < SoM.SaleOrderChildModel.Count; i++)
                {
                    _orderchild = new SaleOrderChild();
                    _orderchild.OrderChildID = SoM.SaleOrderChildModel[i].OrderChildID;
                    _orderchild.OrderMasterID = SoM.OrderMasterID;
                    _orderchild.FitemId = SoM.SaleOrderChildModel[i].FitemId;
                    _orderchild.Qty = SoM.SaleOrderChildModel[i].Qty;
                    _orderchild.Size = 0;
                    _orderchild.Price = SoM.SaleOrderChildModel[i].Price;
                    _orderchild.Amount = SoM.SaleOrderChildModel[i].Amount;
                    _orderchild.ChildDeliveryDate = DateTime.Now.Date;
                    _orderchild.ChildMyDeliveryDate = DateTime.Now.Date;
                    _orderchild.TransportId = 0;
                    _orderchild.TaxId = SoM.SaleOrderChildModel[i].TaxId;
                    _orderchild.IGSTPer = SoM.SaleOrderChildModel[i].IGSTPer;
                    _orderchild.IGSTAmt = SoM.SaleOrderChildModel[i].IGSTAmt;
                    _orderchild.CGSTPer = SoM.SaleOrderChildModel[i].CGSTPer;
                    _orderchild.CGSTAmt = SoM.SaleOrderChildModel[i].CGSTAmt;
                    _orderchild.SGSTPer = SoM.SaleOrderChildModel[i].SGSTPer;
                    _orderchild.SGSTAmt = SoM.SaleOrderChildModel[i].SGSTAmt;
                    _orderchild.AmtAfterTax = SoM.SaleOrderChildModel[i].AmtAfterTax;
                    _orderchild.DiscountPerSheet = SoM.SaleOrderChildModel[i].DiscountPerSheet;
                    _orderchild.GradeCode = SoM.SaleOrderChildModel[i].GradeCode;
                    _orderchild.TaxExcludedOrIncluded = SoM.SaleOrderChildModel[i].TaxExcludedOrIncluded;
                    if (SoM.SaleOrderChildModel[i].OrderChildRemark == "") { _orderchild.OrderChildRemark = "-"; }
                    else { _orderchild.OrderChildRemark = SoM.SaleOrderChildModel[i].OrderChildRemark; }
                    lock (icollection)
                    {
                        icollection.Add(_orderchild);
                    }
                }
                saleorder.SaleOrderChild = icollection;
                string result = "";
                result = _isaleorder.UpdateSaleOrderRecord(saleorder).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("UpdateSaleOrderRecord " + ex.Message);
            }
        }

        public JsonResult GetTax(int taxid)
        {
            try
            {
                return Json(_isaleorder.GetTax(taxid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetTax" + ex.Message);
            }
        }

    }
}