using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.SheetsReturn.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.SheetsReturn.Controllers
{
    [AuthLogin]
    [Area("SheetsReturn")]
    public class SheetsReturnController : Controller
    {
        SheetsReturnModel _oSheetsReturnModel = new SheetsReturnModel();
        IHostingEnvironment _env;
        ISheetsReturnContract _isheetsreturn;

        public SheetsReturnController(IHostingEnvironment env, ISheetsReturnContract sheetsreturn)
        {
            _env = env;
            _isheetsreturn = sheetsreturn;
        }
        public ActionResult ReturnEntry()
        {
            try
            {
                _oSheetsReturnModel = new SheetsReturnModel();
                _oSheetsReturnModel.SheetsReturnDate = DateTime.Now.Date;
                _oSheetsReturnModel.BuyerList = Helper.ConvertObjectToSelectList(_isheetsreturn.GetBuyerList().Result);
                return View(_oSheetsReturnModel);
            }
            catch (Exception ex)
            {
                return Json("CreateDispatch" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult ReturnEntry([FromBody] SheetsReturnModel model)
        {
            try
            {
                SheetsReturnMaster _oSheetsReturnMaster = new SheetsReturnMaster();
                _oSheetsReturnMaster.SheetsReturnId = model.SheetsReturnId;
                _oSheetsReturnMaster.DispatchId = model.DispatchId;
                _oSheetsReturnMaster.BuyerId = model.BuyerId;
                _oSheetsReturnMaster.SheetsReturnDate = model.SheetsReturnDate;
                _oSheetsReturnMaster.VehicleNo = model.VehicleNo;
                _oSheetsReturnMaster.Driver = model.Driver;
                _oSheetsReturnMaster.ContactNo = model.ContactNo;
                _oSheetsReturnMaster.EntryDate = DateTime.Now;
                _oSheetsReturnMaster.SessionYear = Helper.Create_Session();
                _oSheetsReturnMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oSheetsReturnMaster.RefNo = model.RefNo;
                _oSheetsReturnMaster.Remarks = model.Remarks;
                _oSheetsReturnMaster.TotalQty = model.TotalQty;
                string result = "";
                result = _isheetsreturn.ReturnEntry(_oSheetsReturnMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("CreateState " + ex.Message);
            }
        }

        public ActionResult CreateReturnSheets()
        {
            try
            {
                _oSheetsReturnModel = new SheetsReturnModel();
                _oSheetsReturnModel.SheetsReturnDate = DateTime.Now.Date;
                _oSheetsReturnModel.BuyerList = Helper.ConvertObjectToSelectList(_isheetsreturn.GetBuyerList().Result);
                _oSheetsReturnModel.ProductList = Helper.FillDropDownList_Empty(); // Helper.ConvertObjectToSelectList(_idispatch.GetProductList(0).Result);
                _oSheetsReturnModel.GradeList = Helper.ConvertObjectToSelectList(_isheetsreturn.GetGradeList().Result);
                _oSheetsReturnModel.GetSaleOrderList = Helper.FillDropDownList_Empty();
                _oSheetsReturnModel.DispatchNoList = Helper.FillDropDownList_Empty();
                _oSheetsReturnModel.RefNoList = Helper.FillDropDownList_Empty();
                _oSheetsReturnModel.ProductList =  Helper.ConvertObjectToSelectList(_isheetsreturn.GetProductList(0).Result);
                _oSheetsReturnModel.GradeList = Helper.ConvertObjectToSelectList(_isheetsreturn.GetGradeList().Result);
                return View(_oSheetsReturnModel);
            }
            catch (Exception ex)
            {
                return Json("CreateDispatch" + ex.Message);
            }
        }

        public JsonResult GetRefNoList(long BuyerId)
        {
            try
            {
                return Json(_isheetsreturn.GetRefNoList(BuyerId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] SheetsReturnModel model)
        {
            try
            {
                SheetsReturnMaster _oSheetsReturnMaster = new SheetsReturnMaster();
                SheetsReturnChild _oSheetsReturnChild = new SheetsReturnChild();
                List<SheetsReturnChild> _listSheetsReturnChild = new List<SheetsReturnChild>();
                _oSheetsReturnMaster.BuyerId = model.BuyerId;
                _oSheetsReturnMaster.DispatchId = model.DispatchId;
                _oSheetsReturnMaster.SheetsReturnId = model.SheetsReturnId;
                _oSheetsReturnChild.QRCode = model.QRCode;
                _oSheetsReturnChild.ProductId = model.ProductId;
                _oSheetsReturnChild.GradeCode = model.GradeCode;
                _oSheetsReturnChild.Quantity = model.Quantity;
                _oSheetsReturnChild.OrderMasterId = model.OrderId;
                _oSheetsReturnChild.SheetsReturnId = model.SheetsReturnId;
                _oSheetsReturnChild.ScanUserId = HttpContext.Session.GetInt32("userid").Value;
                _listSheetsReturnChild.Add(_oSheetsReturnChild);
                _oSheetsReturnMaster.SheetsReturnChild = _listSheetsReturnChild;
                string result = "";
                result = _isheetsreturn.Post(_oSheetsReturnMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveSheetsReturnStatus([FromBody] SheetsReturnMaster _oSheetsReturnMaster)
        {
            try
            {
                string result = "";
                result = _isheetsreturn.PostSheetsReturnStatus(_oSheetsReturnMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult DeleteQR([FromBody] SheetsReturnModel model)
        {
            try
            {
                SheetsReturnMaster _oSheetsReturnMaster = new SheetsReturnMaster();
                SheetsReturnChild _oSheetsReturnChild = new SheetsReturnChild();
                List<SheetsReturnChild> SheetsReturnChild = new List<SheetsReturnChild>();
                _oSheetsReturnMaster.BuyerId = model.BuyerId;
                _oSheetsReturnMaster.SheetsReturnId = model.SheetsReturnId;
                _oSheetsReturnChild.QRCode = model.QRCode;
                SheetsReturnChild.Add(_oSheetsReturnChild);
                _oSheetsReturnMaster.SheetsReturnChild = SheetsReturnChild;
                _oSheetsReturnMaster.UserId = HttpContext.Session.GetInt32("userid").Value; 
                string result = "";
                result = _isheetsreturn.DeleteQR(_oSheetsReturnMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteQR" + ex.Message);
            }
        }

        public async Task<ActionResult> ReturnedSheetsData(long sheetsreturnid)
        {
            try
            {
                // Fetch the data asynchronously
                var _lstViewSheetsReturnProductList = await _isheetsreturn.ReturnedSheetsData(sheetsreturnid);

                // Return the data as JSON
                return Json(new { Success = true, Items = _lstViewSheetsReturnProductList });
            }
            catch (Exception ex)
            {
                // Return error as JSON
                return Json(new { Success = false, ErrorMessage = "GetJobworkDetails: " + ex.Message });
            }
        }
        //public JsonResult DeleteReturnSheets(long sheetsReturnId, long productId)
        //{
        //    try
        //    {
        //        var result = _isheetsreturn.DeleteReturnSheets(sheetsReturnId, productId).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("Delete" + ex.Message);
        //    }
        //}
        public ActionResult SheetsReturnList()
        {
            try
            {
                _oSheetsReturnModel = new SheetsReturnModel();
                _oSheetsReturnModel.BuyerList = Helper.ConvertObjectToSelectList(_isheetsreturn.GetBuyerList().Result);
                _oSheetsReturnModel.DateFrom = DateTime.Now;
                _oSheetsReturnModel.DateTo = DateTime.Now;
                _oSheetsReturnModel.SheetsReturnStatusList = Helper.FillDropDownList_SheetsReturnStatusList();
                _oSheetsReturnModel.SheetsReturnStatusId = 2;//2 for all
                return View(_oSheetsReturnModel);
            }
            catch (Exception ex)
            {
                return Json("SheetsReturnList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(SheetsReturnSearch _osearch)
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
                var result = _isheetsreturn.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult ReturnQRList_Partial(long sheetsReturnId)
        {
            try
            {
                List<ViewSheetsReturnQRList> _lstViewSheetsReturnQRList = new List<ViewSheetsReturnQRList>();
                _lstViewSheetsReturnQRList = _isheetsreturn.ReturnQRList(sheetsReturnId).Result;
                return View("_ReturnQRList", _lstViewSheetsReturnQRList);
            }
            catch (Exception ex)
            {
                return Json("DispatchedQRList_Partial" + ex.Message);
            }
        }
        public ActionResult DeleteReturnQR(string QRCode, long SheetsReturnId,long SheetsReturnChildId)
        {
            try
            {
                int userId = HttpContext.Session.GetInt32("userid").Value;
                var result = _isheetsreturn.DeleteReturnQR(QRCode, SheetsReturnId, userId, SheetsReturnChildId).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public ActionResult DeleteAllReturnSheets(long sheetsReturnId)
        {
            try
            {
                int userid = HttpContext.Session.GetInt32("userid").Value;
                var result = _isheetsreturn.DeleteAllReturnSheets(sheetsReturnId, userid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }

        //public ActionResult DispatchedProductList_Partial(long dispatchmasterid)
        //{
        //    try
        //    {
        //        List<ViewDispatchProductListForScanForm> _lstViewDispatchProductList = new List<ViewDispatchProductListForScanForm>();
        //        _lstViewDispatchProductList = _isheetsreturn.DispatchedProductList(dispatchmasterid).Result;
        //        return View("_DispatchedProductList", _lstViewDispatchProductList);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetJobworkDetails" + ex.Message);
        //    }
        //}

        //public async Task<ActionResult> ReturnedSheets(long sheetsreturnid)
        //{
        //    try
        //    {
        //        // Fetch the data asynchronously
        //        var _lstViewDispatchProductList = await _isheetsreturn.DispatchedProductList(dispatchmasterid);

        //        // Return the data as JSON
        //        return Json(new { Success = true, Items = _lstViewDispatchProductList });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Return error as JSON
        //        return Json(new { Success = false, ErrorMessage = "GetJobworkDetails: " + ex.Message });
        //    }
        //}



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



        public async Task<ActionResult> GetDispatchMasterDetails(long buyerid, long orderid)
        {
            try
            {
                var DispatchMasterDetails = _isheetsreturn.GetDispatchMasterDetails(buyerid, orderid).Result;
                return Json(DispatchMasterDetails);
            }
            catch (Exception ex)
            {
                // Return error as JSON
                return Json(new { Success = false, ErrorMessage = "GetJobworkDetails: " + ex.Message });
            }
        }

        //public ActionResult DispatchReportArticleWise()
        //{
        //    try
        //    {
        //        _oDispatchModel = new DispatchModel();
        //        _oDispatchModel.BuyerList = Helper.ConvertObjectToSelectList(_idispatch.GetBuyerList().Result);
        //        _oDispatchModel.BrandList = Helper.ConvertObjectToSelectList(_idispatch.GetBrandList().Result);
        //        _oDispatchModel.FinishList = Helper.ConvertObjectToSelectList(_idispatch.GetFinishList().Result);
        //        _oDispatchModel.CategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetProCategoryList().Result);
        //        _oDispatchModel.SubCategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetAllProSubCategoryList().Result);
        //        _oDispatchModel.ProductList = Helper.ConvertObjectToSelectList(_idispatch.GetProductList(0).Result);
        //        _oDispatchModel.DateFrom = DateTime.Now;
        //        _oDispatchModel.DateTo = DateTime.Now;
        //        _oDispatchModel.DispatchStatusList = Helper.FillDropDownList_DispatchStatusList();
        //        _oDispatchModel.DispatchStatusId = 3;//3 for all
        //        _oDispatchModel.ThicknessList = Helper.ConvertObjectToSelectList(_idispatch.GetThicknessList().Result);
        //        _oDispatchModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idispatch.GetItemCodeList().Result);
        //        _oDispatchModel.MasterFinishList = Helper.ConvertObjectToSelectList(_idispatch.GetMasterFinishList().Result);
        //        return View(_oDispatchModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ispatchReportArticleWise" + ex.Message);
        //    }
        //}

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

                var result = _isheetsreturn.LoadDataDispatchReportArticleWise(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        //public JsonResult GetSaleOrderList(long BuyerId)
        //{
        //    try
        //    {
        //        return Json(_isheetsreturn.GetSaleOrderList(BuyerId).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetSaleOrderList " + ex.Message);
        //    }
        //}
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
                //List<ViewSaleOrderDetails> _oViewSaleOrderDetails = new List<ViewSaleOrderDetails>();
                List<ViewBalanceOrderWithScanQty> _lstViewBalanceOrderWithScanQty = new List<ViewBalanceOrderWithScanQty>();
                _lstViewBalanceOrderWithScanQty = _isheetsreturn.GetOrderDetails(orderid).Result;
                return View("_OrderDetails", _lstViewBalanceOrderWithScanQty);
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
                return Json(_isheetsreturn.FillProduct(orderid).Result);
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
                var result = _isheetsreturn.DeleteDispatch(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public JsonResult GetDispatchData(long buyerid, long orderid)
        {
            try
            {
                var data = _isheetsreturn.GetDispatchData(buyerid, orderid).Result;
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }

        public ActionResult ReturnAllPrint(long sheetsReturnId,int returnqty,string returnno,string refno)
        {
            try
            {
                _oSheetsReturnModel = new SheetsReturnModel();
                _oSheetsReturnModel.SheetsReturnId = sheetsReturnId;
                _oSheetsReturnModel.TotalQty = returnqty;
                _oSheetsReturnModel.SheetsReturnNo = returnno;
                _oSheetsReturnModel.RefNo = refno;
                return View("ReturnAllPrint", _oSheetsReturnModel);
            }
            catch (Exception ex)
            {
                return Json("DispatchedQRList_Partial" + ex.Message);
            }
        }
        public ActionResult SheetsReturnArticleWise()
        {
            try
            {
                _oSheetsReturnModel = new SheetsReturnModel();
                _oSheetsReturnModel.BuyerList = Helper.ConvertObjectToSelectList(_isheetsreturn.GetBuyerList().Result);
                _oSheetsReturnModel.DateFrom = DateTime.Now;
                _oSheetsReturnModel.DateTo = DateTime.Now;
                _oSheetsReturnModel.ProductList = Helper.ConvertObjectToSelectList(_isheetsreturn.GetProductList(0).Result);
                return View(_oSheetsReturnModel);
            }
            catch (Exception ex)
            {
                return Json("SheetsReturnList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult ArticleWiseLoadData(SheetsReturnSearch _osearch)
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
                var result = _isheetsreturn.ArticleWiseLoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
    }
}
