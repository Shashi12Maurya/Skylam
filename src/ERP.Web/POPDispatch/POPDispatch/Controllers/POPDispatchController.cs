using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.POPDispatch.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.POPDispatch.Controllers
{
    [AuthLogin]
    [Area("POPDispatch")]
    public class POPDispatchController : Controller
    {
        POPDispatchModel _oPOPDispatchModel = new POPDispatchModel();
        IHostingEnvironment _env;
        IPOPDispatchContract _idispatch;

        public POPDispatchController(IHostingEnvironment env, IPOPDispatchContract dispatch)
        {
            _env = env;
            _idispatch = dispatch;
        }

        public ActionResult CreatePOPDispatch()
        {
            try
            {
                _oPOPDispatchModel = new POPDispatchModel();
                _oPOPDispatchModel.POPDispatchDate = DateTime.Now.Date;
                _oPOPDispatchModel.BuyerList = Helper.ConvertObjectToSelectList(_idispatch.GetBuyerList().Result);
                _oPOPDispatchModel.ProductList = Helper.ConvertObjectToSelectList(_idispatch.GetPOPItemsForDispatch().Result);
                //_oPOPDispatchModel.GradeList = Helper.ConvertObjectToSelectList(_idispatch.GetGradeList().Result);
                _oPOPDispatchModel.POPDispatchNo = _idispatch.GetNewDispatchNo().Result;
                _oPOPDispatchModel.POPDispatchNoList = Helper.FillDropDownList_Empty();
                return View(_oPOPDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("CreatePOPDispatch" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] POPDispatchModel model)
        {
            try
            {
                POPDispatchMaster _oPOPDispatchMaster = new POPDispatchMaster();
                List<POPDispatchChild> _listPOPDispatchChild = new List<POPDispatchChild>();

                _oPOPDispatchMaster.BuyerId = model.BuyerId;
                _oPOPDispatchMaster.VehicleNo = model.VehicleNo;
                _oPOPDispatchMaster.Driver = model.Driver;
                _oPOPDispatchMaster.ContactNo = model.ContactNo;
                _oPOPDispatchMaster.EntryDate = DateTime.Now;
                _oPOPDispatchMaster.SessionYear = Helper.Create_Session();
                _oPOPDispatchMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oPOPDispatchMaster.POPDispatchMasterId = model.POPDispatchMasterId;

                POPDispatchChild _oPOPDispatchChild = new POPDispatchChild
                {
                    QRCode = model.QRCode,
                    ProductId = model.ProductId,
                    GradeCode ="A",// model.GradeCode,
                    Quantity = model.Quantity,
                    ScanUserId = HttpContext.Session.GetInt32("userid").Value
                };

                _listPOPDispatchChild.Add(_oPOPDispatchChild);
                _oPOPDispatchMaster.POPDispatchChild = _listPOPDispatchChild;

                string result = _idispatch.Post(_oPOPDispatchMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }


        [HttpPost]
        public JsonResult SaveCompletePOPDispatch([FromBody] POPDispatchMaster _oDispatchMaster)
        {
            try
            {
                string result = "";
                result = _idispatch.PostCompletePOPDispatch(_oDispatchMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveCompletePOPDispatch " + ex.Message);
            }
        }

        public ActionResult POPDispatchList()
        {
            try
            {
                _oPOPDispatchModel = new POPDispatchModel();
                _oPOPDispatchModel.BuyerList = Helper.ConvertObjectToSelectList(_idispatch.GetBuyerList().Result);
                _oPOPDispatchModel.DateFrom = DateTime.Now;
                _oPOPDispatchModel.DateTo = DateTime.Now;
                _oPOPDispatchModel.POPDispatchStatusList = Helper.FillDropDownList_DispatchStatusList();
                _oPOPDispatchModel.POPDispatchStatusId = 3;
                _oPOPDispatchModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idispatch.GetItemCodeList().Result);
                _oPOPDispatchModel.POPDispatchNoList = Helper.ConvertObjectToSelectList(_idispatch.GetPOPDispatchNoList().Result);
                return View(_oPOPDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("POPDispatchList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(POPDispatchSearch _osearch)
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

        public ActionResult POPDispatchedProductList_Partial(long dispatchmasterid)
        {
            try
            {
                List<ViewPOPDispatchProductListForScanForm> _lstViewDispatchProductList = new List<ViewPOPDispatchProductListForScanForm>();
                _lstViewDispatchProductList = _idispatch.POPDispatchedProductList(dispatchmasterid).Result;
                return View("_POPDispatchedProductList", _lstViewDispatchProductList);
            }
            catch (Exception ex)
            {
                return Json("POPDispatchedProductList_Partial" + ex.Message);
            }
        }

        public async Task<ActionResult> POPDispatchedData(long dispatchmasterid)
        {
            try
            {
                var _lstViewDispatchProductList = await _idispatch.POPDispatchedProductList(dispatchmasterid);
                return Json(new { Success = true, Items = _lstViewDispatchProductList });
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, ErrorMessage = "GetJobworkDetails: " + ex.Message });
            }
        }

        public JsonResult DeletePOPDispatchedProduct(long dispatchmasterid, long fitemid, int quantity, string gradecode)
        {
            try
            {
                var result = _idispatch.DeletePOPDispatchedProduct(dispatchmasterid, fitemid, quantity, gradecode).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult DeleteQR([FromBody] POPDispatchModel model)
        {
            try
            {
                POPDispatchMaster _oDispatchMaster = new POPDispatchMaster();
                POPDispatchChild _oDispatchChild = new POPDispatchChild();
                List<POPDispatchChild> _listDispatchChild = new List<POPDispatchChild>();
                _oDispatchMaster.BuyerId = model.BuyerId;
                _oDispatchMaster.POPDispatchMasterId = model.POPDispatchMasterId;
                _oDispatchChild.QRCode = model.QRCode;                
                _listDispatchChild.Add(_oDispatchChild);
                _oDispatchMaster.POPDispatchChild = _listDispatchChild;
                string result = "";
                result = _idispatch.DeleteQR(_oDispatchMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteQR" + ex.Message);
            }
        }
        public ActionResult DeletePOPDispatch(long id)
        {
            try
            {
                var result = _idispatch.DeletePOPDispatch(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteDispatch" + ex.Message);
            }
        }
        public JsonResult GetPOPDispatchData(long buyerid)
        {
            try
            {
                var data = _idispatch.GetPOPDispatchData(buyerid).Result;
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json("GetPOPDispatchData " + ex.Message);
            }
        }
        public ActionResult POPDispatchedQRList_Partial(long dispatchmasterid)
        {
            try
            {
                List<ViewPOPDispatchQR> _lstViewDispatchQR = new List<ViewPOPDispatchQR>();
                _lstViewDispatchQR = _idispatch.POPDispatchedQRList(dispatchmasterid).Result;
                return View("_POPDispatchedQRList", _lstViewDispatchQR);
            }
            catch (Exception ex)
            {
                return Json("POPDispatchedQRList_Partial" + ex.Message);
            }
        }

        public ActionResult POPStockList()
        {
            try
            {
                _oPOPDispatchModel = new POPDispatchModel();
                _oPOPDispatchModel.CategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetProCategoryList().Result);
                _oPOPDispatchModel.SubCategoryList = Helper.ConvertObjectToSelectList(_idispatch.GetAllProSubCategoryList().Result);
                _oPOPDispatchModel.ProductList = Helper.ConvertObjectToSelectList(_idispatch.GetProductList(0).Result);
                return View(_oPOPDispatchModel);
            }
            catch (Exception ex)
            {
                return Json("POPStockList" + ex.Message);
            }
        }
        
        [HttpPost]
        public ActionResult LoadPOPStockData(POPDispatchSearch _osearch)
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
                var result = _idispatch.LoadPOPStockData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

    }
}
