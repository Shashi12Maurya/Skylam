using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Dispatch.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Web.Areas.PO.Models;
using MySqlX.XDevAPI.Common;

namespace ERP.Web.Areas.Dispatch.Controllers
{
    [AuthLogin]
    [Area("Dispatch")]
    public class DispatchController : Controller
    {
        DispatchModel _oDispatchModel = new DispatchModel();
        IHostingEnvironment _env;
        IDispatchContract _idispatch;

        public DispatchController(IHostingEnvironment env, IDispatchContract dispatch)
        {
            _env = env;
            _idispatch = dispatch;
        }

        public ActionResult CreateDispatch()
        {
            try
            {
                _oDispatchModel = new DispatchModel();
                _oDispatchModel.DispatchDate = DateTime.Now.Date;
                _oDispatchModel.BuyerList = Helper.ConvertObjectToSelectList(_idispatch.GetBuyerList().Result);
                _oDispatchModel.ProductList = Helper.FillDropDownList_Empty(); // Helper.ConvertObjectToSelectList(_idispatch.GetProductList(0).Result);
                _oDispatchModel.GradeList = Helper.ConvertObjectToSelectList(_idispatch.GetGradeList().Result);
                //_oDispatchModel.DispatchNo = _idispatch.GetNewDispatchNo().Result;
                _oDispatchModel.GetSaleOrderList = Helper.FillDropDownList_Empty();
                _oDispatchModel.DispatchNoList = Helper.FillDropDownList_Empty();
                return View(_oDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("CreateDispatch" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] DispatchModel model)
        {
            try
            {
                DispatchMaster _oDispatchMaster = new DispatchMaster();
                DispatchChild _oDispatchChild = new DispatchChild();
                List<DispatchChild> _listDispatchChild = new List<DispatchChild>();
                //_oDispatchMaster.DispatchNo = model.DispatchNo;
                //_oDispatchMaster.DispatchDate = model.DispatchDate;
                _oDispatchMaster.BuyerId = model.BuyerId;
                _oDispatchMaster.VehicleNo = model.VehicleNo;
                _oDispatchMaster.Driver = model.Driver;
                _oDispatchMaster.ContactNo = model.ContactNo;
                _oDispatchMaster.EntryDate = DateTime.Now.Date;
                _oDispatchMaster.SessionYear = Helper.Create_Session();
                _oDispatchMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oDispatchMaster.OrderId = model.OrderId;
                _oDispatchMaster.OrderNo = model.OrderNo;
                _oDispatchMaster.DispatchMasterId = model.DispatchMasterId;
                _oDispatchChild.QRCode = model.QRCode;
                _oDispatchChild.ProductId = model.ProductId;
                _oDispatchChild.GradeCode = model.GradeCode;
                _oDispatchChild.Quantity = model.Quantity;
                _oDispatchChild.OrderMasterId = model.OrderId;
                _oDispatchChild.ScanUserId = HttpContext.Session.GetInt32("userid").Value;
                _listDispatchChild.Add(_oDispatchChild);
                _oDispatchMaster.DispatchChild = _listDispatchChild;
                string result = "";
                result = _idispatch.Post(_oDispatchMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveCompleteDispatch([FromBody] DispatchMaster _oDispatchMaster)
        {
            try
            {
                string result = "";
                result = _idispatch.PostCompleteDispatch(_oDispatchMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult DispatchList()
        {
            try
            {
                _oDispatchModel = new DispatchModel();
                _oDispatchModel.BuyerList = Helper.ConvertObjectToSelectList(_idispatch.GetBuyerList().Result);
                _oDispatchModel.DateFrom = DateTime.Now;
                _oDispatchModel.DateTo = DateTime.Now;
                _oDispatchModel.DispatchCompleteDateFrom = DateTime.Now;
                _oDispatchModel.DispatchCompleteDateTo = DateTime.Now;
                _oDispatchModel.DispatchStatusList = Helper.FillDropDownList_DispatchStatusList();
                _oDispatchModel.DispatchStatusId = 3;//3 for all
                _oDispatchModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idispatch.GetItemCodeList().Result);
                _oDispatchModel.DispatchNoList = Helper.ConvertObjectToSelectList(_idispatch.GetDispatchNoList().Result);
                return View(_oDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(DispatchSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _idispatch.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        public ActionResult DispatchedProductList_Partial(long dispatchmasterid)
        {
            try
            {
                List<ViewDispatchProductListForScanForm> _lstViewDispatchProductList = new List<ViewDispatchProductListForScanForm>();
                _lstViewDispatchProductList = _idispatch.DispatchedProductList(dispatchmasterid).Result;
                return View("_DispatchedProductList", _lstViewDispatchProductList);
            }
            catch (Exception ex)
            {
                return Json("GetJobworkDetails" + ex.Message);
            }
        }

        public async Task<ActionResult> DispatchedData(long dispatchmasterid)
        {
            try
            {
                // Fetch the data asynchronously
                var _lstViewDispatchProductList = await _idispatch.DispatchedProductList(dispatchmasterid);

                // Return the data as JSON
                return Json(new { Success = true, Items = _lstViewDispatchProductList });
            }
            catch (Exception ex)
            {
                // Return error as JSON
                return Json(new { Success = false, ErrorMessage = "GetJobworkDetails: " + ex.Message });
            }
        }

        public JsonResult DeleteDispatchedProduct(long dispatchmasterid, long fitemid, int quantity, string gradecode)
        {
            try
            {
                int userid= HttpContext.Session.GetInt32("userid").Value;
                var result = _idispatch.DeleteDispatchedProduct(dispatchmasterid, fitemid, quantity,userid, gradecode).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }

        //public JsonResult DeleteQR(string qrcode)
        //{
        //    try
        //    {
        //        var result = _idispatch.DeleteQR(qrcode).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("Delete" + ex.Message);
        //    }
        //}

        [HttpPost]
        public JsonResult DeleteQR([FromBody] DispatchModel model)
        {
            try
            {
                DispatchMaster _oDispatchMaster = new DispatchMaster();
                DispatchChild _oDispatchChild = new DispatchChild();
                List<DispatchChild> _listDispatchChild = new List<DispatchChild>();
                _oDispatchMaster.BuyerId = model.BuyerId;
                _oDispatchMaster.OrderId = model.OrderId;
                _oDispatchMaster.DispatchMasterId = model.DispatchMasterId;
                // _oDispatchMaster.OrderNo = model.OrderNo;
                _oDispatchChild.QRCode = model.QRCode;
                _oDispatchChild.ScanUserId = HttpContext.Session.GetInt32("userid").Value;

                _listDispatchChild.Add(_oDispatchChild);
                _oDispatchMaster.DispatchChild = _listDispatchChild;
                string result = "";
                result = _idispatch.DeleteQR(_oDispatchMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteQR" + ex.Message);
            }
        }

        public async Task<ActionResult> GetDispatchMasterDetails(long buyerid, long orderid)
        {
            try
            {
                var DispatchMasterDetails = _idispatch.GetDispatchMasterDetails(buyerid, orderid).Result;
                return Json(DispatchMasterDetails);
            }
            catch (Exception ex)
            {
                // Return error as JSON
                return Json(new { Success = false, ErrorMessage = "GetJobworkDetails: " + ex.Message });
            }
        }

        public ActionResult DispatchReportArticleWise()
        {
            try
            {
                _oDispatchModel = new DispatchModel();
                _oDispatchModel.BuyerList = Helper.ConvertObjectToSelectList(_idispatch.GetBuyerList().Result);
                _oDispatchModel.BrandList = Helper.ConvertObjectToSelectList(_idispatch.GetBrandList().Result);
                _oDispatchModel.FinishList = Helper.ConvertObjectToSelectList(_idispatch.GetFinishList().Result);
                _oDispatchModel.CategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetProCategoryList().Result);
                _oDispatchModel.SubCategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetAllProSubCategoryList().Result);
                _oDispatchModel.ProductList = Helper.ConvertObjectToSelectList(_idispatch.GetProductList(0).Result);
                _oDispatchModel.DateFrom = DateTime.Now;
                _oDispatchModel.DateTo = DateTime.Now;
                _oDispatchModel.DispatchStatusList = Helper.FillDropDownList_DispatchStatusList();
                _oDispatchModel.DispatchStatusId = 3;//3 for all
                _oDispatchModel.ThicknessList = Helper.ConvertObjectToSelectList(_idispatch.GetThicknessList().Result);
                _oDispatchModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idispatch.GetItemCodeList().Result);
                _oDispatchModel.MasterFinishList = Helper.ConvertObjectToSelectList(_idispatch.GetMasterFinishList().Result);
                _oDispatchModel.DispatchCompleteDateFrom = DateTime.Now;
                _oDispatchModel.DispatchCompleteDateTo = DateTime.Now;
                _oDispatchModel.DispatchNoList = Helper.ConvertObjectToSelectList(_idispatch.GetDispatchNoList().Result);
                return View(_oDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("ispatchReportArticleWise" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataDispatchReportArticleWise(DispatchSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _idispatch.LoadDataDispatchReportArticleWise(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        public JsonResult GetSaleOrderList(long BuyerId)
        {
            try
            {
                return Json(_idispatch.GetSaleOrderList(BuyerId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }
        //public ActionResult GetOrderDetails_Partial(long[] orderids)
        //{
        //    try
        //    {
        //        List<ViewSaleOrderDetails> _oViewSaleOrderDetails = new List<ViewSaleOrderDetails>();
        //        _oViewSaleOrderDetails = _idispatch.GetOrderDetails(orderids).Result;
        //        return View("_OrderDetails", _oViewSaleOrderDetails);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetSaleOrderList " + ex.Message);
        //    }
        //}
        public ActionResult GetOrderDetails_Partial(long orderid)
        {
            try
            {
                List<ViewBalanceOrderWithDispatchQty> _lstViewBalanceOrderWithDispatchQty = new List<ViewBalanceOrderWithDispatchQty>();
                _lstViewBalanceOrderWithDispatchQty = _idispatch.GetOrderDetails(orderid).Result;
                return View("_OrderDetails", _lstViewBalanceOrderWithDispatchQty);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }
        //public ActionResult FillProduct(long[] orderids)
        //{
        //    try
        //    {
        //        return Json(_idispatch.FillProduct(orderids).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("FillProduct " + ex.Message);
        //    }
        //}
        public ActionResult FillProduct(long orderid)
        {
            try
            {
                return Json(_idispatch.FillProduct(orderid).Result);
            }
            catch (Exception ex)
            {
                return Json("FillProduct " + ex.Message);
            }
        }
        public ActionResult DeleteDispatch(long id)
        {
            try
            {
                int userid= HttpContext.Session.GetInt32("userid").Value;
                var result = _idispatch.DeleteDispatch(id, userid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public JsonResult GetDispatchData(long buyerid,long orderid)
        {
            try
            {
                var data = _idispatch.GetDispatchData(buyerid,orderid).Result;
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }
        public ActionResult DispatchedQRList_Partial(long dispatchmasterid)
        {
            try
            {
                List<ViewDispatchQR> _lstViewDispatchQR = new List<ViewDispatchQR>();
                _lstViewDispatchQR = _idispatch.DispatchedQRList(dispatchmasterid).Result;
                return View("_DispatchedQRList", _lstViewDispatchQR);
            }
            catch (Exception ex)
            {
                return Json("DispatchedQRList_Partial" + ex.Message);
            }
        }

        public ActionResult DispatchCompleteReportArticleWise()
        {
            try
            {
                _oDispatchModel = new DispatchModel();
                _oDispatchModel.CategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetProCategoryList().Result);
                _oDispatchModel.SubCategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetAllProSubCategoryList().Result);
                _oDispatchModel.ProductList = Helper.ConvertObjectToSelectList(_idispatch.GetProductList(0).Result);
                _oDispatchModel.DispatchCompleteDateFrom = DateTime.Now;
                _oDispatchModel.DispatchCompleteDateTo = DateTime.Now;
                return View(_oDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("DispatchCompleteReportArticleWise" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataDispatchCompleteReportArticleWise(DispatchSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _idispatch.LoadDataDispatchCompleteReportArticleWise(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult DispatchSummaryDateWise()
        {
            try
            {
                _oDispatchModel = new DispatchModel();
                _oDispatchModel.BuyerList = Helper.ConvertObjectToSelectList(_idispatch.GetBuyerList().Result);
                _oDispatchModel.DateFrom = DateTime.Now;
                _oDispatchModel.DateTo = DateTime.Now;
                return View(_oDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("QCSummaryDateWise " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveMultipleDispatch([FromBody] DispatchMaster model)
        {
            try
            {
                string result = "";
                model.SessionYear = Helper.Create_Session();
                result = _idispatch.PostMultipleDispatch(model).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveMultipleDispatch" + ex.Message);
            }
        }

        public JsonResult RefreshStock(long productid,string grade)
        {
            try
            {
                return Json(_idispatch.GetCurrStock(productid, grade).Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshStock " + ex.Message);
            }
        }

    }
}
